using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<byte> csapadekok = new List<byte>();
            //Random random = new Random();

            //int napSzam = 0;
            //while (napSzam != 365)
            //{
            //    if (170 > napSzam && napSzam < 235)
            //    {
            //        int valoszinuseg = random.Next(0, 8);
            //        if (valoszinuseg == 1)
            //        {
            //            int csapadek = random.Next(1, 31);
            //            csapadekok.Add(Convert.ToByte(csapadek));
            //        }
            //        else { csapadekok.Add(0); }
            //    }
            //    else
            //    {
            //        int valoszinuseg = random.Next(0, 18);
            //        if (valoszinuseg == 1)
            //        {
            //            int csapadek = random.Next(1, 19);
            //            csapadekok.Add(Convert.ToByte(csapadek));
            //        }
            //        else { csapadekok.Add(0); }
            //    }
            //    napSzam++;

            //}
            //Console.WriteLine(csapadekok.Count);

            //Random rnd = new Random();

            //File.WriteAllLines("C:\\adatok\\csapadek.txt", csapadekok.Select(szam => szam + ""));


            csapadekok = File.ReadAllLines("C:\\masikcsap\\csapadek.txt").Select(sor => Convert.ToByte(sor)).ToList();
            //Console.WriteLine(csapadekok.Count);
            //int napSzamolo10 = 0;
            //for (int i = 0; i < csapadekok.Count; i++) {
            //    if (csapadekok[i] > 10) {
            //        napSzamolo10++;
            //    }
            //}

            //Console.WriteLine($"Ennyi nap volt amikor 10mm feletti csapadék esett egy évben: {napSzamolo10}");
            //int szamlalo = 0;
            //int szamokosszeg = 0;
            //for (int a = 0; a <csapadekok.Count; a++) {
            //    if (a > 0 && a < 170)
            //    {
            //        szamlalo++;
            //        szamokosszeg += csapadekok[a];
            //    }
            //    else if (a > 235 && a < csapadekok.Count) {
            //        szamlalo++;
            //        szamokosszeg += csapadekok[a];
            //    }
            //}
            //Console.WriteLine($"Átlag: {szamokosszeg/szamlalo}");

            //bool volt = false;
            //foreach (byte szam in csapadekok) {
            //    for (int i = 0; i < csapadekok.Count; i++) {
            //        if (szam + csapadekok[i] > 35)
            //        {
            //            volt=true;
            //            break;
            //        }
            //    }
            //}
            //if (volt == true)
            //{
            //    Console.WriteLine("Volt");
            //}
            //else {
            //    Console.WriteLine("Nem volt");
            //}



            //2.
            csapadekok = File.ReadAllLines("C:\\crazy\\csapadek.txt").Select(sor => Convert.ToByte(sor)).ToList();
            int szam= csapadekok.Count;
            if (szam == 365)
            {
                Console.WriteLine("Jó a nagyság");
            }
            else {
                Console.WriteLine("Nem jo a nagyság");
            
                }

            for (int i = 0; i < csapadekok.Count; i++) {
                if (i > 170 && i < 235) {
                    if (csapadekok[i] > 19) {
                        Console.WriteLine("Túl sok eső a szárazban");
                    }
                    
                }
            
            }
            for (int i = 0; i < csapadekok.Count; i++)
            {
                if (i < 170 && i > 235)
                {
                    if (csapadekok[i] > 30)
                    {
                        Console.WriteLine("Túl sok eső a csapadekosban");
                    }

                }
            }


            //peti
            for (int j = 0; j < csapadekok.Count; j++)
            {
                if (csapadekok[j] == 0)
                {
                    szamlalo++;
                    if (szamlalo > leghosszabb)
                    {
                        leghosszabb = szamlalo;
                    }
                }
                else
                {
                    szamlalo = 0;
                }
            }
            Console.WriteLine(leghosszabb + " hosszú volt a legszárazabb időszak");

            int osszeg = 0;

            for (int b = 0; b < csapadekok.Count; b++)
            {
                osszeg += csapadekok[b];

                if ((b + 1) % 30 == 0) // minden 30. elem után
                {
                    Console.WriteLine(osszeg + " mm csapadék esett");
                    osszeg = 0;
                }
            }
    }
}