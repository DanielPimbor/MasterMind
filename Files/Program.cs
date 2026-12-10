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

int oszesJatek = nyeresek + vesztesek;

int winRate = (int)((double)nyeresek / oszesJatek * 100);

List<string> tippek = new List<string>();

List<string> szinKod = new List<string>();



//--------------------------------------------------------------------------------


// ----------------------------------- Metodusok -----------------------------------
void Logo()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════════╗
║                                                                  ║
║   __  __    _    ____ _____ _____ ____  __  __ ___ _   _ ____    ║
║  |  \/  |  / \  / ___|_   _| ____|  _ \|  \/  |_ _| \ | |  _ \   ║
║  | |\/| | / _ \ \___ \ | | |  _| | |_) | |\/| || ||  \| | | | |  ║
║  | |  | |/ ___ \ ___) || | | |___|  _ <| |  | || || |\  | |_| |  ║
║  |_|  |_/_/   \_\____/ |_| |_____|_| \_\_|  |_|___|_| \_|____/   ║
║                                                                  ║
╚══════════════════════════════════════════════════════════════════╝");
    Console.ResetColor();
}
void Menu()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("╔══════════════════════════════════╗");
    Console.WriteLine("║             FŐMENÜ               ║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine("║  [1]  Játék indítása             ║");
    Console.WriteLine("║  [2]  Szabályok                  ║");
    Console.WriteLine("║  [3]  Statisztika                ║");
    Console.WriteLine("║  [4]  Extra                      ║");
    Console.WriteLine("║  [0]  Kilépés                    ║");
    Console.WriteLine("╚══════════════════════════════════╝");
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

void valtozokClear()
{
    tippek.Clear();
    szinKod.Clear();
    probalkozasok = 0;
}
// ----------------------------------------------------------------------------------

Torol();

Logo();

NyomjBill();

do
{
    Torol();

    Menu();

    char billentyu = Console.ReadKey(true).KeyChar;

    if (char.IsDigit(billentyu))
    {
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
                if (probalkozasok == 10)
                {
                    Console.WriteLine("Vesztettél!");
                    Console.WriteLine($"A színkód:");
                    foreach (var szin in szinKod)
                    {
                        Konzol.Szinvaltas(szin);
                        Console.Write(szin);
                        Console.Write(" ");
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                }

                probalkozasok++;

                Console.WriteLine($"{probalkozasok}. probalkozás");

                if(probalkozasok == 10)
                {
                    Console.WriteLine("Vigyázz játékos, ez az utolsó próbálkozásod!");
                }

                Console.WriteLine("Tippelj 4 színt! (p, k, z, s, l, c)");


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
                    Console.Write(tipp);
                    Console.Write(" ");
                }

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.White;

                //---------------------ELLENORZES--------------------------

                int teli = 0;
                int ures = 0;
                int pont = 0;

                for (int i = 0; i < 4; i++)
                {
                    if (tippek[i] == szinKod[i])
                    {
                        teli++;
                    }
                    else if (szinKod.Contains(tippek[i]))
                    {
                        ures++;
                    }
                    else
                    {
                        pont++;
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

                if (tippek.SequenceEqual(szinKod)) //Akkor ad true értéket, ha a két sorozat elemei ugyanazok, ugyanabban a sorrendben.
                {
                    Console.WriteLine();
                    Konzol.Siker("Gratulálok! Kitaláltad a kódot!");
                    nyeresek++;
                    break;
                }

                //---------------------------ELLENORZES VEGE--------------------------------

                tippek.Clear();

                Console.WriteLine();

            } while (true);


            NyomjBill();
            break;

        case 2:
            Torol();

            Console.WriteLine("========== SZABÁLYOK ==========");
            Console.WriteLine("1. A játékban 6 különböző szín közül választhatsz.");
            Console.WriteLine("p - piros, k - kék, z - zöld, s - sárga, l - lila, c - cián");
            Console.WriteLine("2. A titkos kód 4 színből áll.");
            Console.WriteLine("3. Összesen 10 próbálkozásod van kitalálni a kódot.");
            Console.WriteLine("4. A teli kör azt jelenti, hogy egy szín jó helyen van.");
            Console.WriteLine("5. Az üres kör azt jelenti, hogy egy szín szerepel a kódban, de rossz helyen van.");
            Console.WriteLine("6. A pont azt jelenti, hogy egy szín NEM szerepel a kódban.");
            Console.WriteLine("7. Ha mind a 4 színt eltalálod a megfelelő helyen, megnyered a játékot!");
            Console.WriteLine("==============================");

            NyomjBill();

            break;

        case 3:
            Torol();

            Console.WriteLine("========== STATISZTIKA ==========");
            Console.WriteLine($"Összes játék: {oszesJatek}");
            Console.WriteLine($"Nyert: {nyeresek}");
            Console.WriteLine($"Vesztett: {vesztesek}");
            Console.WriteLine($"Nyertesség: {winRate}%");
            Console.WriteLine("==============================");

            NyomjBill();

            break;

        case 4:
            Torol();


            break;

        case 0:
            break;
    }

} while (valasztas != 0);
