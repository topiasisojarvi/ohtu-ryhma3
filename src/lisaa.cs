using System.Net.Http;
using System.Text.Json;
//kirjastot lähteen DOI.llä lisäämiseen
public class Lisaa{

public static string polku = "../../../../data/lahteet.txt";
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

        string tyyppi = ValitseTyyppi();

        Console.Write("Nimi: ");
        string nimi = Console.ReadLine() ?? "";

        Console.WriteLine("Tekijät (tyhjä rivi + enter lopettaa lisäämisen):");
        var tekijat = new List<string>();
        while (true)
        {
            Console.Write($"Tekijä {tekijat.Count + 1}: ");
            string t = (Console.ReadLine() ?? "").Trim();
            if (t == "")
            {
                break;
            }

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
        if (syote == null)
            {
                throw new EndOfStreamException("Syöte loppui.");
            }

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
        if (syote == null)
            {
                throw new EndOfStreamException("Syöte loppui.");
            }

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
        if (t == "#")
            {
                break;
            }

            tagit.Add(t);
    }
    return string.Join(", ", tagit);
}

private static string GetNextId(string path)
{
    if (!File.Exists(path))
        {
            return "1";
        }

        int maxId = File.ReadLines(path)
        .Where(l => !l.StartsWith(";") && l.Contains('|'))
        .Select(l => l.Split('|')[0])
        .Select(s => int.TryParse(s, out int n) ? n : 0)
        .DefaultIfEmpty(0)
        .Max();

    return (maxId + 1).ToString();
}


//doi:n avulla lähteen lisääminen
public static async Task LisaaDoi()
{
    Console.Write("Anna DOI-tunniste: ");
    string doi = (Console.ReadLine() ?? "").Trim();

    //poistetaan etuliitteet (https://doi.org/, doi: jne.)
    int alku = doi.IndexOf("10.");
    if (alku < 0)
    {
        Console.WriteLine("Virheellinen DOI-tunniste.");
        return;
    }
    doi = doi.Substring(alku);

    //yhteys DOI-palveluun
    using HttpClient client = new HttpClient();
    //tiedot json muodossa
    client.DefaultRequestHeaders.Add("Accept", "application/vnd.citationstyles.csl+json");

    try
    {
        //lähteen tiedot
        string json = await client.GetStringAsync("https://doi.org/" + Uri.EscapeDataString(doi).Replace("%2F", "/"));
        using JsonDocument dokumentti = JsonDocument.Parse(json);
        JsonElement tiedot = dokumentti.RootElement;

        //otsikko voi olla teksti tai lista
        string nimi = "";
        if (tiedot.TryGetProperty("title", out var otsikko))
        {
            if (otsikko.ValueKind == JsonValueKind.Array && otsikko.GetArrayLength() > 0)
                {
                    nimi = Siisti(otsikko[0].GetString());
                }
                else if (otsikko.ValueKind == JsonValueKind.String)
                {
                    nimi = Siisti(otsikko.GetString());
                }
            }

        //tekijät
        var tekijat = new List<string>();
        if (tiedot.TryGetProperty("author", out var authors))
        {
            foreach (var author in authors.EnumerateArray())
            {
                string t = Siisti(Kentta(author, "given") + " " + Kentta(author, "family"));
                if (t == "")
                    {
                        t = Siisti(Kentta(author, "literal"));
                    }

                    if (t == "")
                    {
                        t = Siisti(Kentta(author, "name"));
                    }

                    if (t != "")
                    {
                        tekijat.Add(t);
                    }
                }
        }
        string kirjoittajat = string.Join(", ", tekijat);

        //julkaisuvuosi
        string vuosi = "";
        if (tiedot.TryGetProperty("issued", out var julkaistu) &&
            julkaistu.TryGetProperty("date-parts", out var osat) &&
            osat.GetArrayLength() > 0 && osat[0].GetArrayLength() > 0)
        {
            vuosi = osat[0][0].ToString();
        }

        //kysytään tägit
        string tagit = "";
        Console.Write("\nLisää tägejä t, tyhjä rivi jatkaa ohjelmaa: ");
        string? vastaus = Console.ReadLine();
        if  (vastaus?.Trim().ToLower() == "t")
        {
            tagit = haeTagit();
        }

        //Muutetaan mahdolliset palvelusta saadut tyypit omiksi tyypeiksi, = muu jos ei löydy meidän tyypeistä
        string raaka = Kentta(tiedot, "type").ToLower();
        string tyyppi = "Muu";
        if (raaka.Contains("article"))
            {
                tyyppi = "Artikkeli";
            }
            else if (raaka.Contains("book") || raaka == "chapter")
            {
                tyyppi = "Kirja";
            }
            else if (raaka.Contains("web") || raaka.Contains("blog"))
            {
                tyyppi = "Verkkosivu";
            }
            else if (raaka == "motion_picture")
            {
                tyyppi = "Video";
            }

            Console.WriteLine("\nNimi: " + nimi);
        Console.WriteLine("Tekijät: " + kirjoittajat);
        Console.WriteLine("Vuosi: " + vuosi);
        Console.WriteLine("Tyyppi: " + tyyppi);
        Console.WriteLine("DOI: " + doi);

        Console.Write("\nHaluatko lisätä edellä olevan lähteen (y/n). (Voit muokata myöhemmin): ");

        if ((Console.ReadLine() ?? "").Trim().ToLower() != "y")
        {
            Console.WriteLine("Lähdettä ei lisätty.");
            return;
        }

        //tallennettav rivi
        string line = string.Join("|", GetNextId(polku), tyyppi, nimi, kirjoittajat, vuosi, tagit);

        File.AppendAllText(polku, line + Environment.NewLine);
        Console.WriteLine("Lähde on lisätty");
    }
    catch (Exception e)
    {
        Console.WriteLine("Lähteen hakeminen epäonnistui: " + e.Message);
    }
}


//hakee json oliosta halutun tekstikentän
private static string Kentta(JsonElement e, string avain)
{
    if (e.TryGetProperty(avain, out var arvo))
    {
        if (arvo.ValueKind == JsonValueKind.String)
        {
            return arvo.GetString() ?? "";
        }
    }

    return "";
}


//Siivoaa ylimääräiset välit, sekä "|", koska käytämme niitä erottimina
private static string Siisti(string? teksti)
{
    if (teksti == null)
    {
        teksti = "";
    }

    teksti = teksti.Replace("|", " ");

    string[] sanat = teksti.Split(
        (char[]?)null,StringSplitOptions.RemoveEmptyEntries
    );

    return string.Join(" ", sanat);
}


//tallentaa rivin ja varmistaa oikean rivinvaihdon
private static void tallennaRivi(string polku, string line)
{
    string[] rivit = File.Exists(polku)
        ? File.ReadAllLines(polku)
        : Array.Empty<string>();

    using (StreamWriter kirjoittaja = new StreamWriter(polku))
    {
        foreach (string rivi in rivit)
        {
            if (!string.IsNullOrWhiteSpace(rivi))
            {
                kirjoittaja.WriteLine(rivi);
            }
        }

        kirjoittaja.WriteLine(line);
    }
}


}