/* 6 lehetséges szín, 4 helyes szín, teli kor = jo helyen van, ures kor = benne van de rossz helye, 10 próbálkozás, 4 feher kor nyer*/

// 1-piros, 2-kék, 3-zöld, 4-sárga, 5-lila, 6-rózsaszín

using System.Reflection.Metadata;

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

//----------------------------------- Változók -----------------------------------

int valasztas;

int nyeresek = 0;  

int vesztesek = 0;

int probalkozasok = 0;

List<string> tippek = new List<string>();

List<string> szinKod = new List<string>();

string rang = "";


//--------------------------------------------------------------------------------


// ----------------------------------- Metodusok -----------------------------------
//kozepre igazito
void Kozepre(string szoveg)
{
    int behuzas = Math.Max(0, (Console.WindowWidth - szoveg.Length) / 2);
    Console.WriteLine(new string(' ', behuzas) + szoveg);
}

void Logo()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Kozepre("╔══════════════════════════════════════════════════════════════════╗");
    Kozepre("║                                                                  ║");
    Kozepre(@"║   __  __    _    ____ _____ _____ ____  __  __ ___ _   _ ____    ║");
    Kozepre(@"║  |  \/  |  / \  / ___|_   _| ____|  _ \|  \/  |_ _| \ | |  _ \   ║");
    Kozepre(@"║  | |\/| | / _ \ \___ \ | | |  _| | |_) | |\/| || ||  \| | | | |  ║");
    Kozepre(@"║  | |  | |/ ___ \ ___) || | | |___|  _ <| |  | || || |\  | |_| |  ║");
    Kozepre(@"║  |_|  |_/_/   \_\____/ |_| |_____|_| \_\_|  |_|___|_| \_|____/   ║");
    Kozepre("║                                                                  ║");
    Kozepre("╚══════════════════════════════════════════════════════════════════╝");
    Console.ResetColor();
}
void Menu()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Kozepre("╔══════════════════════════════════╗");
    Kozepre("║             FŐMENÜ               ║");
    Kozepre("╠══════════════════════════════════╣");
    Kozepre("║  [1]  Játék indítása             ║");
    Kozepre("║  [2]  Szabályok                  ║");
    Kozepre("║  [3]  Statisztika                ║");
    Kozepre("║  [0]  Kilépés                    ║");
    Kozepre("╚══════════════════════════════════╝");
    Console.ResetColor();
}


//termaltisztito
void Torol()
{
    Console.Clear();
    Console.Write("\x1b[3J"); //töröljük a scrollbacket is
}


//tovabb billenytu
void NyomjBill()
{
    Console.WriteLine();
    Console.WriteLine("Nyomj meg egy billentyűt a menühöz...");
    Console.ReadKey(true);
}

//valtozo tisztito
void valtozokClear()
{
    tippek.Clear();
    szinKod.Clear();
    probalkozasok = 0;
}

//CIMSZIN

void Cim(string szoveg)
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine(szoveg);
    Console.ResetColor();
}


// ------------------MAGA A JÁTÉK ---------------------------------------

void Jatek(int maxProba)
{

    Torol();

    valtozokClear();

    // SZINKOD LETREJON
    for (int i = 0; i < 4; i++)
    {
        Random rnd = new Random();
        int szin = rnd.Next(1, 7); // 1 és 6 közötti véletlenszám
        if (szin == 1)
        {
            szinKod.Add("p");
        }
        else if (szin == 2)
        {
            szinKod.Add("k");
        }
        else if (szin == 3)
        {
            szinKod.Add("z");
        }
        else if (szin == 4)
        {
            szinKod.Add("s");
        }
        else if (szin == 5)
        {
            szinKod.Add("l");
        }
        else if (szin == 6)
        {
            szinKod.Add("c");
        }
    }

    do
    {
        if (probalkozasok == maxProba)
        {
            Console.WriteLine("Vesztettél!");
            Console.WriteLine($"A színkód:");
            foreach (var szin in szinKod)
            {
                Konzol.Szinvaltas(szin);
            }
            Console.ForegroundColor = ConsoleColor.White;
            break;
        }

        probalkozasok++;

        Cim($"======== {probalkozasok}. probalkozás ========\n");

        if (probalkozasok == 10)
        {
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine("\u001b[3m!!!!!Vigyázz játékos, ez az utolsó próbálkozásod!!!!!\n");
            Console.ResetColor();
        }

        Console.Write("Tippelj 4 színt! (");
        Konzol.Szinvaltas("p   ");
        Konzol.Szinvaltas("k   ");
        Konzol.Szinvaltas("z   ");
        Konzol.Szinvaltas("s   ");
        Konzol.Szinvaltas("l   ");
        Konzol.Szinvaltas("c");
        Console.WriteLine(")\n");


        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Add meg a(z) {i + 1}. színt: ");

            char tipp = char.ToLower(Console.ReadKey(true).KeyChar);

            if (tipp == 'p' || tipp == 'k' || tipp == 'z' ||
                tipp == 's' || tipp == 'l' || tipp == 'c')
            {
                tippek.Add(tipp.ToString());
                Console.WriteLine(tipp);
            }

            else if (tipp == '0')
            {
                return;
            }

            else if (tipp == '-')
            {
                i -= 2;
                tippek.Remove(tippek[i+1]);
                Console.WriteLine();
            }

            else
            {
                Console.WriteLine("Érvénytelen szín! Próbáld újra.");
                i--;
            }
        }

        Console.WriteLine();

        foreach (var tipp in tippek)
        {
            Konzol.Szinvaltas(tipp);
            Console.Write(" ");
        }

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;

        //---------------------ELLENORZES--------------------------

        int teli = 0;
        int ures = 0;
        int pont = 0;

        List<string> maradek = new List<string>(szinKod); // a kód másolata

        // 1. kör: teli körök (a megtalált színt kivesszük a másolatból)
        for (int i = 0; i < 4; i++)
        {
            if (tippek[i] == szinKod[i])
            {
                teli++;
                maradek.Remove(tippek[i]);
            }
        }

        // 2. kör: üres körök és pontok
        for (int i = 0; i < 4; i++)
        {
            if (tippek[i] != szinKod[i])
            {
                if (maradek.Contains(tippek[i]))
                {
                    ures++;
                    maradek.Remove(tippek[i]);
                }
                else
                {
                    pont++;
                }
            }
        }

        for (int i = 0; i < teli; i++)
        {
            Console.Write("\u25CF "); // ● teli kör
        }

        for (int i = 0; i < ures; i++)
        {
            Console.Write("\u25CB "); // ○ üres kör
        }

        for (int i = 0; i < pont; i++)
        {
            Console.Write("\u2022 "); // • dot
        }

        Console.WriteLine();
        Console.WriteLine();

        if (tippek.SequenceEqual(szinKod)) //Akkor ad true értéket, ha a két sorozat elemei ugyanazok, ugyanabban a sorrendben.
        {
            Console.WriteLine();
            Konzol.Siker("Gratulálok! Kitaláltad a kódot!");
            nyeresek++;
            break;
        }

        //---------------------------ELLENORZES VEGE--------------------------------

        tippek.Clear();

    } while (true);


    NyomjBill();
}

