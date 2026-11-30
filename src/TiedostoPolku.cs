using System;
using System.IO;

public static class TiedostoPolku
{
    public static readonly string Lahteet = EtsiTaiLuoPolku();

    private static string EtsiTaiLuoPolku()
    {
        string? kansio = AppContext.BaseDirectory;
        while (kansio != null)
        {
            string ehdokas = Path.Combine(kansio, "data", "lahteet.txt");
            if (File.Exists(ehdokas))
            {
                return ehdokas;
            }
            kansio = Directory.GetParent(kansio)?.FullName;
        }

        string oletusKansio = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(oletusKansio);
        string oletusTiedosto = Path.Combine(oletusKansio, "lahteet.txt");
        if (!File.Exists(oletusTiedosto))
        {
            File.WriteAllText(oletusTiedosto, "");
        }
        return oletusTiedosto;
    }
}