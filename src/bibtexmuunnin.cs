using System;
using System.IO;
using System.Text;
public class BibtexMuunnin
{
    static string polku = "../../../../data/lahteet.txt";
    // Parametriton Suorita-metodi kutsuu parametrillista Suorita-metodia, joka suorittaa varsinaisen muunnoksen.
    public static void Suorita()
    {
        Suorita(Array.Empty<string>());
    }
    public static void Suorita(string[] args)
    {
        // Määritetään syöte- ja tulostetiedostojen polut.
        // Käyttäjä saa päättää tulostetiedoston nimen, mutta syötetiedosto on aina sama.
        Console.WriteLine("Anna tulostetiedoston nimi (ilman tiedostopäätettä):");
        string TiedostoNimi = Console.ReadLine();

        // Jos käyttäjä ei anna nimeä, ohjelma sulkeutuu.
        if (string.IsNullOrWhiteSpace(TiedostoNimi))
        {
            Console.WriteLine("Tiedoston nimeä ei annettu. Suljetaan ohjelma.");
            return;
        }

        string InputTiedosto = args.Length > 0 ? args[0] : polku;
        string OutputTiedosto = args.Length > 1 ? args[1] : "../../../../data/" + TiedostoNimi + ".bib";

        var sb = new StringBuilder();
        // Lasketaan countilla muunnettujen lähteiden määrä.
        int count = 0;

        // Luetaan syötetiedosto, jaotellaan rivit osiin "|" merkin perusteella ja kirjoitetaan ne BibTeX-muotoon tulostetiedostoon.
        foreach (var line in File.ReadLines(InputTiedosto))
        {
            if (line.StartsWith(";") || !line.Contains('|'))
            {
                continue;
            }

            var parts = line.Split('|');
            if (parts.Length < 5)
            {
                continue;
            }

            string id = parts[0];
            string tyyppi = parts[1];
            string nimi = parts[2];
            string tekija = parts[3];
            string vuosi = parts[4];

            sb.AppendLine($"@{tyyppi}{{{id},");
            sb.AppendLine($"  author={{ {tekija} }},");
            sb.AppendLine($"  title={{ {nimi} }},");
            sb.AppendLine($"  year={{ {vuosi} }}");
            sb.AppendLine("}");
            sb.AppendLine();

            count++;
        }
        File.WriteAllText(OutputTiedosto, sb.ToString());
        Console.WriteLine($"Muunnettiin {count} lähdettä tiedostoon {OutputTiedosto} BibTeX-muotoon.");
    }
}