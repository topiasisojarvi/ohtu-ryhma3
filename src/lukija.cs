using System;
using System.IO;

public class Lukija
{
    static readonly string OletusPolku = TiedostoPolku.Lahteet;
    public static List<string> Suorita(string? polku = null)
    {
        polku ??= TiedostoPolku.Lahteet;
        
        Console.WriteLine("Hakusana: (tyhjä=kaikki)");
        string hakusana = Console.ReadLine() ?? "";

        Console.WriteLine("Tyyppi (tyhjä=kaikki)");
        string tyyppi = Console.ReadLine() ?? "";

        Console.WriteLine("Julkaisuvuosi vähintään (tyhjä=kaikki)");
        int.TryParse(Console.ReadLine(), out int minVuosi);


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

            int.TryParse(osat[4], out int vuosi);

            bool tyyppiOk = string.IsNullOrEmpty(tyyppi) || osat[1].Equals(tyyppi, StringComparison.OrdinalIgnoreCase);
            bool vuosiOk = vuosi >= minVuosi;
            bool sanaOk = string.IsNullOrEmpty(hakusana) || rivi.Contains(hakusana, StringComparison.OrdinalIgnoreCase);

            if (tyyppiOk && vuosiOk && sanaOk)
            {
                suodatetut.Add(rivi);
                
            }

            rivi = lukija.ReadLine();
        }

        if (suodatetut.Count == 0)
        {

            Console.WriteLine("Tiedosto on tyhjä tai hakuehdoilla ei löytynyt yhtäkään lähdettä");
        }

        suodatetut.Sort();
        foreach (string lahde in suodatetut)
        {
            Console.WriteLine(lahde.Replace("|", " "));
        }
        return suodatetut;
    }
}