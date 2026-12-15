using System;
using System.IO;
using System.Linq;

public class Muokkaa
{
    static readonly string polku = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "data", "lahteet.txt"));
    static readonly char[] TagiErottimet = { '#', ',', ' ' };
    public static void Suorita()
    {
        MuokkaaLahde(polku);
    }

    public static void MuokkaaLahde(string polku)
    {
        if (!File.Exists(polku))
        {
            Console.WriteLine("Lähdetiedostoa ei löytynyt."); return;
        }

        string[] rivit = File.ReadAllLines(polku);
        string[] lahderivit = rivit
            .Where(r => !r.TrimStart().StartsWith(';', StringComparison.Ordinal) && r.Contains('|'))
            .ToArray();

        if (lahderivit.Length == 0)
        {
            Console.WriteLine("Ei muokattavia lähteitä.");
            return;
        }

        Console.WriteLine("Valitse muokattavan lähteen ID:");
        foreach (string rivi in lahderivit)
        {
            Console.WriteLine(rivi.Replace("|", " "));
        }

        string id = (Console.ReadLine() ?? "").Trim();
        int indeksi = EtsiRiviIndeksiIdlla(rivit, id);

        if (indeksi == -1)
        {
            Console.WriteLine("Annettua ID:tä ei löytynyt.");
            return;
        }

        string[] osat = rivit[indeksi].Split('|');
        string nykyinenTyyppi = osat.Length > 1 ? osat[1] : "";
        string nykyinenNimi = osat.Length > 2 ? osat[2] : "";
        string nykyinenTekija = osat.Length > 3 ? osat[3] : "";
        string nykyinenVuosi = osat.Length > 4 ? osat[4] : "";
        string nykyinenTagit = osat.Length > 5 ? osat[5] : "";

        Console.WriteLine("Jätä kenttä tyhjäksi, jos haluat säilyttää nykyisen tiedon.");

        Console.Write($"Tyyppi ({nykyinenTyyppi}): ");
        string uusiTyyppi = LueTaiSailyta(Console.ReadLine(), nykyinenTyyppi);

        Console.Write($"Nimi ({nykyinenNimi}): ");
        string uusiNimi = LueTaiSailyta(Console.ReadLine(), nykyinenNimi);

        Console.WriteLine("Jos tekijöitä on useita, erota ne pilkulla (esim. Meikäläinen Matti, Vuori Jyrki).");
        Console.Write($"Tekijä ({nykyinenTekija}): ");
        string uusiTekija = LueTaiSailyta(Console.ReadLine(), nykyinenTekija);

        Console.Write($"Vuosiluku ({nykyinenVuosi}): ");
        string uusiVuosi = LueTaiSailyta(Console.ReadLine(), nykyinenVuosi);

        Console.WriteLine("Jos haluat lisätä useamman, erota pilkulla tai välilyönnillä");
        Console.Write($"Tagit ({nykyinenTagit}): ");
        string syoteTagit = Console.ReadLine() ?? "";
        string uudetTagit = string.IsNullOrWhiteSpace(syoteTagit)
            ? nykyinenTagit
            : NormalisoiTagit(syoteTagit);

        rivit[indeksi] = MuodostaMuokattuRivi(id, uusiTyyppi, uusiNimi, uusiTekija, uusiVuosi, uudetTagit);
        File.WriteAllLines(polku, rivit);

        Console.WriteLine("Lähde päivitetty.");

    }

    public static int EtsiRiviIndeksiIdlla(string[] rivit, string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return -1;

        for (int i = 0; i < rivit.Length; i++)
        {
            string rivi = rivit[i];
            if (rivi.TrimStart().StartsWith(';', StringComparison.Ordinal) || !rivi.Contains('|')) continue;

            string riviId = rivi.Split('|')[0].Trim();
            if (riviId == id.Trim()) return i;
        }

        return -1;
    }

    public static string LueTaiSailyta(string? syote, string nykyinenArvo)
    {
        return string.IsNullOrWhiteSpace(syote) ? nykyinenArvo : syote.Trim();
    }

    public static string NormalisoiTagit(string syote)
    {
        var tagit = syote
            .Split(TagiErottimet, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => "#" + t);
        return string.Join(", ", tagit);
    }

    public static string MuodostaMuokattuRivi(
        string id, string tyyppi, string nimi, string tekija, string vuosi, string tagit = "")
    {
        string rivi = string.Join("|", id.Trim(), tyyppi, nimi, tekija, vuosi);
        return string.IsNullOrWhiteSpace(tagit) ? rivi : rivi + "|" + tagit.Trim();
    }
}