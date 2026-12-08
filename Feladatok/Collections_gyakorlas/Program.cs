using System;

namespace Collections_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>() { alma, korte, narancs, banan, szilva};

            #region Elso feladat - legnagyobb/legkisebb
            /*
                Írd ki minden gyümölcs nevét a gyumolcsok listából
                Keresd meg a legnehezebb gyümölcsöt és írd ki a nevét és súlyát
             */
            Console.WriteLine("\nElső feladat");

            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev);
            }

            Gyumolcs legnehezebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly > legnehezebbGyumolcs.Suly)
                {
                    legnehezebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legnehezebb gyümölcs: {legnehezebbGyumolcs.Nev}, {legnehezebbGyumolcs.Suly}");



            /*
                Írd ki minden gyümölcs súlyát a gyumolcsok listából
                Keresd meg a legkonnyebb gyumolcsot és írd ki a nevét és súlyát
             */
            double suly = gyumolcsok[1].Suly;
            double sulymegegy = 0;
            string neve= "";
            for (int i = 0; i < gyumolcsok.Count; i++)
            {
                
                Console.WriteLine(gyumolcsok[i].Suly);
                if (suly >= gyumolcsok[i].Suly ) { sulymegegy = gyumolcsok[i].Suly;  }
                suly = gyumolcsok[i].Suly;
                neve = gyumolcsok[i].Nev;
            }
            Console.WriteLine($" × A legkisseb sulyu gyuolcs a: {neve} ");


            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából 
                Keresd meg a legolcsóbb gyumolcsot és írd ki a nevét és az árát
             */
            double ar= gyumolcsok[1].Ar;
            double armegegy = 0;
            for (int i = 0; i < gyumolcsok.Count; i++)
            {

                Console.WriteLine($" × {gyumolcsok[i].Nev}-nek az ára: {gyumolcsok[i].Ar}");
                if (ar <= gyumolcsok[i].Ar) { armegegy = gyumolcsok[i].Ar;  }
                ar = gyumolcsok[i].Ar;
                neve = gyumolcsok[i].Nev;
            }
            Console.WriteLine($" × A legolcsobb gyumolcs a {neve} és {ar}-ba kerül.");

            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából
                Keresd meg a legdrágább gyumolcsot és írd ki a nevét és az árát
                Ha több gyümölcs is van, ami legdrágább, akkor írd ki mindegyik nevét + árát
             */

            /*
                Írd ki minden gyümölcs nevét és súlyát a gyumolcsok listából
                Keresd meg a KÉT legkönyebb gyümölcsöt és írd ki a nveüket és súlyukat
             */


            #endregion

            #region Masodik feladat - átlag számítás

            /*
             * Írd ki a gyümölcsök átlag súlyát
             */

            int gyumolcsokSzama = gyumolcsok.Count;
            double osszSuly = 0;
            foreach (Gyumolcs gy in gyumolcsok) 
            {
                osszSuly += gy.Suly;
            }
            double atlagSuly = osszSuly / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag sulya: {atlagSuly}");
            Console.WriteLine($"A gyumolcsok átlag sulya: {Math.Round(atlagSuly, 2)}");


            /*
             * Írd ki a gyümölcsök átlag árát
             */

            
            double osszAr = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszAr += gy.Ar;
            }
            double atlagAr = osszAr / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag ára: {atlagAr}");
            Console.WriteLine($"A gyumolcsok átlag ára: {Math.Round(atlagAr, 2)}");


            /*
             * Írd ki a piros gyümölcsök átlag árát
             */

            osszAr = 0;
            
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Szin == "piros")
                    osszAr += gy.Ar;
            }
            atlagAr = osszAr / gyumolcsokSzama;
            Console.WriteLine($"A piros gyumolcsok átlag ára: {atlagAr}");
            Console.WriteLine($"A piros gyumolcsok átlag ára: {Math.Round(atlagAr, 2)}");



            /*
             * Írd ki azon gyümölcsök átlag súlyát, amik 1.0 súly alatt vannak
             */

            
            osszSuly = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly > 1.0)
                {
                    osszSuly += gy.Suly;
                }
            }
            atlagSuly = osszSuly / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag sulya: {atlagSuly}");
            Console.WriteLine($"A gyumolcsok átlag sulya: {Math.Round(atlagSuly, 2)}");

            #endregion

            #region Harmadik feladat - beépített metódusok

            /*
             * Hozz létre egy új gyümölcsöt
             * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
             * Helyezd be a listában az utolsó előtti helyre
             * Írd ki, mi van a 4-es indexű helyen a listában
             */

            Gyumolcs dinnye = new Gyumolcs("dinnye", 1.0, "zöld", 1000);
            

            gyumolcsok.Insert(gyumolcsok.Count-2, dinnye);
            Console.WriteLine($"A 4-es indexen van a: {gyumolcsok[4].Nev}");
            /*
              * Hozz létre egy új gyümölcsöt
              * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
              * Helyezd be a listában az utolsó helyre
              * Írd ki, mi van a 0 indexű helyen a listában
              * */
            Gyumolcs marakuja = new Gyumolcs("marakuja", 1.0, "sárga", 500);
            bool vanbenne = gyumolcsok.Contains( marakuja );
            gyumolcsok.Insert(gyumolcsok.Count - 1, marakuja);
            
            Console.WriteLine($"A 4-es indexen van a: {gyumolcsok[0].Nev}");
            /* 

            * Helyezd be az utolsó helyre a banánt (hogy 2 banán legyena listában)
            * Írd ki, hogy mi a banán indexe
            */

            gyumolcsok.Insert(gyumolcsok.Count - 1, banan);

            gyumolcsok.IndexOf( banan );
            //IndexOf


            /* 
            * Írd ki a listában lévő gyümölcsök nevét
            * Töröld ki a banánt a listából
            * Írd ki a listában lévő gyümölcsök nevét
            */
            //Remove
            Console.WriteLine("A Gyumolcsok a banan kitorlese elott:");
            for (int i = 0; i < gyumolcsok.Count; i++)
            {
                Console.WriteLine($"{gyumolcsok[i].Nev}");
            }           
            gyumolcsok.Remove( banan );

            Console.WriteLine( "A gyumolcsok a banan torlese utan:" );
            for (int i = 0; i < gyumolcsok.Count; i++)
            {
                Console.WriteLine(gyumolcsok[i].Nev);
            }
            
            /* 
            * Add hozzá a banánt a listához
            * Írd ki a listában lévő gyümölcsök nevét
            * Töröld ki az utolsó indexen lévő gyümölcsöt a listából
            * Írd ki a listában lévő gyümölcsök nevét
            */
            //RemoveAt
            gyumolcsok.Add( banan );

            Console.WriteLine("A gyumolcsok a banan ismet hozzaadasa utan:");
            for (int i = 0; i < gyumolcsok.Count; i++)
            {
                Console.WriteLine(gyumolcsok[i].Nev);
            }

            gyumolcsok.RemoveAt(gyumolcsok.Count-1);

            Console.WriteLine("A gyumolcsok az utolso indexen levo gyumolcs torlese utan:");
            for (int i = 0; i < gyumolcsok.Count; i++)
            {
                Console.WriteLine(gyumolcsok[i].Nev);
            }
            /*
            * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
            * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
            * Helyezd az új listát a régi végére
            * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
            * 
            * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be
            */
            Gyumolcs eper = new Gyumolcs("eper", 0.2,"piros",30);
            Gyumolcs áfonya = new Gyumolcs("áfonya",0.1,"kek",20);
            #endregion
            
            #region Negyedik feladat - dictionary kiírás

            Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
             */
            foreach (KeyValuePair<string, Gyumolcs> kpv in kedvencGyumolcs) {
                string nev = kpv.Key;
                Gyumolcs kedvencGYumolcs = kpv.Value;

                Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}");
            }

            Gyumolcs janosGyumolcse = kedvencGyumolcs["jános"];
            kedvencGyumolcs["jános"] = szilva;//megvaltoztatjuk janos kedvenc gyumlcset szilvara 
            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
             */
            foreach (KeyValuePair<string, Gyumolcs> kpv in kedvencGyumolcs)
            {
                string nev = kpv.Key;
                Gyumolcs kedvencGYumolcs = kpv.Value;

                if (kedvencGYumolcs.Suly > 0.5) 
                {
                    Console.WriteLine($"{nev} kedvenc gyumolcse a {kedvencGYumolcs.Nev} és a sulya: {kedvencGYumolcs.Suly}");
                }
                
            }
            Console.WriteLine($"Géza kedvenc gyumolcse a {kedvencGyumolcs["géza"].Nev} és a sulya: {kedvencGyumolcs["géza"].Suly}");
            //NEGYEDIK kiegészítés:


            /*

            * Írd ki azon emberek nevét , kedvenc gyümölcsének nevét, színét és árát

            * akik kedvenc gyümölcse 'piros' ÉS az ára 90 fölött van

            */
            foreach (KeyValuePair<string, Gyumolcs> kpv in kedvencGyumolcs)
            {
                string nev = kpv.Key;
                Gyumolcs kedvencGYumolcs = kpv.Value;
                if (kedvencGYumolcs.Ar > 90 && kedvencGYumolcs.Szin == "piros") 
                { 
                Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev} és az ára {kedvencGYumolcs.Ar} és a szine {kedvencGYumolcs.Szin}");
                }
            }

            /* !!!!! Az egészet egy for/foreach ciklussal oldd meg:

            * 

            * Azok az emberek, akiknek a kedvenc gyümölcse 'piros':

            *  - írd ki az ember nevét és a gyümölcs nevét és színét és súlyát

            * Azok az emberek, akinek a kedvenc gyümölcse 'zöld'

            *  - ha a gyümölcs súlya 0.5 alatt van: 

            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és súlyát

            *  - ha a gyümölcs súlya 0.5 felett van: 

            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és árát

            */
            foreach (KeyValuePair<string, Gyumolcs> kpv in kedvencGyumolcs)
            {
                string nev = kpv.Key;
                Gyumolcs kedvencGYumolcs = kpv.Value;
                if (kedvencGYumolcs.Ar > 90 && kedvencGYumolcs.Szin == "piros")
                {
                    Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev} és az ára {kedvencGYumolcs.Ar} és a szine {kedvencGYumolcs.Szin}");
                }
                if(kedvencGYumolcs.Szin == "zöld")
                {
                    if (kedvencGYumolcs.Suly > 0.5)
                    {
                        Console.WriteLine($"{nev} kedvenc gyumolcsene a {kedvencGYumolcs.Nev}, Szine {kedvencGYumolcs.Szin}, Ára {kedvencGYumolcs.Ar}");
                    }
                    else { Console.WriteLine($"{nev} kedvenc gyumolcsene a {kedvencGYumolcs.Nev}, Szine {kedvencGYumolcs.Szin}, Ára {kedvencGYumolcs.Ar}, suly {kedvencGYumolcs.Suly}"); }
                }
            }


            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
