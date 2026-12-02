public class Lisaa{
static string polku = "../../../../data/lahteet.txt";
public static void Suorita()
    {
        LisaaLahde(polku);
    }

public static void LisaaLahde(string polku)
    {
        string id = GetNextId(polku);
        Console.WriteLine($"ID: {id}");

        string tyyppi = ValitseTyyppi();

        Console.Write("Nimi: ");
        string nimi = Console.ReadLine() ?? "";

        Console.WriteLine("Tekijät (tyhjä rivi + enter lopettaa lisäämisen):");
        var tekijat = new List<string>();
        while (true)
        {
            Console.Write($"Tekijä {tekijat.Count + 1}: ");
            string t = (Console.ReadLine() ?? "").Trim();
            if (t == "") break;
            tekijat.Add(t);
        }
        string tekija = string.Join(", ", tekijat);

        string vuosi = LueVuosi();

        string tagit = haeTagit();

        string line = string.Join("|", id, tyyppi, nimi, tekija, vuosi, tagit);

        File.AppendAllText(polku, line + Environment.NewLine);
    }

    static readonly string[] Tyypit = { "Kirja", "Artikkeli", "Verkkosivu", "Video", "Muu" };

static string ValitseTyyppi()
{
    while (true)
    {
        Console.WriteLine("Tyyppi:");
        for (int i = 0; i < Tyypit.Length; i++)
        {
            Console.WriteLine($"  {i + 1}) {Tyypit[i]}");
        }
        Console.Write("Valinta: ");

        string? syote = Console.ReadLine();
        if (syote == null) throw new EndOfStreamException("Syöte loppui.");

        if (int.TryParse(syote, out int valinta) && valinta >= 1 && valinta <= Tyypit.Length)
        {
            return Tyypit[valinta - 1];
        }

        Console.WriteLine("Virheellinen valinta, yritä uudelleen.\n");
    }
}

static string LueVuosi()
{
    while (true)
    {
        Console.Write("Vuosiluku: ");
        string? syote = Console.ReadLine();
        if (syote == null) throw new EndOfStreamException("Syöte loppui.");

        if (int.TryParse(syote, out int vuosi) && vuosi >= 1 && vuosi <= DateTime.Now.Year)
        {
            return vuosi.ToString();
        }

        Console.WriteLine("Anna kelvollinen vuosiluku.");
    }
}

private static string haeTagit()
{
    Console.WriteLine("Tagit (tyhjä rivi + enter lopettaa lisäämisen):");
    var tagit = new List<string>();
    while (true)
    {
        Console.Write($"Tagi {tagit.Count + 1}: ");
        string t = ("#" + Console.ReadLine() ?? "").Trim();
        if (t == "#") break;
        tagit.Add(t);
    }
    return string.Join(", ", tagit);
}
private static string GetNextId(string path)
{
    if (!File.Exists(path)) return "1";

    int maxId = File.ReadLines(path)
        .Where(l => !l.StartsWith(";") && l.Contains('|'))
        .Select(l => l.Split('|')[0])
        .Select(s => int.TryParse(s, out int n) ? n : 0)
        .DefaultIfEmpty(0)
        .Max();

    return (maxId + 1).ToString();
}


}
