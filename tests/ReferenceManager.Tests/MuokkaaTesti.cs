using Xunit;
using System;
using System.IO;
using System.Linq;

namespace ReferenceManager.Tests;

[Collection("Konsolitestit")]
public class MuokkaaTestit
{
    [Fact]
    public void MuokkaaLahde_PaivittaaValitunKentanJaSailyttaaMuut()
    {
        var (rivit, tuloste) = AjaMuokkaa(
            new[]
            {
                "1|kirja|Clean Code|Robert C. Martin|2008",
                "2|artikkeli|No Silver Bullet|Fred Brooks|1986"
            },
            "1", "", "Clean Code (2. painos)", "", "");

        Assert.Equal("1|kirja|Clean Code (2. painos)|Robert C. Martin|2008", rivit[0]);
        Assert.Equal("2|artikkeli|No Silver Bullet|Fred Brooks|1986", rivit[1]);
        Assert.Contains("Lähde päivitetty.", tuloste);
    }

    [Fact]
    public void MuokkaaLahde_TyhjatSyotteet_SailyttaaKaikkiNykyisetTiedot()
    {
        var (rivit, _) = AjaMuokkaa(
            new[] { "1|kirja|Clean Code|Robert C. Martin|2008" },
            "1", "", "", "", "");

        Assert.Single(rivit);
        Assert.Equal("1|kirja|Clean Code|Robert C. Martin|2008", rivit[0]);
    }

    [Fact]
    public void MuokkaaLahde_KaikkiKentatUusiksi_PaivittaaKokoRivin()
    {
        var (rivit, _) = AjaMuokkaa(
            new[] { "1|kirja|Vanha|Tekijä|2000" },
            "1", "artikkeli", "Uusi otsikko", "Uusi tekijä", "2024");

        Assert.Equal("1|artikkeli|Uusi otsikko|Uusi tekijä|2024", rivit[0]);
    }

    [Fact]
    public void MuokkaaLahde_TuntematonId_EiMuutaTiedostoaJaTulostaaVirheen()
    {
        var alkuperaiset = new[]
        {
            "1|kirja|Clean Code|Robert C. Martin|2008",
            "2|artikkeli|No Silver Bullet|Fred Brooks|1986"
        };

        var (rivit, tuloste) = AjaMuokkaa(alkuperaiset, "99");

        Assert.Equal(alkuperaiset, rivit);
        Assert.Contains("Annettua ID:tä ei löytynyt.", tuloste);
    }

    [Fact]
    public void MuokkaaLahde_TiedostoaEiLoydy_TulostaaIlmoituksen()
    {
        string kansio = LuoKansio();
        string olematonTiedosto = Path.Combine(kansio, "ei_olemassa.txt");

        TextReader vanhaSyote = Console.In;
        TextWriter vanhaTulostus = Console.Out;
        var tulostus = new StringWriter();

        try
        {
            Console.SetIn(new StringReader(string.Empty));
            Console.SetOut(tulostus);

            Muokkaa.MuokkaaLahde(olematonTiedosto);

            Assert.Contains("Lähdetiedostoa ei löytynyt.", tulostus.ToString());
        }
        finally
        {
            Console.SetIn(vanhaSyote);
            Console.SetOut(vanhaTulostus);
            Directory.Delete(Directory.GetParent(kansio)!.FullName, true);
        }
    }

    [Fact]
    public void MuokkaaLahde_EiMuokattaviaLahteita_TulostaaIlmoituksen()
    {
        var alkuperaiset = new[]
        {
            "; kommenttirivi",
            "virheellinen rivi ilman tolppaa"
        };

        var (rivit, tuloste) = AjaMuokkaa(alkuperaiset);

        Assert.Equal(alkuperaiset, rivit);
        Assert.Contains("Ei muokattavia lähteitä.", tuloste);
    }

    [Fact]
    public void MuokkaaLahde_OhittaaKommenttirivitIdHaussa()
    {
        var (rivit, _) = AjaMuokkaa(
            new[]
            {
                "; 2|kirja|Kommentti|Tekijä|1999",
                "2|artikkeli|Oikea rivi|Kirjoittaja|2020"
            },
            "2", "", "Päivitetty otsikko", "", "");

        Assert.Equal("; 2|kirja|Kommentti|Tekijä|1999", rivit[0]);
        Assert.Equal("2|artikkeli|Päivitetty otsikko|Kirjoittaja|2020", rivit[1]);
    }

    [Fact]
    public void MuokkaaLahde_KysyyKaikkiMuokkauskentat()
    {
        var (_, tuloste) = AjaMuokkaa(
            new[] { "1|kirja|Nimi|Tekijä|2020" },
            "1", "", "", "", "");

        Assert.Contains("Valitse muokattavan lähteen ID:", tuloste);
        Assert.Contains("Tyyppi (kirja):", tuloste);
        Assert.Contains("Nimi (Nimi):", tuloste);
        Assert.Contains("Tekijä (Tekijä):", tuloste);
        Assert.Contains("Vuosiluku (2020):", tuloste);
    }

    private static string LuoKansio()
    {
        string juuri = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string data = Path.Combine(juuri, "data");
        Directory.CreateDirectory(data);
        return data;
    }

    // Aja Muokkaa.MuokkaaLahde ja palauta lopuksi tiedoston rivit ja tuloste
    private static (string[] rivit, string tuloste) AjaMuokkaa(string[]? alkuRivit, params string[] syotteet)
    {
        string kansio = LuoKansio();
        string tiedosto = Path.Combine(kansio, "lahteet.txt");

        if (alkuRivit != null)
            File.WriteAllLines(tiedosto, alkuRivit);

        TextReader vanhaSyote = Console.In;
        TextWriter vanhaTulostus = Console.Out;
        var tulostus = new StringWriter();

        try
        {
            string syoteTeksti = syotteet.Length == 0
                ? string.Empty
                : string.Join(Environment.NewLine, syotteet) + Environment.NewLine;

            Console.SetIn(new StringReader(syoteTeksti));
            Console.SetOut(tulostus);

            Muokkaa.MuokkaaLahde(tiedosto);

            string[] loppuRivit = File.Exists(tiedosto)
                ? File.ReadAllLines(tiedosto)
                : Array.Empty<string>();

            return (loppuRivit, tulostus.ToString());
        }
        finally
        {
            Console.SetIn(vanhaSyote);
            Console.SetOut(vanhaTulostus);
            Directory.Delete(Directory.GetParent(kansio)!.FullName, true);
        }
    }
}