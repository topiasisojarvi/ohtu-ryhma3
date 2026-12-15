using Xunit;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ReferenceManager.Tests;

[Collection("Konsolitestit")]
public class LisaaTestit
{
    [Fact]
    public void LisaaLahde_OlemassaOlevaTiedosto_KayttaaSeuraavaaIdta()
    {
        var (rivit, _) = AjaLisaa(
            new[]
            {
                "1|Kirja|Clean Code|Robert C. Martin|2008|",
                "2|Artikkeli|No Silver Bullet|Fred Brooks|1986|"
            },

            "1", "The Pragmatic Programmer", "Andrew Hunt", "", "1999", "");

        Assert.Equal(3, rivit.Length);
        Assert.Equal("3|Kirja|The Pragmatic Programmer|Andrew Hunt|1999|", rivit[2]);
    }

    [Fact]
    public void LisaaLahde_SailyttaaAiemmatRivit()
    {
        var alkuperaiset = new[]
        {
            "1|Kirja|Clean Code|Robert C. Martin|2008|",
            "2|Artikkeli|No Silver Bullet|Fred Brooks|1986|"
        };

        var (rivit, _) = AjaLisaa(alkuperaiset, "1", "Uusi", "Tekijä", "", "2020", "");

        Assert.Equal(alkuperaiset[0], rivit[0]);
        Assert.Equal(alkuperaiset[1], rivit[1]);
    }

    [Fact]
    public void LisaaLahde_TyhjaTiedosto_AloittaaIdsta1()
    {
        var (rivit, _) = AjaLisaa(
            Array.Empty<string>(),
            "1", "Uusi", "Tekijä", "", "2020", "");

        Assert.Single(rivit);
        Assert.StartsWith("1|", rivit[0]);
    }

    [Fact]
    public void LisaaLahde_IdtEivatPeräkkäisiä_KayttaaSuurinta_Plus1()
    {
        var (rivit, _) = AjaLisaa(
            new[]
            {
                "1|Kirja|A|B|2000|",
                "7|Kirja|C|D|2001|",
                "3|Kirja|E|F|2002|"
            },
            "1", "Uusi", "Tekijä", "", "2020", "");

        Assert.StartsWith("8|", rivit.Last());
    }

    [Fact]
    public void LisaaLahde_TulostaaUudenIdn()
    {
        var (_, tuloste) = AjaLisaa(
            new[] { "1|Kirja|A|B|2000|" },
            "1", "Uusi", "Tekijä", "", "2020", "");

        Assert.Contains("ID: 2", tuloste);
    }

    [Fact]
    public void LisaaLahde_KysyyKaikkiKentat()
    {
        var (_, tuloste) = AjaLisaa(null, "1", "Nimi", "Tekijä", "", "2020", "");

        Assert.Contains("Tyyppi:", tuloste);
        Assert.Contains("Nimi:", tuloste);
        Assert.Contains("Tekijä 1:", tuloste);
        Assert.Contains("Vuosiluku:", tuloste);
        Assert.Contains("Tagi 1:", tuloste);
    }

    [Fact]
    public void LisaaLahde_KaksiLisaysta_SaavatEriIdt()
    {
        string kansio = LuoKansio();
        string tiedosto = Path.Combine(kansio, "lahteet.txt");

        var vanhaSyote = Console.In;
        var vanhaTulostus = Console.Out;

        try
        {
            Console.SetOut(new StringWriter());

            Console.SetIn(new StringReader("1\nEnsimmäinen\nA\n\n2000\n\n"));

            Lisaa.LisaaLahde(tiedosto);

            Console.SetIn(new StringReader("1\nToinen\nB\n\n2001\n\n"));

            Lisaa.LisaaLahde(tiedosto);

            var rivit = File.ReadAllLines(tiedosto);

            Assert.Equal(2, rivit.Length);
            Assert.StartsWith("1|", rivit[0]);
            Assert.StartsWith("2|", rivit[1]);
        }
        finally
        {
            Console.SetIn(vanhaSyote);
            Console.SetOut(vanhaTulostus);

            Directory.Delete(Directory.GetParent(kansio)!.FullName, true);
        }
    }