// ----------------------------------------------------------------------------------

do
{

    Torol();

    Logo();

    Menu();

    char billentyu = Console.ReadKey(true).KeyChar;

    if (char.IsDigit(billentyu))
    {
        // A billentyű karakter (pl. '3'), nem szám. Minden karakternek van belső kódja ('0' = 48, '1' = 49, '2' = 50, '3' = 51...).
        // Ha kivonjuk belőle a '0'-t, megkapjuk a számértéket: '3' - '0' = 51 - 48 = 3
        valasztas = billentyu - '0';   // '3' karakterből 3-as szám lesz
    }
    else
    {
        valasztas = -1;                // érvénytelen billentyű, nem lép ki
    }

    Console.WriteLine();

    switch (valasztas)
    {
        case 1:
            Torol();

            if (nyeresek >= 10)
            {
                rang = "Hacker";

            }
            else if (nyeresek >= 5)
            {
                rang = "Pro";
            }
            else
            {
                rang = "Noob";
            }

            Cim("================= Köszöntelek a játékban! ===================");
            Console.WriteLine();
            Console.WriteLine("A rangod alapján fogsz játszani: (pl. Noob - 10 próbálkozás, Pro - 8 próbálkozás, Hacker - 6 próbálkozás)");
            Console.WriteLine();
            Console.Write("Rangod:");
            Konzol.Rang(rang);
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy billentyűt a játékhoz...");
            Console.ReadKey(true);

            Torol();

            Console.WriteLine("A rangod: ");
            Konzol.Rang(rang);

            if (rang == "Hacker")
            {
                Console.WriteLine("6 próbálkozási lehetőséged van.");
                Jatek(6); // 6 próbálkozás
            }
            else if (rang == "Pro")
            {
                Console.WriteLine("8 próbálkozási lehetőséged van.");
                Jatek(8); // 8 próbálkozás
            }
            else
            {
                Console.WriteLine("10 próbálkozási lehetőséged van.");
                Jatek(10); // 10 próbálkozás
            }

            break;

        case 2:
            Torol();

            Cim("========== SZABÁLYOK ==========");
            Console.WriteLine("\n\n1. A játékban 6 különböző szín közül választhatsz.\n");
            Console.WriteLine("(p - piros, k - kék, z - zöld, s - sárga, l - lila, c - cián)\n");
            Console.WriteLine("2. A titkos kód 4 színből áll.\n");
            Console.WriteLine("3. Több nyereség - Nagyobb rang\n");
            Console.WriteLine("4. A teli kör azt jelenti, hogy egy szín jó helyen van.\n");
            Console.WriteLine("5. Az üres kör azt jelenti, hogy egy szín szerepel a kódban, de rossz helyen van.\n");
            Console.WriteLine("6. A pont azt jelenti, hogy egy szín NEM szerepel a kódban.\n");
            Console.WriteLine("7. Ha mind a 4 színt eltalálod a megfelelő helyen, megnyered a játékot!\n");
            Console.WriteLine("8. FONTOS: Játék közben a 0-ával tudsz visszalépni, - jellel pedig egy tippet visszalépni.\n\n");
            Cim("==============================");

            NyomjBill();

            break;

        case 3:
            Torol();

            int oszesJatek = nyeresek + vesztesek;
            int winRate = 0;

            if (oszesJatek > 0)
            {
                winRate = (int)((double)nyeresek * 100 / oszesJatek);
            }

            Cim("========== STATISZTIKA ========");
            Console.WriteLine($"\n\nÖsszes játék: {oszesJatek}\n");
            Console.WriteLine($"Nyert: {nyeresek}\n");
            Console.WriteLine($"Vesztett: {vesztesek}\n");
            Console.WriteLine($"Nyertesség: {winRate}%\n\n");
            Cim("==============================");

            NyomjBill();

            break;

        case 0:
            Torol();

            break;
    }

} while (valasztas != 0);


// ÖTLET: te talalod ki a szint es a gep kitalalja ki a szintet, es a gep kitalalja a te szintedet.