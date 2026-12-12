using System;
class Program
{
    static ConsoleKey? LueValinta()
    {
        if (Console.IsInputRedirected)
        {
            string? rivi = Console.ReadLine();
            if (rivi == null)
            {
                return null;
            }

            if (rivi == "")
            {
                return ConsoleKey.Enter;
            }

            return Enum.TryParse<ConsoleKey>(rivi.Trim(), true, out var k) ? k : ConsoleKey.NoName;
        }
        return Console.ReadKey(true).Key;
    }

    static async Task Main()
    {
        Console.WriteLine("Ohjelma käynnistyy!!! ");
        Console.WriteLine("Valitse toiminto: \nEnter = lisää \nM = muokkaa \nP = poista \nL = lue \nB = muunna BibTeX-muotoon");

        ConsoleKey? valinta;
        while ((valinta = LueValinta()) != null)
        {
            if (valinta == ConsoleKey.Enter)
            {
                await Lisaa.Suorita();
            }

            if (valinta == ConsoleKey.M)
            {
                Muokkaa.Suorita();
            }

            if (valinta == ConsoleKey.P)
            {
                Poista.Suorita();
            }

            if (valinta == ConsoleKey.L)
            {
                Lukija.Suorita();
            }

            if (valinta == ConsoleKey.B)
            {
                BibtexMuunnin.Suorita();
            }
        }
    }
}