/* 6 lehetséges szín, 4 helyes szín, teli kor = jo helyen van, ures kor = benne van de rossz helye, 10 próbálkozás, 4 feher kor nyer*/

// 1-piros, 2-kék, 3-zöld, 4-sárga, 5-lila, 6-rózsaszín

//----------------------------------- Változók -----------------------------------

using System.Reflection.Metadata;

int valasztas;

string jelszo = "1245";

int nyeresek = 0;  

int vesztesek = 0;

int probalkozasok = 0;

int oszesJatek = nyeresek + vesztesek;

int winRate = (int)((double)nyeresek / oszesJatek * 100);

List<string> tippek = new List<string>();

List<string> szinKod = new List<string>();

//--------------------------------------------------------------------------------


// ----------------------------------- Metodusok -----------------------------------

void Menu()
{
    Konzol.Cim("FŐMENÜ");
    Console.WriteLine("[1] Játék indítása");
    Console.WriteLine("[2] Szabályok");
    Console.WriteLine("[3] Statisztika");
    Console.WriteLine("[4] Extra");
    Console.WriteLine("[0] Kilépés");
    Console.Write("Választás: ");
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

Console.WriteLine("Üdvözöllek a Mastermind projektemben!");

NyomjBill();

do
{
    Torol();

    Menu();

    if (!int.TryParse(Console.ReadLine(), out valasztas))
    {
        valasztas = -1;  // érvénytelen érték, így a default ág fut le, és nem lép ki
    }
    Console.WriteLine();


    switch (valasztas)
    {
        case 1:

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
                    szinKod.Add("r");
                }
            }

            do 
            {
                probalkozasok++;

                if(probalkozasok == 10)
                {
                    Console.WriteLine("Vigyázz játékos, ez az utolsó próbálkozásod!");
                }

                Console.WriteLine("Tippelj 4 színt! (p, k, z, s, l, r)");


                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"Add meg a(z) {i + 1}. színt: ");

                    char tipp = char.ToLower(Console.ReadKey(true).KeyChar);

                    if (tipp == 'p' || tipp == 'k' || tipp == 'z' ||
                        tipp == 's' || tipp == 'l' || tipp == 'r')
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

                foreach (var tipp in tippek)
                {
                    Konzol.Szinvaltas(tipp);
                    Console.Write(tipp);
                    Console.Write(" ");
                }

                Console.ForegroundColor = ConsoleColor.White;

                foreach (var tipp in tippek)
                {
                    if (szinKod.Contains(tipp))
                    {
                        if (szinKod.IndexOf(tipp) == tippek.IndexOf(tipp))
                        {
                            Console.Write("● "); // teli kör
                        }
                        else
                        {
                            Console.Write("○ "); // üres kör
                        }
                    }
                }

                if (tippek.SequenceEqual(szinKod)) //Akkor ad true értéket, ha a két sorozat elemei ugyanazok, ugyanabban a sorrendben.
                {
                    Konzol.Siker("Gratulálok! Kitaláltad a kódot!");
                    nyeresek++;
                    break;
                }
            } while (true);


            NyomjBill();
            break;

        case 2:
            Console.WriteLine("========== SZABÁLYOK ==========");
            Console.WriteLine("1. A játékban 6 különböző szín közül választhatsz.");
            Console.WriteLine("p - piros, k - kék, z - zöld, s - sárga, l - lila, r - rózsaszín");
            Console.WriteLine("2. A titkos kód 4 színből áll.");
            Console.WriteLine("3. Összesen 10 próbálkozásod van kitalálni a kódot.");
            Console.WriteLine("4. A teli kör azt jelenti, hogy a szín jó helyen van.");
            Console.WriteLine("5. Az üres kör azt jelenti, hogy a szín szerepel a kódban, de rossz helyen van.");
            Console.WriteLine("6. Ha mind a 4 színt eltalálod a megfelelő helyen, megnyered a játékot!");
            Console.WriteLine("==============================");

            NyomjBill();

            break;

        case 3:
            Console.WriteLine("========== STATISZTIKA ==========");
            Console.WriteLine($"Összes játék: {oszesJatek}");
            Console.WriteLine($"Nyert: {nyeresek}");
            Console.WriteLine($"Vesztett: {vesztesek}");
            Console.WriteLine($"Nyertesség: {winRate}%");
            Console.WriteLine("==============================");

            NyomjBill();

            break;

        case 4:
            Console.WriteLine("\x1B[3mOlvasd el a szabályokat!\nKeresd meg az - A - magánhangzókat!\nHa helyes a jelszavad,\nÜres zsebed nem marad!\n\x1B[0m");
            Console.WriteLine("Segítség: s'O,r:s?Z.á-M*O/k\n");
            Console.WriteLine("3 tipped lehet, s ha rosszul tippelsz, elveszíted fejed!\n");

            Console.Write("Add meg a titkos jelszót: ");
            string beirtJelszo = Console.ReadLine();

            int n = 3;

            if (beirtJelszo == jelszo)
            {
                Torol();

                Console.WriteLine("");

            }
            else
            {
                Console.WriteLine($"Hibás jelszó! {n-1} tipped maradt.");
                if (n == 0)
                {
                    Console.WriteLine("Egy tipped sem maradt hátra, \n Száműzlek a játékomból!");
                    valasztas = 0;
                }
            }

            break;

        case 0:
            break;
    }

} while (valasztas != 0);
