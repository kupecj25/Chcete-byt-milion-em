namespace Milionar.Game;

/// <summary>
/// Legrační návrhy, co si hráč koupí za vyhrané peníze.
/// </summary>
public static class SpendingIdeas
{
    public static readonly (long MinAmount, string Idea)[] Ideas =
    {
        (0, "aspoň skvělou historku pro kamarády (a jednu koblihu na útěchu)"),
        (500, "zlaté toaletní prkénko (no dobře, pozlacené)"),
        (1_000, "hromadu koblih a kávu na celý týden"),
        (2_000, "večeři v restauraci, kde nosí jídlo pod poklicí"),
        (3_000, "víkendový pobyt v lázních se saunou"),
        (5_000, "elektrickou koloběžku na cestu do práce"),
        (10_000, "zlatého psa (nebo aspoň hodně dobrého krmiva pro toho vašeho)"),
        (20_000, "bazén plný limonády na vlastní zahradě"),
        (40_000, "dovolenou, o jaké se vám až zdálo"),
        (80_000, "garáž plnou motorkářských bund a přileb"),
        (160_000, "hezkou chatu u vody"),
        (250_000, "elektrokolo a cestu kolem světa k tomu"),
        (500_000, "vlastní továrnu na koblihy ve vašem městě"),
        (1_000_000, "malý hrad v Podkrkonoší s padacím mostem"),
        (2_000_000, "vlastní ostrov (malý, ale úplně vlastní!)"),
        (4_000_000, "raketoplán, jezírko s labutěmi a zlatý trůn – život jako v pohádce"),
    };

    /// <summary>Vybírá ze dvou nejvyšších položek, na které výhra stačí.</summary>
    public static string Suggest(long amount, Random? rng = null)
    {
        rng ??= new Random();
        var options = Ideas.Where(i => amount >= i.MinAmount).Select(i => i.Idea).TakeLast(2).ToList();
        return options[rng.Next(options.Count)];
    }

    public static readonly string[] Friends =
    {
        "strýc Franta", "babička Jarmila", "kamarád Petr", "sousedka Alena",
        "pan učitel Novák", "sestřenice Klára", "děda Vašek",
    };
}
