# Chcete být milionářem?

Kvízová hra v C# s okenním rozhraním [Avalonia](https://avaloniaui.net/) – běží na macOS, Windows i Linuxu.

## Spuštění

Potřebujete [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

## Pravidla

- 15 otázek za čím dál větší peníze, výhra až **4 000 000 Kč**
- jistoty na 6. otázce (10 000 Kč) a 13. otázce (1 000 000 Kč) – při chybě spadnete na poslední dosaženou jistotu
- kdykoli můžete odstoupit a odnést si dosaženou částku
- 3 nápovědy, každá jen jednou za hru: **50 : 50**, **rada publika**, **přítel na telefonu**
- banka 81 otázek (5 a víc na každou úroveň); otázky z minulé hry se hned neopakují

## Ovládání

| Akce | Myš | Klávesnice |
|---|---|---|
| vybrat odpověď | 1. klik | A–D nebo 1–4 |
| potvrdit („konečná odpověď“) | 2. klik | Enter |
| zrušit výběr / zavřít okno nápovědy | – | Esc |

## Síň slávy

Výsledky se ukládají do `~/.milionar_vysledky.json`.

## Struktura

- `Game/GameEngine.cs` – herní logika (žebříček, jistoty, nápovědy), nezávislá na UI
- `Game/Questions.cs` – banka otázek
- `Game/Scores.cs` – síň slávy
- `Game/Sounds.cs` – zvuky (na macOS systémové zvuky)
- `Game/SpendingIdeas.cs` – vtipné nápady, co si za výhru koupit
- `MainWindow.axaml(.cs)` – okno hry
