namespace Milionar.Game;

public enum AnswerOutcome { Correct, Wrong }

/// <summary>Výsledek odpovědi. Number = pořadí otázky (1–15), na kterou se odpovídalo.</summary>
public record AnswerResult(AnswerOutcome Outcome, int CorrectIndex, bool Finished, bool Won, long FinalAmount,
                           Question Question, int Number);

/// <summary>
/// Herní logika: výběr otázek, žebříček výher, jistoty, nápovědy.
/// Nezávisí na UI – testy jsou v ../Milionar.Tests.
/// </summary>
public class GameEngine
{
    public record LadderStep(int Level, long Prize, bool IsSafeHaven);

    public static readonly LadderStep[] Ladder =
    {
        new(1, 500, false),
        new(2, 1_000, false),
        new(3, 2_000, false),
        new(4, 3_000, false),
        new(5, 5_000, false),
        new(6, 10_000, true),
        new(7, 20_000, false),
        new(8, 40_000, false),
        new(9, 80_000, false),
        new(10, 160_000, false),
        new(11, 250_000, false),
        new(12, 500_000, false),
        new(13, 1_000_000, true),
        new(14, 2_000_000, false),
        new(15, 4_000_000, false),
    };

    private readonly Random _rng;
    private readonly List<Question> _questions;
    private readonly HashSet<int> _hidden = new();

    public IReadOnlyList<Question> Questions => _questions;
    public int CurrentIndex { get; private set; }
    public bool IsFinished { get; private set; }

    /// <summary>Částka, kterou hráč právě "drží" (odnese si ji při odstoupení).</summary>
    public long Earned { get; private set; }

    /// <summary>Nejbližší dosažená jistota – při špatné odpovědi na ni hra spadne.</summary>
    public long Guaranteed { get; private set; }

    public bool FiftyFiftyUsed { get; private set; }
    public bool AudienceUsed { get; private set; }
    public bool FriendUsed { get; private set; }

    /// <summary>Odpovědi skryté nápovědou 50 : 50 (u další otázky se vrátí).</summary>
    public IReadOnlySet<int> Hidden => _hidden;

    public bool HasCurrent => !IsFinished && CurrentIndex < _questions.Count;
    public Question Current => _questions[CurrentIndex];
    public LadderStep CurrentStep => Ladder[CurrentIndex];

    /// <param name="avoid">Texty otázek, které hráč nedávno viděl – vyberou se jen, když není jiná možnost.</param>
    public GameEngine(IEnumerable<Question> allQuestions, Random? rng = null, IReadOnlySet<string>? avoid = null)
    {
        _rng = rng ?? new Random();
        var byLevel = allQuestions.GroupBy(q => q.Level).ToDictionary(g => g.Key, g => g.ToList());

        _questions = Ladder.Select(step =>
        {
            var pool = byLevel[step.Level];
            var fresh = avoid is null ? pool : pool.Where(q => !avoid.Contains(q.Text)).ToList();
            if (fresh.Count == 0) fresh = pool;
            return ShuffleAnswers(fresh[_rng.Next(fresh.Count)], _rng);
        }).ToList();
    }

    private static Question ShuffleAnswers(Question q, Random rng)
    {
        var order = Enumerable.Range(0, q.Answers.Length).ToArray();
        rng.Shuffle(order);
        var answers = order.Select(i => q.Answers[i]).ToArray();
        var correct = Array.IndexOf(order, q.CorrectIndex);
        return q with { Answers = answers, CorrectIndex = correct };
    }

    public List<int> Visible() => Enumerable.Range(0, 4).Where(i => !_hidden.Contains(i)).ToList();

