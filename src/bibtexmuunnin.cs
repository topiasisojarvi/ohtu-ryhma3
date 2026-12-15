using System;
using System.IO;
using System.Linq;
using System.Text;
public class BibtexMuunnin
{
    private static string OletusDataPolku(string tiedostonimi)
    {
        return Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "data", tiedostonimi));
    }

    private static string EnsimmaisenKirjoittajanSukunimi(string authors)
    {
        string ekaAuthor = authors.Split(',', StringSplitOptions.TrimEntries)[0];
        string[] nameParts = ekaAuthor.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return nameParts.Length == 0 ? "" : nameParts[^1];
    }

    // Parametriton Suorita-metodi kutsuu parametrillista Suorita-metodia, joka suorittaa varsinaisen muunnoksen.
    public static void Suorita()
    {
        Suorita(Array.Empty<string>());
    }
    public static void Suorita(string[] args)
    {
        // Määritetään syöte- ja tulostetiedostojen polut.
        Console.WriteLine("Anna syötetiedoston nimi (ilman tiedostopäätettä):");
        string? InputTiedostoNimi = Console.ReadLine();
        // Käyttäjä saa päättää tulostetiedoston nimen, mutta syötetiedosto on aina sama.
        Console.WriteLine("Anna tulostetiedoston nimi (ilman tiedostopäätettä):");
        string? TiedostoNimi = Console.ReadLine();

        // Jos käyttäjä ei anna nimeä, ohjelma sulkeutuu.
        if (string.IsNullOrWhiteSpace(TiedostoNimi))
        {
            Console.WriteLine("Tiedoston nimeä ei annettu. Suljetaan ohjelma.");
            return;
        }

        // Kysytään käyttäjältä minkälaisia suodatuksia hän haluaa tehdä lähteille. 
        // Tyhjä syöte tarkoittaa, että suodatusta ei tehdä kyseisen kentän osalta. 

        Console.WriteLine("Suodatetaan lähteitä. Jätä tyhjäksi, jos et halua suodattaa kyseisen kentän osalta.");

        Console.WriteLine("Hakusana (tyhjä = kaikki):");
        string hakusana = Console.ReadLine() ?? "";

        Console.WriteLine("Tyyppi (tyhjä = kaikki):");
        string tyyppiSuodatin = Console.ReadLine() ?? "";

        Console.WriteLine("Julkaisuvuosi vähintään (tyhjä = kaikki):");
        if (!int.TryParse(Console.ReadLine(), out int minVuosi)) minVuosi = 0;

        string InputTiedosto = args.Length > 0
            ? args[0]
            : OletusDataPolku(InputTiedostoNimi + ".txt");

        string OutputTiedosto = args.Length > 1
            ? args[1]
            : OletusDataPolku(TiedostoNimi + ".bib");

        string TempTiedosto = Path.GetTempFileName();
        try
        {
            File.Copy(InputTiedosto, TempTiedosto, true);

            var sb = new StringBuilder();
            var entries = new List<(string LastName, string Bibtex)>();
            // Lasketaan countilla muunnettujen lähteiden määrä.
            int count = 0;

            // Luetaan kopio, suodatetaan rivit ja kirjoitetaan ne BibTeX-muotoon.
            foreach (var line in File.ReadLines(TempTiedosto))
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith(";")) continue;
                var parts = line.Split('|', StringSplitOptions.TrimEntries);
                if (parts.Length < 5) continue;

                if (!int.TryParse(parts[4], out int julkaisuvuosi)) julkaisuvuosi = 0;
                bool tyyppiOk = string.IsNullOrEmpty(tyyppiSuodatin) ||
                    parts[1].Equals(tyyppiSuodatin, StringComparison.OrdinalIgnoreCase);
                bool vuosiOk = julkaisuvuosi >= minVuosi;
                bool sanaOk = string.IsNullOrEmpty(hakusana) ||
                    line.Contains(hakusana, StringComparison.OrdinalIgnoreCase);

                if (!tyyppiOk || !vuosiOk || !sanaOk) continue;
                string id = parts[0];
                string tyyppi = parts[1];
                string nimi = parts[2];
                string tekija = parts[3];
                string vuosi = parts[4];

                var entry = new StringBuilder();
                entry.AppendLine($"@{tyyppi}{{{id},");
                entry.AppendLine($"  author={{ {tekija} }},");
                entry.AppendLine($"  title={{ {nimi} }},");
                entry.AppendLine($"  year={{ {vuosi} }}");
                entry.AppendLine("}");
                entry.AppendLine();

                entries.Add((EnsimmaisenKirjoittajanSukunimi(tekija), entry.ToString()));
                count++;
            }
            foreach (var entry in entries.OrderBy(item => item.LastName, StringComparer.CurrentCultureIgnoreCase))
            {
                sb.Append(entry.Bibtex);
            }
            File.WriteAllText(OutputTiedosto, sb.ToString());
            Console.WriteLine($"Muunnettiin {count} lähdettä tiedostoon {OutputTiedosto} BibTeX-muotoon.");
        }
        finally
        {
            File.Delete(TempTiedosto);
        }
    }
}