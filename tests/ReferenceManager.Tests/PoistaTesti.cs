namespace ReferenceManager.Tests;

using Xunit;
using System.IO;

[Collection("Konsolitestit")]
public class UnitTest1
{
    [Fact]
    public void Suorita_PoistaaValitunLahteen()
    {
        //luodaan testikansio ja mallilähteet
        string testikansio = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        string dataKansio = Path.Combine(testikansio, "data");

        Directory.CreateDirectory(dataKansio);

        string tiedosto = Path.Combine(dataKansio, "lahteet.txt");

        File.WriteAllLines(tiedosto, new[]{
            "1|kirja|Clean Code|Robert C. Martin|2008",
            "2|artikkeli|No Silver Bullet|Fred Brooks|1986"
        });

        TextReader vanhaSyote = Console.In;

        try
        {
            //poistettava
            Console.SetIn(new StringReader("1"));

            Poista.Suorita(tiedosto);

            string[] rivit = File.ReadAllLines(tiedosto);

            Assert.DoesNotContain(rivit,
                rivi => rivi.StartsWith("1|"));

            Assert.Contains(rivit,
                rivi => rivi.StartsWith("2|"));
        }
        finally
        {
            Console.SetIn(vanhaSyote);
            Directory.Delete(testikansio, true);
        }
    }
}
