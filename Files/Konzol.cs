// Konzol.cs — a saját színes segédosztályunk (1.0)
// Használd nyugodtan! Hogy BELÜL hogyan működik, azt a D blokkban tanuljuk.
static class Konzol
{
    public static void Siker(string szoveg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✔ {szoveg}");
        Console.ResetColor();
    }

    public static void Veszteseg(string szoveg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"{szoveg}");
        Console.ResetColor();
    }

    public static void Hiba(string szoveg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"X {szoveg}");
        Console.ResetColor();
    }

    public static void Szinvaltas(string szoveg)
    {
        if (szoveg.Contains("p"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else if (szoveg.Contains("z"))
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (szoveg.Contains("k"))
        {
            Console.ForegroundColor = ConsoleColor.Blue;
        }
        else if (szoveg.Contains("s"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        else if (szoveg.Contains("l"))
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
        }
        else if (szoveg.Contains("c"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        Console.Write(szoveg);
        Console.ResetColor();
    }

    public static void Rang(string szoveg)
    {
        if (szoveg.Contains("Noob"))
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (szoveg.Contains("Pro"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else if (szoveg.Contains("Hacker"))
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
        }
        Console.Write(szoveg);
        Console.ResetColor();
    }
}