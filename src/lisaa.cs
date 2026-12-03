using System.Net.Http;
using System.Text.Json;
//kirjastot lähteen DOI.llä lisäämiseen
public class Lisaa{
static string polku = "../data/lahteet.txt";
public static async Task Suorita()
    {
        Console.WriteLine("1) Lisää lähteen tiedot itse");
        Console.WriteLine("2) Lisää lähde DOI-tunnisteella");

        string valinta = Console.ReadLine() ?? "";

        if (valinta == "1"){LisaaLahde(polku);}
        else if (valinta == "2"){ await LisaaDoi();}
    }

public static void LisaaLahde(string polku)
    {
        string id = GetNextId(polku);
        Console.WriteLine($"ID: {id}");

        Console.Write("Tyyppi: ");
        string tyyppi = ValitseTyyppi();

        Console.Write("Nimi: ");
        string nimi = Console.ReadLine() ?? "";

        //Käydään kaikki tekijät läpi ja erotetaan ne pilkulla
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

        Console.Write("Vuosiluku: ");
        string vuosi = LueVuosi();

        string line = string.Join("|", id, tyyppi, nimi, tekija, vuosi);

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

        if (int.TryParse(syote, out int vuosi) && vuosi >= 1 && vuosi <= DateTime.Now.Year)
        {
            return vuosi.ToString();
        }

        Console.WriteLine("Anna kelvollinen vuosiluku.");
    }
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

//doi.n avulla lähteen lisääminen //todo: muutkin kuin Crossref!, virhe tarkistukset
public static async Task LisaaDoi()
{
    Console.Write("Anna DOI-tunniste: ");
    string doi = Console.ReadLine() ?? "";
    //"siistitään" DOi linkki
    doi = doi.Replace("https://doi.org/", "").Trim();

    //internet yhteys, luodaan Http-olio
    using HttpClient client = new HttpClient();

    try
    {
        string url = "https://api.crossref.org/works/" + doi;

        //haetaan tiedot JSON muodossa
        string json = await client.GetStringAsync(url);

        JsonElement tiedot = JsonDocument.Parse(json).RootElement.GetProperty("message");

        //lähteen nimi
        string nimi = tiedot.GetProperty("title")[0].GetString() ?? "";

        //kirjoittaja tai kirjoittajat
        string kirjoittajat = "";
        if (tiedot.TryGetProperty("author", out JsonElement authors))
        {
            foreach (JsonElement author in authors.EnumerateArray())
            {
                if (kirjoittajat != "") 
                kirjoittajat += ", ";
                kirjoittajat += author.GetProperty("given").GetString() + " " + author.GetProperty("family").GetString();
            }
        }

        //julkaisuvuosi
        string vuosi = tiedot.GetProperty("published").GetProperty("date-parts")[0][0].GetInt32().ToString();

        //tyyppi
        string tyyppi = tiedot.GetProperty("type").GetString() ?? "";

        //koitetaan etsiä sopiva tyyppi, Crossref ei omista tyyppiä "Video", joten ne valitettavasti menevät osioon "muu"
        if (tyyppi.Contains("article"))
        {tyyppi = "Artikkeli";}
        else if (tyyppi.Contains("book"))
        {tyyppi = "Kirja";}
        else if (tyyppi.Contains("web") || tyyppi.Contains("blog"))
        {tyyppi = "Verkkosivu";}
        else
        {tyyppi = "Muu";}
        
        Console.WriteLine("\nNimi: " + nimi);
        Console.WriteLine("\nTekijät: " + kirjoittajat);
        Console.WriteLine("\nVuosi: " + vuosi);
        Console.WriteLine("\nDOI: " + doi);
        Console.WriteLine("\nHaluatko lisätä edellä olevan lähteen (y/n):");
        
        //kysely lähteen lisäämiseen
        string valinta = Console.ReadLine() ?? "";

        if (valinta != "y"){
            Console.WriteLine("Lähteen lisääminen peruutettu.");
            return;
        }
        
        string id = GetNextId(polku);
        string line = string.Join("|", id.Trim(), tyyppi, nimi, kirjoittajat, vuosi);
        
        File.AppendAllText(polku, line + Environment.NewLine);
    }
    catch
    {
        Console.WriteLine("Lähteen hakeminen epäonnistui.");
    }
}


}
