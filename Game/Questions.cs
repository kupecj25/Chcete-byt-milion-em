namespace Milionar.Game;

/// <summary>
/// Banka otázek – 5 a víc otázek na každou úroveň obtížnosti (1–15),
/// z každé úrovně se při startu hry náhodně vybere jedna.
/// (Stejná banka jako v Python verzi ~/milionar-python/milionar.py.)
/// </summary>
public static class Questions
{
    public static readonly IReadOnlyList<Question> All = new List<Question>
    {
        // Úroveň 1 – 500 Kč
        new("Kolik nohou má pes?", new[] { "3", "4", "5", "6" }, 1, 1),
        new("Jaké je hlavní město České republiky?", new[] { "Brno", "Praha", "Ostrava", "Plzeň" }, 1, 1),
        new("Kolik je 2 + 2?", new[] { "3", "5", "4", "6" }, 2, 1),
        new("Jakou barvu má zralý citron?", new[] { "Žlutou", "Modrou", "Fialovou", "Černou" }, 0, 1),
        new("Které zvíře štěká?", new[] { "Kočka", "Kráva", "Slepice", "Pes" }, 3, 1),

        // Úroveň 2 – 1 000 Kč
        new("Kolik měsíců má rok?", new[] { "10", "11", "13", "12" }, 3, 2),
        new("Které zvíře nám dává mléko?", new[] { "Ovce", "Kráva", "Koza", "Všechna tři" }, 3, 2),
        new("Jakou barvu má obvykle nebe za jasného dne?", new[] { "Zelenou", "Červenou", "Modrou", "Žlutou" }, 2, 2),
        new("Kolik dní má týden?", new[] { "5", "6", "8", "7" }, 3, 2),
        new("Kolik kol má běžné jízdní kolo?", new[] { "1", "2", "3", "4" }, 1, 2),

        // Úroveň 3 – 2 000 Kč
        new("Která je největší planeta sluneční soustavy?", new[] { "Mars", "Saturn", "Jupiter", "Země" }, 2, 3),
        new("Kolik minut má jedna hodina?", new[] { "30", "90", "100", "60" }, 3, 3),
        new("Které roční období následuje po zimě?", new[] { "Podzim", "Jaro", "Léto", "Zase zima" }, 1, 3),
        new("Ve kterém městě stojí Karlův most?", new[] { "Brno", "Olomouc", "Praha", "Plzeň" }, 2, 3),
        new("Kolik stran má trojúhelník?", new[] { "2", "3", "4", "5" }, 1, 3),

        // Úroveň 4 – 3 000 Kč
        new("Jaký je chemický vzorec vody?", new[] { "CO₂", "O₂", "H₂O", "NaCl" }, 2, 4),
        new("Kdo napsal drama Romeo a Julie?", new[] { "Charles Dickens", "William Shakespeare", "Oscar Wilde", "J. W. Goethe" }, 1, 4),
        new("Na kterém kontinentu stojí pyramidy v Gíze?", new[] { "V Asii", "V Africe", "V Jižní Americe", "V Austrálii" }, 1, 4),
        new("Při kolika °C se vaří voda za normálního tlaku?", new[] { "90 °C", "100 °C", "110 °C", "120 °C" }, 1, 4),
        new("Jaké je hlavní město Francie?", new[] { "Lyon", "Marseille", "Paříž", "Nice" }, 2, 4),

        // Úroveň 5 – 5 000 Kč
        new("Která řeka je nejdelší na území České republiky?", new[] { "Morava", "Labe", "Vltava", "Dyje" }, 2, 5),
        new("Ve kterém roce proběhla sametová revoluce?", new[] { "1968", "1989", "1945", "2001" }, 1, 5),
        new("Který oceán je největší na světě?", new[] { "Atlantský", "Indický", "Severní ledový", "Tichý" }, 3, 5),
        new("Která planeta je nejblíže Slunci?", new[] { "Venuše", "Merkur", "Mars", "Země" }, 1, 5),
        new("Kolik hráčů jednoho fotbalového týmu je zároveň na hřišti?", new[] { "9", "10", "12", "11" }, 3, 5),

        // Úroveň 6 – 10 000 Kč (jistota)
        new("Kdo napsal Pána prstenů?", new[] { "J. K. Rowlingová", "George R. R. Martin", "J. R. R. Tolkien", "C. S. Lewis" }, 2, 6),
        new("Která hora je nejvyšší na světě?", new[] { "K2", "Kilimandžáro", "Mount Everest", "Mont Blanc" }, 2, 6),
        new("Kdo namaloval obraz Mona Lisa?", new[] { "Vincent van Gogh", "Pablo Picasso", "Leonardo da Vinci", "Michelangelo" }, 2, 6),
        new("Ve kterém roce skončila druhá světová válka?", new[] { "1918", "1939", "1945", "1950" }, 2, 6),
        new("Kdo složil cyklus symfonických básní Má vlast?", new[] { "Antonín Dvořák", "Bedřich Smetana", "Leoš Janáček", "Josef Suk" }, 1, 6),
        new("Kdo byl prvním prezidentem Československa?", new[] { "Edvard Beneš", "T. G. Masaryk", "Emil Hácha", "Klement Gottwald" }, 1, 6),

        // Úroveň 7 – 20 000 Kč
        new("Ve kterém roce vzniklo samostatné Československo?", new[] { "1918", "1914", "1938", "1945" }, 0, 7),
        new("Ve kterém roce vstoupila Česká republika do Evropské unie?", new[] { "1999", "2004", "2007", "2013" }, 1, 7),
        new("Kolik planet má sluneční soustava?", new[] { "7", "9", "8", "10" }, 2, 7),
        new("Ve kterém roce poprvé přistál člověk na Měsíci?", new[] { "1959", "1965", "1969", "1972" }, 2, 7),
        new("Která hora je nejvyšší v České republice?", new[] { "Klínovec", "Sněžka", "Praděd", "Lysá hora" }, 1, 7),
        new("Kdo napsal Osudy dobrého vojáka Švejka za světové války?", new[] { "Karel Čapek", "Jaroslav Hašek", "Bohumil Hrabal", "Jan Neruda" }, 1, 7),

        // Úroveň 8 – 40 000 Kč
        new("Kdo napsal knihu Babička?", new[] { "Božena Němcová", "Karolina Světlá", "Alois Jirásek", "Josef Kajetán Tyl" }, 0, 8),
        new("Kdo složil operu Prodaná nevěsta?", new[] { "Antonín Dvořák", "Bedřich Smetana", "Leoš Janáček", "Bohuslav Martinů" }, 1, 8),
        new("Který chemický prvek má značku O?", new[] { "Osmium", "Kyslík", "Olovo", "Zlato" }, 1, 8),
        new("Které zvíře je nejrychlejším suchozemským savcem?", new[] { "Lev", "Gepard", "Kůň", "Antilopa" }, 1, 8),
        new("Ve kterém roce začala první světová válka?", new[] { "1912", "1914", "1916", "1918" }, 1, 8),
        new("Která hora je nejvyšší v Africe?", new[] { "Mount Kenya", "Kilimandžáro", "Toubkal", "Mont Blanc" }, 1, 8),

        // Úroveň 9 – 80 000 Kč
        new("Která vodní nádrž je rozlohou největší v České republice?", new[] { "Orlík", "Lipno", "Rožmberk", "Slapy" }, 1, 9),
        new("Který ostrov je největší na světě?", new[] { "Madagaskar", "Velká Británie", "Grónsko", "Borneo" }, 2, 9),
        new("Kolik kilometrů měří maratonská trať?", new[] { "32,195 km", "42,195 km", "52,195 km", "38,195 km" }, 1, 9),
        new("Který stát má v současnosti nejvíce obyvatel?", new[] { "Čína", "USA", "Indie", "Indonésie" }, 2, 9),
        new("Který přírodní materiál je nejtvrdší?", new[] { "Ocel", "Žula", "Diamant", "Křemen" }, 2, 9),
        new("Který prvek má v periodické tabulce protonové číslo 1?", new[] { "Helium", "Vodík", "Uhlík", "Lithium" }, 1, 9),

        // Úroveň 10 – 160 000 Kč
        new("Ve kterém roce se odehrála bitva u Slavkova?", new[] { "1805", "1812", "1620", "1757" }, 0, 10),
        new("Ve kterém roce se odehrála bitva na Bílé hoře?", new[] { "1620", "1648", "1526", "1805" }, 0, 10),
        new("Kdo v roce 1492 doplul do Ameriky?", new[] { "Vasco da Gama", "Fernão de Magalhães", "Kryštof Kolumbus", "James Cook" }, 2, 10),
        new("Ve kterém roce zemřel císař Karel IV.?", new[] { "1378", "1400", "1356", "1389" }, 0, 10),
        new("Kolik kostí má dospělý člověk?", new[] { "186", "206", "226", "246" }, 1, 10),
        new("Jaké je hlavní město Austrálie?", new[] { "Sydney", "Melbourne", "Canberra", "Perth" }, 2, 10),

        // Úroveň 11 – 250 000 Kč
        new("Který stát je nejmenší na světě?", new[] { "Monako", "San Marino", "Lichtenštejnsko", "Vatikán" }, 3, 11),
        new("Jakou chemickou značku má zlato?", new[] { "Ag", "Au", "Zn", "Gd" }, 1, 11),
        new("Kdo složil symfonii Z Nového světa?", new[] { "Bedřich Smetana", "Antonín Dvořák", "Leoš Janáček", "Josef Suk" }, 1, 11),
        new("Které z těchto hlavních měst leží na Dunaji?", new[] { "Praha", "Vídeň", "Varšava", "Berlín" }, 1, 11),
        new("Ve kterém roce byla založena Univerzita Karlova?", new[] { "1348", "1378", "1415", "1212" }, 0, 11),
        new("Kam přesunul císař Rudolf II. své sídlo v roce 1583?", new[] { "Do Vídně", "Do Prahy", "Do Innsbrucku", "Do Budína" }, 1, 11),

        // Úroveň 12 – 500 000 Kč
        new("Jak se jmenuje nejhlubší známá zatopená propast světa, která leží v ČR?", new[] { "Macocha", "Hranická propast", "Koněpruská propast", "Býčí skála" }, 1, 12),
        new("Jaká je přibližná rychlost světla ve vakuu?", new[] { "3 000 km/s", "30 000 km/s", "300 000 km/s", "3 000 000 km/s" }, 2, 12),
        new("Ve kterém roce byl v Kostnici upálen mistr Jan Hus?", new[] { "1405", "1415", "1420", "1434" }, 1, 12),
        new("Kdo sestrojil v Čechách první uzemněný bleskosvod?", new[] { "Prokop Diviš", "Josef Ressel", "František Křižík", "Jan Janský" }, 0, 12),
        new("Kdo byl prvním Čechoslovákem ve vesmíru?", new[] { "Oldřich Pelčák", "Ivan Bella", "Vladimír Remek", "Jurij Gagarin" }, 2, 12),

        // Úroveň 13 – 1 000 000 Kč (jistota)
        new("Ve kterém roce byla podepsána Mnichovská dohoda?", new[] { "1936", "1938", "1939", "1941" }, 1, 13),
        new("Kdo vynalezl lodní šroub?", new[] { "Prokop Diviš", "Josef Ressel", "František Křižík", "Jan Perner" }, 1, 13),
        new("Která hora je nejvyšší na Slovensku?", new[] { "Lomnický štít", "Gerlachovský štít", "Kriváň", "Rysy" }, 1, 13),
        new("Kolik let ve skutečnosti trvala stoletá válka?", new[] { "99", "100", "116", "130" }, 2, 13),
        new("Jakou chemickou značku má wolfram?", new[] { "Wo", "W", "Tu", "Wf" }, 1, 13),

        // Úroveň 14 – 2 000 000 Kč
        new("Který český lékař jako první rozdělil lidskou krev do čtyř skupin?", new[] { "J. E. Purkyně", "Jan Janský", "Josef Thomayer", "Eduard Albert" }, 1, 14),
        new("Ve kterém roce se odehrála bitva u Lipan?", new[] { "1419", "1420", "1434", "1452" }, 2, 14),
        new("Kolik symfonií složil Antonín Dvořák?", new[] { "5", "7", "9", "11" }, 2, 14),
        new("Kterému panovníkovi se přezdívalo „král železný a zlatý“?", new[] { "Karlu IV.", "Přemyslu Otakarovi II.", "Václavu II.", "Jiřímu z Poděbrad" }, 1, 14),
        new("Jak se jmenuje hlavní město Kanady?", new[] { "Toronto", "Montréal", "Vancouver", "Ottawa" }, 3, 14),

        // Úroveň 15 – 4 000 000 Kč
        new("Ve kterém roce poprvé vyšel Máchův Máj?", new[] { "1822", "1836", "1848", "1859" }, 1, 15),
        new("Který český panovník získal Zlatou bulou sicilskou dědičný královský titul?", new[] { "Vratislav II.", "Přemysl Otakar I.", "Vladislav II.", "Václav I." }, 1, 15),
        new("Ve kterém roce byl objeven Pluto?", new[] { "1846", "1904", "1930", "1951" }, 2, 15),
        new("Kolik let vládl Karel IV. jako český král?", new[] { "22", "28", "32", "40" }, 2, 15),
        new("Ve kterém roce bylo Národní divadlo v Praze poprvé otevřeno?", new[] { "1868", "1881", "1890", "1902" }, 1, 15),
    };
}
