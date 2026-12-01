using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Milionar.Game;

namespace Milionar;

public partial class MainWindow : Window
{
    private static readonly CultureInfo Cs = new("cs-CZ");

    private static IBrush B(string hex) => new SolidColorBrush(Color.Parse(hex));
    private static readonly IBrush AnswerBg = B("#14145a");
    private static readonly IBrush LadderBg = B("#0a0a3a");
    private static readonly IBrush SelectedBg = B("#FFA500");
    private static readonly IBrush LockedBg = B("#B36B00");
    private static readonly IBrush CorrectBg = B("#1F8A3B");
    private static readonly IBrush WrongBg = B("#B00020");
    private static readonly IBrush White = Brushes.White;
    private static readonly IBrush Black = Brushes.Black;
    private static readonly IBrush Gold = B("#FFD700");
    private static readonly IBrush LightBlue = B("#9fd0ff");
    private static readonly IBrush Dim = B("#55557a");
    private static readonly IBrush DimBorder = B("#2a2a5a");
    private static readonly IBrush Green = B("#7CFC9A");
    private static readonly IBrush Red = B("#ff8a8a");
    private static readonly IBrush BarTrack = B("#333366");

    private const double BarWidth = 300;

    private enum Screen { Start, Game, End }

    private readonly Random _rng = new();
    private readonly Border[] _answers;
    private readonly TextBlock[] _answerTexts;
    private GameEngine? _engine;
    private Screen _screen = Screen.Start;
    private string _playerName = "Hráč";
    private HashSet<string> _seenQuestions = new();
    private int _selected = -1;
    private bool _awaitingConfirm;
    private bool _busy;
    private int _hovered = -1;

    private readonly DispatcherTimer _overlayTimer = new() { Interval = TimeSpan.FromSeconds(9) };
    private readonly DispatcherTimer _barTimer = new() { Interval = TimeSpan.FromMilliseconds(35) };
    private int _barStep;
    private int[] _barPct = new int[4];
    private readonly List<(Border Bar, TextBlock Label)> _bars = new();

