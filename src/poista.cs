using System;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Collections.Generic;

public class Poista
{
    static readonly string OletusPolku = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "data", "lahteet.txt"));

    public static void Suorita()
    {
        Suorita(OletusPolku);
    }

    public static void Suorita(string polku)
    {
        Console.WriteLine("Valitse poistettava lähde: ");

        List<string> rivit = new();

        foreach (string rivi in File.ReadLines(polku))
        {
            if (!rivi.TrimStart().StartsWith(";"))
            {
                Console.WriteLine(rivi);
            }
        }

        string? poistettavanId = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(poistettavanId))
        {
            Console.WriteLine("Virheellinen syöte, mitään ei poistettu.");
            return;
        }

        poistettavanId = poistettavanId.Trim();

        string[] kaikkiRivit = File.ReadAllLines(polku);

        string[] uudetRivit = kaikkiRivit
            .Where(rivi => !rivi.TrimStart().StartsWith(poistettavanId + "|"))
            .ToArray();

        File.WriteAllLines(polku, uudetRivit);

        Console.WriteLine("Lähde poistettu");
    }

}