    /// <summary>Odpoví na otázku podle zobrazeného indexu odpovědi.</summary>
    public AnswerResult SubmitAnswer(int displayIndex)
    {
        if (!HasCurrent) throw new InvalidOperationException("Hra už skončila.");

        var q = Current;
        var step = CurrentStep;
        int number = CurrentIndex + 1;
        if (displayIndex == q.CorrectIndex)
        {
            Earned = step.Prize;
            if (step.IsSafeHaven) Guaranteed = Earned;

            if (CurrentIndex == _questions.Count - 1)
            {
                IsFinished = true;
                return new AnswerResult(AnswerOutcome.Correct, q.CorrectIndex, true, true, Earned, q, number);
            }

            CurrentIndex++;
            _hidden.Clear();
            return new AnswerResult(AnswerOutcome.Correct, q.CorrectIndex, false, false, 0, q, number);
        }

        IsFinished = true;
        return new AnswerResult(AnswerOutcome.Wrong, q.CorrectIndex, true, false, Guaranteed, q, number);
    }

    /// <summary>Hráč odstoupí – odnese si poslední dosaženou částku.</summary>
    public long Quit()
    {
        if (!HasCurrent) throw new InvalidOperationException("Hra už skončila.");
        IsFinished = true;
        return Earned;
    }

    /// <summary>Skryje dvě špatné odpovědi a vrátí jejich indexy (nápověda 50 : 50).</summary>
    public int[] UseFiftyFifty()
    {
        if (FiftyFiftyUsed || !HasCurrent) throw new InvalidOperationException("Nápověda 50 : 50 už byla použita.");
        FiftyFiftyUsed = true;
        var wrong = Enumerable.Range(0, 4).Where(i => i != Current.CorrectIndex).ToArray();
        _rng.Shuffle(wrong);
        foreach (var i in wrong.Take(2)) _hidden.Add(i);
        return _hidden.OrderBy(i => i).ToArray();
    }

    /// <summary>
    /// Hlasování publika v procentech (skryté odpovědi mají 0). Čím těžší otázka, tím je
    /// publikum nejistější – u nejtěžších otázek může převážit i špatná odpověď.
    /// </summary>
    public int[] AudiencePoll()
    {
        if (AudienceUsed || !HasCurrent) throw new InvalidOperationException("Rada publika už byla použita.");
        AudienceUsed = true;
        var q = Current;
        var visible = Visible();
        double accuracy = 0.90 - (q.Level - 1) * 0.045 + (_rng.NextDouble() * 0.16 - 0.08);
        if (visible.Count == 2) accuracy += 0.15;
        int correctPct = Math.Clamp((int)Math.Round(100 * accuracy), 20, 97);

        var others = visible.Where(i => i != q.CorrectIndex).ToList();
        var weights = others.Select(_ => _rng.NextDouble() + 0.15).ToList();
        double total = weights.Sum();
        int rest = 100 - correctPct;
        var pct = new int[4];
        pct[q.CorrectIndex] = correctPct;
        for (int k = 0; k < others.Count; k++)
            pct[others[k]] = (int)(rest * weights[k] / total);
        // dorovnání zaokrouhlení, aby součet byl přesně 100 %
        pct[others[_rng.Next(others.Count)]] += 100 - pct.Sum();
        return pct;
    }

    /// <summary>Tip přítele na telefonu – u lehkých otázek skoro vždy správně, u těžkých tak napůl.</summary>
    public (int Index, string Text) FriendSuggestion()
    {
        if (FriendUsed || !HasCurrent) throw new InvalidOperationException("Přítel na telefonu už byl použit.");
        FriendUsed = true;
        var q = Current;
        double pKnows = Math.Max(0.5, 0.97 - q.Level * 0.03);
        if (_rng.NextDouble() < pKnows)
        {
            int idx = q.CorrectIndex;
            return (idx, $"To bude {Question.Letters[idx]}! Jistota tak {75 + _rng.Next(23)} %, vsadím na to svou reputaci.");
        }
        var wrong = Visible().Where(i => i != q.CorrectIndex).ToList();
        int w = wrong[_rng.Next(wrong.Count)];
        return (w, $"Hmm… tipuju {Question.Letters[w]}, ale jistota je tak {25 + _rng.Next(30)} %. Radši si to promysli.");
    }
}
