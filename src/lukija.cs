using System;
using System.IO;
using System.Linq;

public class Lukija
{
    const string OletusPolku = "../../../../data/lahteet.txt";

    static string[] PilkoTagit(string teksti) =>
            teksti
                .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => t.StartsWith("#") ? t : "#" + t)
                .ToArray();

    
    public static List<string> Suorita(string polku = OletusPolku)
    {
        Console.WriteLine("Hakusana: (tyhjä=kaikki)");
        string hakusana = Console.ReadLine() ?? "";

        Console.WriteLine("Tyyppi (tyhjä=kaikki)");
        string tyyppi = Console.ReadLine() ?? "";

        Console.WriteLine("Julkaisuvuosi vähintään (tyhjä=kaikki)");
        int.TryParse(Console.ReadLine(), out int minVuosi);

        Console.WriteLine("Tagit (tyhjä=kaikki)");
        string tagit = Console.ReadLine() ?? "";
        string[] haettavatTagit = PilkoTagit(tagit);

        using StreamReader lukija = new StreamReader(polku);
        string? rivi;   
        
        List<string> suodatetut = new List<string> { };

        rivi = lukija.ReadLine();
        while (rivi != null)
        {

            if (string.IsNullOrWhiteSpace(rivi) || rivi.TrimStart().StartsWith(";"))
            {
                rivi = lukija.ReadLine();
                continue;
            }

            string[] osat = rivi.Split('|', StringSplitOptions.TrimEntries);
            if (osat.Length < 5)
            {
                rivi = lukija.ReadLine();
                continue;
            }

            string[] rivinTagit = osat.Length > 5 ? PilkoTagit(osat[5]) : Array.Empty<string>();

            bool tagitOk = haettavatTagit.All(h =>
            rivinTagit.Contains(h, StringComparer.OrdinalIgnoreCase));

            int.TryParse(osat[4], out int vuosi);

            bool tyyppiOk = string.IsNullOrEmpty(tyyppi) || osat[1].Equals(tyyppi, StringComparison.OrdinalIgnoreCase);
            bool vuosiOk = vuosi >= minVuosi;
            bool sanaOk = string.IsNullOrEmpty(hakusana) || rivi.Contains(hakusana, StringComparison.OrdinalIgnoreCase);

            if (tyyppiOk && vuosiOk && sanaOk && tagitOk)
            {
                suodatetut.Add(rivi);

            }

            rivi = lukija.ReadLine();
        }

        


        if (suodatetut.Count == 0)
        {

            Console.WriteLine("Tiedosto on tyhjä tai hakuehdoilla ei löytynyt yhtäkään lähdettä");
        }

        suodatetut = suodatetut
        .OrderBy(r =>
     {
         string tekijatKentta = r.Split('|', StringSplitOptions.TrimEntries)[3];
         string ekaTekija = tekijatKentta.Split(',', StringSplitOptions.TrimEntries)[0];
         string[] nimenOsat = ekaTekija.Split(' ', StringSplitOptions.RemoveEmptyEntries);
         return nimenOsat.Length > 0 ? nimenOsat[^1] : "";
     }, StringComparer.CurrentCultureIgnoreCase)
     .ToList();


        foreach (string lahde in suodatetut)
        {
            Console.WriteLine(lahde.Replace("|", " "));
        }
        return suodatetut;
    }
}