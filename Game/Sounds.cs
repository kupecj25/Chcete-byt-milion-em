using System.Diagnostics;

namespace Milionar.Game;

public enum Sfx { Select, Lock, Correct, Wrong, Win, Lifeline }

/// <summary>Zvuky – na macOS systémové zvuky přes afplay, jinde se nic nehraje.</summary>
public static class Sounds
{
    public static bool Enabled { get; set; } = true;

    private static string Name(Sfx s) => s switch
    {
        Sfx.Select => "Tink",
        Sfx.Lock => "Pop",
        Sfx.Correct => "Glass",
        Sfx.Wrong => "Basso",
        Sfx.Win => "Hero",
        _ => "Purr",
    };

    public static void Play(Sfx s)
    {
        if (!Enabled || !OperatingSystem.IsMacOS()) return;
        var path = $"/System/Library/Sounds/{Name(s)}.aiff";
        if (!File.Exists(path)) return;
        try
        {
            using var _ = Process.Start(new ProcessStartInfo("afplay", path)
            {
                UseShellExecute = false, CreateNoWindow = true,
            });
        }
        catch (Exception)
        {
            // bez zvuku se hrát dá
        }
    }
}