    public MainWindow()
    {
        InitializeComponent();
        _answers = new[] { AnswerA, AnswerB, AnswerC, AnswerD };
        _answerTexts = new[] { AnswerTextA, AnswerTextB, AnswerTextC, AnswerTextD };
        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            _answers[i].PointerPressed += (_, e) =>
            {
                if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) OnAnswer(idx);
            };
            _answers[i].PointerEntered += (_, _) => { _hovered = idx; RefreshAnswerBorders(); };
            _answers[i].PointerExited += (_, _) => { if (_hovered == idx) _hovered = -1; RefreshAnswerBorders(); };
        }

        BuildAudienceBars();
        _overlayTimer.Tick += (_, _) => HideOverlay();
        _barTimer.Tick += (_, _) => AnimateBars();

        // Tunel: klávesy chytáme dřív, než je zpracuje textové pole nebo tlačítko.
        AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        Closed += (_, _) => { _overlayTimer.Stop(); _barTimer.Stop(); };

        ShowStart();
    }

    private static string Fmt(long amount) =>
        amount.ToString("N0", Cs).Replace(' ', ' ').Replace(' ', ' ') + " Kč";

    private static string L(int i) => Question.Letters[i];

    // ======================================================================
    // obrazovky
    // ======================================================================

    private void SetScreen(Screen s)
    {
        HideOverlay();
        _screen = s;
        StartPanel.IsVisible = s == Screen.Start;
        GamePanel.IsVisible = s == Screen.Game;
        EndPanel.IsVisible = s == Screen.End;
    }

    private void ShowStart()
    {
        RenderScores(StartScores, Scores.Load(), null);
        SetScreen(Screen.Start);
        Dispatcher.UIThread.Post(() => { NameBox.Focus(); NameBox.CaretIndex = NameBox.Text?.Length ?? 0; });
    }

    private void Start_Click(object? sender, RoutedEventArgs e) => StartGame();
    private void Menu_Click(object? sender, RoutedEventArgs e) => ShowStart();

    private void StartGame()
    {
        var name = string.Join(' ', (NameBox.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (name.Length > 20) name = name[..20];
        if (name.Length == 0) name = "Hráč";
        _playerName = name;
        NameBox.Text = name;

        _engine = new GameEngine(Questions.All, _rng, _seenQuestions);
        foreach (var q in _engine.Questions) _seenQuestions.Add(q.Text);
        if (_seenQuestions.Count > Questions.All.Count * 0.7) // většina otázek už byla – začni znovu
            _seenQuestions = _engine.Questions.Select(q => q.Text).ToHashSet();

        SetScreen(Screen.Game);
        Focus(); // aby psaní A–D nešlo do pole se jménem
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        var e = _engine!;
        var q = e.Current;
        var step = e.CurrentStep;
        _busy = false;
        _selected = -1;
        _awaitingConfirm = false;

        QuestionNumberText.Text = $"Otázka {step.Level} z {GameEngine.Ladder.Length}";
        CurrentPrizeText.Text = $"za {Fmt(step.Prize)}" + (step.IsSafeHaven ? "  ◆ jistota" : "");
        GuaranteedText.Text = $"Jistota: {Fmt(e.Guaranteed)}";
        QuestionText.Text = q.Text;

        for (int i = 0; i < 4; i++)
        {
            _answerTexts[i].Text = $"{L(i)})  {q.Answers[i]}";
            SetAnswer(i, AnswerBg, White);
        }
        RefreshAnswerBorders();

        FiftyFiftyButton.IsEnabled = !e.FiftyFiftyUsed;
        AudienceButton.IsEnabled = !e.AudienceUsed;
        FriendButton.IsEnabled = !e.FriendUsed;
        QuitButton.IsEnabled = true;
        StatusDefault();
        UpdateLadder();
    }

    private void SetAnswer(int i, IBrush bg, IBrush fg)
    {
        _answers[i].Background = bg;
        _answerTexts[i].Foreground = fg;
    }

    /// <summary>Okraje dlaždic: zlatá normálně, bílá pod myší / u zamčené odpovědi, tmavá u skrytých.</summary>
    private void RefreshAnswerBorders()
    {
        var hidden = _engine?.Hidden;
        for (int i = 0; i < 4; i++)
        {
            bool isHidden = hidden?.Contains(i) == true;
            bool highlight = !isHidden && ((_busy && i == _selected) || (!_busy && i == _hovered && _screen == Screen.Game));
            _answers[i].BorderBrush = isHidden ? DimBorder : highlight ? White : Gold;
            _answers[i].Cursor = isHidden || _busy ? Cursor.Default : new Cursor(StandardCursorType.Hand);
        }
    }

    private void StatusDefault()
    {
        var e = _engine!;
        StatusText.Foreground = LightBlue;
        StatusText.Text = e.CurrentIndex == 0
            ? "Vyberte odpověď – kliknutím nebo klávesou A–D."
            : $"Vyberte odpověď. Když teď odstoupíte, odnesete si {Fmt(e.Earned)}; při chybě spadnete na {Fmt(e.Guaranteed)}.";
    }

    private void UpdateLadder()
    {
        var e = _engine!;
        LadderPanel.Children.Clear();
        for (int i = GameEngine.Ladder.Length - 1; i >= 0; i--)
        {
            var step = GameEngine.Ladder[i];
            bool isCurrent = e.HasCurrent && i == e.CurrentIndex;
            bool isPassed = i < e.CurrentIndex || (e.IsFinished && e.Earned >= step.Prize);
            IBrush bg = isCurrent ? SelectedBg : LadderBg;
            IBrush fg = isCurrent ? Black : step.IsSafeHaven ? Gold : isPassed ? Dim : White;
            string mark = step.IsSafeHaven ? " ◆" : isPassed ? " ✓" : "";

            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("60,*") };
            row.Children.Add(new TextBlock { Text = $"{step.Level}{mark}", Foreground = fg, FontWeight = FontWeight.Bold, FontSize = 14 });
            var prize = new TextBlock { Text = Fmt(step.Prize), Foreground = fg, FontSize = 14, HorizontalAlignment = HorizontalAlignment.Right };
            Grid.SetColumn(prize, 1);
            row.Children.Add(prize);
            LadderPanel.Children.Add(new Border { Background = bg, CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 3), Child = row });
        }
    }

    private void RenderScores(StackPanel container, List<ScoreEntry> scores, ScoreEntry? highlight, int limit = 5)
    {
        container.Children.Clear();
        if (scores.Count == 0)
        {
            container.Children.Add(new TextBlock { Text = "Zatím žádné výsledky – buďte první!", FontSize = 13, Foreground = LightBlue });
            return;
        }
        var rows = scores.Take(limit).Select((s, i) => (Rank: i + 1, S: s)).ToList();
        if (highlight is not null && rows.All(r => !ReferenceEquals(r.S, highlight)))
        {
            int rank = scores.FindIndex(s => ReferenceEquals(s, highlight));
            if (rank >= 0) rows.Add((rank + 1, highlight));
        }
        foreach (var (rank, s) in rows)
        {
            bool mine = ReferenceEquals(s, highlight);
            IBrush fg = mine ? Black : rank == 1 ? Gold : White;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("40,200,140,100") };
            void Add(int col, string text, IBrush brush, bool bold, HorizontalAlignment align, double size = 14)
            {
                var tb = new TextBlock { Text = text, Foreground = brush, FontSize = size, HorizontalAlignment = align,
                                         VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis,
                                         FontWeight = bold ? FontWeight.Bold : FontWeight.Normal };
                Grid.SetColumn(tb, col);
                g.Children.Add(tb);
            }
            Add(0, $"{rank}.", fg, true, HorizontalAlignment.Right);
            Add(1, "  " + s.Name, fg, false, HorizontalAlignment.Left);
            Add(2, Fmt(s.Amount), fg, true, HorizontalAlignment.Right);
            Add(3, s.Date, mine ? Black : LightBlue, false, HorizontalAlignment.Right, 12);
            container.Children.Add(new Border
            {
                Background = mine ? SelectedBg : Brushes.Transparent,
                CornerRadius = new CornerRadius(4), Padding = new Thickness(4, 2), Child = g,
            });
        }
    }

    // ======================================================================
    // klávesnice
    // ======================================================================

    private void OnKey(object? sender, KeyEventArgs e)
    {
        bool enter = e.Key is Key.Enter or Key.Return;
        bool esc = e.Key == Key.Escape;

        switch (_screen)
        {
            case Screen.Start:
                if (enter) { StartGame(); e.Handled = true; }
                return;
            case Screen.End:
                if (enter) { StartGame(); e.Handled = true; }
                else if (esc) { ShowStart(); e.Handled = true; }
                return;
        }

        if (QuitOverlay.IsVisible)
        {
            if (enter) ConfirmQuit();
            else if (esc) HideOverlay();
            e.Handled = true;
            return;
        }
        if (HintOverlay.IsVisible)
        {
            if (enter || esc || e.Key == Key.Space) HideOverlay();
            e.Handled = true;
            return;
        }

        int idx = e.Key switch
        {
            Key.A or Key.D1 or Key.NumPad1 => 0,
            Key.B or Key.D2 or Key.NumPad2 => 1,
            Key.C or Key.D3 or Key.NumPad3 => 2,
            Key.D or Key.D4 or Key.NumPad4 => 3,
            _ => -1,
        };
        if (idx >= 0) OnAnswer(idx);
        else if (enter && _awaitingConfirm) OnAnswer(_selected);
        else if (esc && _awaitingConfirm && !_busy) CancelSelection();
        else return;
        e.Handled = true;
    }

    // ======================================================================
    // odpovídání
    // ======================================================================

    private bool CanPlay() =>
        !_busy && !OverlayVisible && _engine is { HasCurrent: true } && _screen == Screen.Game;

    private bool OverlayVisible => HintOverlay.IsVisible || QuitOverlay.IsVisible;

    private void OnAnswer(int idx)
    {
        if (!CanPlay() || _engine!.Hidden.Contains(idx)) return;
        if (_awaitingConfirm && idx == _selected)
        {
            _ = ConfirmAsync(idx);
            return;
        }
        _selected = idx;
        _awaitingConfirm = true;
        for (int i = 0; i < 4; i++)
        {
            if (_engine.Hidden.Contains(i)) continue;
            if (i == idx) SetAnswer(i, SelectedBg, Black);
            else SetAnswer(i, AnswerBg, White);
        }
        StatusText.Foreground = Gold;
        StatusText.Text = $"Vybrali jste {L(idx)}. Je to vaše konečná odpověď? Klikněte na ni znovu nebo stiskněte Enter (Esc = zrušit).";
        Sounds.Play(Sfx.Select);
    }

    private void CancelSelection()
    {
        _selected = -1;
        _awaitingConfirm = false;
        for (int i = 0; i < 4; i++)
            if (!_engine!.Hidden.Contains(i)) SetAnswer(i, AnswerBg, White);
        StatusDefault();
    }

    private async Task ConfirmAsync(int idx)
    {
        var e = _engine!;
        _busy = true;
        _awaitingConfirm = false;
        QuitButton.IsEnabled = false;
        FiftyFiftyButton.IsEnabled = AudienceButton.IsEnabled = FriendButton.IsEnabled = false;
        SetAnswer(idx, LockedBg, White);
        RefreshAnswerBorders();
        StatusText.Foreground = Gold;
        StatusText.Text = $"Konečná odpověď {L(idx)}… uvidíme!";
        Sounds.Play(Sfx.Lock);

        await Task.Delay(1300 + e.Current.Level * 80); // čím těžší otázka, tím delší napětí
        if (_engine != e) return;

        var res = e.SubmitAnswer(idx);
        var step = GameEngine.Ladder[res.Number - 1];
        int delay;
        if (res.Outcome == AnswerOutcome.Correct)
        {
            SetAnswer(idx, CorrectBg, White);
            StatusText.Foreground = Green;
            StatusText.Text = res.Won ? $"SPRÁVNĚ! Vyhráváte {Fmt(step.Prize)}!"
                : step.IsSafeHaven ? $"Správně! {Fmt(step.Prize)} je jistota – o tu už nepřijdete."
                : $"Správně! Máte {Fmt(step.Prize)}.";
            Sounds.Play(res.Won ? Sfx.Win : Sfx.Correct);
            delay = step.IsSafeHaven || res.Won ? 2600 : 1700;
        }
        else
        {
            SetAnswer(idx, WrongBg, White);
            SetAnswer(res.CorrectIndex, CorrectBg, White);
            StatusText.Foreground = Red;
            StatusText.Text = $"Bohužel… správná odpověď je {L(res.CorrectIndex)}.";
            Sounds.Play(Sfx.Wrong);
            delay = 2800;
        }
        UpdateLadder();

        await Task.Delay(delay);
        if (_engine != e) return;

        if (res.Finished) ShowEnd(res.Won ? "won" : "wrong", res.FinalAmount, res.Question, res.CorrectIndex, res.Number);
        else ShowQuestion();
    }

    private void Quit_Click(object? sender, RoutedEventArgs e)
    {
        if (_busy || _engine is not { HasCurrent: true }) return;
        HideOverlay();
        QuitText.Text = $"Opravdu chcete odstoupit? Odnesete si {Fmt(_engine.Earned)}.";
        Backdrop.IsVisible = true;
        QuitOverlay.IsVisible = true;
    }

    private void QuitYes_Click(object? sender, RoutedEventArgs e) => ConfirmQuit();

    private void ConfirmQuit()
    {
        HideOverlay();
        var e = _engine;
        if (_busy || e is not { HasCurrent: true }) return;
        var q = e.Current;
        int number = e.CurrentIndex + 1;
        long amount = e.Quit();
        ShowEnd("quit", amount, q, q.CorrectIndex, number);
    }

    private void ShowEnd(string reason, long amount, Question q, int correctIndex, int number)
    {
        var e = _engine!;
        long prize = GameEngine.Ladder[number - 1].Prize;
        string correct = $"{L(correctIndex)}) {q.Answers[correctIndex]}";
        string title, detail;
        if (reason == "won")
        {
            title = "🏆 VYHRÁLI JSTE HLAVNÍ CENU! 🏆";
            detail = "Zodpověděli jste všech 15 otázek. Klobouk dolů!";
        }
        else if (amount >= 1_000_000)
        {
            title = "🎉 JSTE MILIONÁŘ! 🎉";
            detail = reason == "quit"
                ? $"Odstoupili jste u otázky {number}. Správně by bylo: {correct}."
                : $"Otázka {number} vás zaskočila (správně: {correct}), ale jistota platí!";
        }
        else if (reason == "quit")
        {
            title = amount > 0 ? "Chytrý odchod!" : "Odstoupili jste hned na začátku…";
            detail = $"Odstoupili jste u otázky {number} za {Fmt(prize)}. Správně by bylo: {correct}.";
        }
        else
        {
            title = "Škoda… příště to vyjde!";
            detail = $"Otázka {number} za {Fmt(prize)}: „{q.Text}“ – správně bylo {correct}.";
        }

        int reached = number - (reason == "won" ? 0 : 1); // počet správně zodpovězených otázek
        int used = (e.FiftyFiftyUsed ? 1 : 0) + (e.AudienceUsed ? 1 : 0) + (e.FriendUsed ? 1 : 0);
        detail += used > 0
            ? $"\nSprávně zodpovězeno: {reached} z 15 • použité nápovědy: {used} ze 3"
            : $"\nSprávně zodpovězeno: {reached} z 15 • bez jediné nápovědy!";

        EndTitle.Text = title;
        EndAmount.Text = $"{_playerName}, vyhráváte {Fmt(amount)}";
        EndDetail.Text = detail;
        EndIdea.Text = "„" + SpendingIdeas.Suggest(amount, _rng) + "“";
        var (scores, entry) = Scores.Save(_playerName, amount, reached);
        RenderScores(EndScores, scores, entry);
        if (amount >= 1_000_000 && reason != "won") Sounds.Play(Sfx.Win);
        SetScreen(Screen.End);
    }

    private void Sound_Click(object? sender, RoutedEventArgs e)
    {
        Sounds.Enabled = !Sounds.Enabled;
        SoundButton.Content = Sounds.Enabled ? "🔊 Zvuk" : "🔇 Zvuk";
    }

    // ======================================================================
    // nápovědy
    // ======================================================================

    private void FiftyFifty_Click(object? sender, RoutedEventArgs e)
    {
        if (!CanPlay() || _engine!.FiftyFiftyUsed) return;
        if (_awaitingConfirm) CancelSelection();
        foreach (var i in _engine.UseFiftyFifty())
        {
            _answerTexts[i].Text = $"{L(i)})";
            SetAnswer(i, AnswerBg, Dim);
        }
        RefreshAnswerBorders();
        FiftyFiftyButton.IsEnabled = false;
        Sounds.Play(Sfx.Lifeline);
    }

    private void Audience_Click(object? sender, RoutedEventArgs e)
    {
        if (!CanPlay() || _engine!.AudienceUsed) return;
        var pct = _engine.AudiencePoll();
        AudienceButton.IsEnabled = false;
        Sounds.Play(Sfx.Lifeline);
        ShowHint("📊 Rada publika hlasuje:", null, pct);
    }

    private void Friend_Click(object? sender, RoutedEventArgs e)
    {
        if (!CanPlay() || _engine!.FriendUsed) return;
        var (idx, text) = _engine.FriendSuggestion();
        var friend = SpendingIdeas.Friends[_rng.Next(SpendingIdeas.Friends.Length)];
        FriendButton.IsEnabled = false;
        Sounds.Play(Sfx.Lifeline);
        ShowHint($"📞 Volá se: {friend}", $"„{text}“\n\n→ tip: {L(idx)}", null);
    }

    private void BuildAudienceBars()
    {
        for (int i = 0; i < 4; i++)
        {
            var bar = new Border { Background = Gold, Width = 0, Height = 18, HorizontalAlignment = HorizontalAlignment.Left, CornerRadius = new CornerRadius(3) };
            var track = new Border { Background = BarTrack, Width = BarWidth, Height = 18, CornerRadius = new CornerRadius(3), Child = bar, Margin = new Thickness(10, 0) };
            var label = new TextBlock { Foreground = White, FontSize = 16, Width = 60, VerticalAlignment = VerticalAlignment.Center };
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(new TextBlock { Text = L(i), Foreground = White, FontWeight = FontWeight.Bold, FontSize = 16, Width = 18, VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(track);
            row.Children.Add(label);
            HintBars.Children.Add(row);
            _bars.Add((bar, label));
        }
    }

    private void ShowHint(string title, string? text, int[]? pct)
    {
        HideOverlay();
        HintTitle.Text = title;
        HintText.Text = text ?? "";
        HintText.IsVisible = text is not null;
        HintBars.IsVisible = pct is not null;
        if (pct is not null)
        {
            _barPct = pct;
            _barStep = 0;
            AnimateBars();
            _barTimer.Start();
        }
        Backdrop.IsVisible = true;
        HintOverlay.IsVisible = true;
        _overlayTimer.Start();
    }

    private void AnimateBars()
    {
        const int steps = 25;
        double frac = (_barStep + 1) / (double)steps;
        var hidden = _engine?.Hidden;
        for (int i = 0; i < 4; i++)
        {
            var (bar, label) = _bars[i];
            if (hidden?.Contains(i) == true)
            {
                bar.Width = 0;
                label.Text = "—";
            }
            else
            {
                bar.Width = BarWidth * _barPct[i] / 100.0 * frac;
                label.Text = $"{Math.Round(_barPct[i] * frac)} %";
            }
        }
        if (++_barStep >= steps) _barTimer.Stop();
    }

    private void CloseOverlay_Click(object? sender, RoutedEventArgs e) => HideOverlay();

    private void HideOverlay()
    {
        _overlayTimer.Stop();
        _barTimer.Stop();
        HintOverlay.IsVisible = false;
        QuitOverlay.IsVisible = false;
        Backdrop.IsVisible = false;
    }
}
