namespace Milionar.Game;

/// <summary>
/// Otázka s čtyřmi odpověďmi. CorrectIndex odkazuje do pole Answers.
/// Level = obtížnost 1 (nejlehčí) až 15 (nejtěžší).
/// </summary>
public record Question(string Text, string[] Answers, int CorrectIndex, int Level)
{
    public static readonly string[] Letters = { "A", "B", "C", "D" };
}