    [Fact]
    public void LisaaLahde_UseampiTekija_ErotetaanPilkulla()
    {
        var (rivit, _) = AjaLisaa(null, "1", "Design Patterns",
            "Erich Gamma", "Richard Helm", "",
            "1994", "");

        Assert.Equal("1|Kirja|Design Patterns|Erich Gamma, Richard Helm|1994|", rivit[0]);
    }

    private static string LuoKansio()
    {
        string juuri = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        string data = Path.Combine(juuri, "data");

        Directory.CreateDirectory(data);

        return data;
    }

    // Ajaa Lisaa.LisaaLahde-metodin ja palauttaa
    // tiedoston rivit sekä konsoliin tulostetun tekstin.
    private static (string[] rivit, string tuloste) AjaLisaa(string[]? alkuRivit, params string[] syotteet)
    {
        string kansio = LuoKansio();
        string tiedosto = Path.Combine(kansio, "lahteet.txt");

        if (alkuRivit != null)
        {
            File.WriteAllLines(tiedosto, alkuRivit);
        }

        TextReader vanhaSyote = Console.In;
        TextWriter vanhaTulostus = Console.Out;

        var tulostus = new StringWriter();

        try
        {
            Console.SetIn(
                new StringReader(string.Join(Environment.NewLine, syotteet)));

            Console.SetOut(tulostus);
            Lisaa.LisaaLahde(tiedosto);

            return (File.ReadAllLines(tiedosto), tulostus.ToString());
        }
        finally
        {
            Console.SetIn(vanhaSyote);
            Console.SetOut(vanhaTulostus);

            Directory.Delete(Directory.GetParent(kansio)!.FullName, true);
        }
    }

    [Fact]
    public async Task LisaaDoi_OnnistunutHaku_TallentaaLahteen()
    {
        string kansio = LuoKansio();
        string tiedosto = Path.Combine(kansio, "lahteet.txt");

        TextReader vanhaSyote = Console.In;
        TextWriter vanhaTulostus = Console.Out;
        string vanhaPolku = Lisaa.polku;

        var tulostus = new StringWriter();

        try
        {
            Lisaa.polku = tiedosto;

            // DOI, ei tageja, tallennuksen vahvistus.
            Console.SetIn(new StringReader("10.1038/nature12373\n\ny\n"));

            Console.SetOut(tulostus);

            await Lisaa.LisaaDoi();

            Assert.True(File.Exists(tiedosto), tulostus.ToString());

            string rivi = Assert.Single(File.ReadAllLines(tiedosto));

            Assert.StartsWith("1|Artikkeli|", rivi);
            Assert.Contains("thermometry", rivi);
            Assert.Contains("Kucsko", rivi);
            Assert.Contains("|2013|", rivi);
        }
        finally
        {
            Lisaa.polku = vanhaPolku;

            Console.SetIn(vanhaSyote);
            Console.SetOut(vanhaTulostus);

            if (Directory.Exists(kansio))
            {
                Directory.Delete(kansio, true);
            }
        }
    }

    [Fact]
     public static void VirheellinenRivi_Ohitetaan()
    {
        string kansio = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(kansio);
        string tiedosto = Path.Combine(kansio, "lahteet.txt");

        try
        {
            File.WriteAllLines(tiedosto, new[]
            {
                "1|Kirja|Clean Code|Robert Martin|2008",
                "Virheellinen rivi",
                "2|Artikkeli|No Silver Bullet|Fred Brooks|1986"
            });

            TextReader vanhaSyote = Console.In;
            TextWriter vanhaTulostus = Console.Out;

            try
            {
                Console.SetIn(new StringReader("\n\n\n"));
                Console.SetOut(new StringWriter());

                var tulokset = Lukija.Suorita(tiedosto);

                Assert.Equal(2, tulokset.Count);
                Assert.Contains(tulokset, r => r.Contains("Clean Code"));
                Assert.Contains(tulokset, r => r.Contains("No Silver Bullet"));
                Assert.DoesNotContain(tulokset, r => r.Contains("Virheellinen"));
            }
            finally
            {
                Console.SetIn(vanhaSyote);
                Console.SetOut(vanhaTulostus);
            }
        }
        finally
        {
            Directory.Delete(kansio, true);
        }
    }
}
