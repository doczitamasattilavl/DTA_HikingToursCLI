using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HikingToursCLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Tour> turak = new List<Tour>();
            foreach (string sor in File.ReadAllLines(@"tours.csv", Encoding.UTF8)[1..])
                turak.Add(new Tour(sor));

            Console.WriteLine($"1. feladat: Túrák száma: {turak.Count} db");

            int osszesResztvevo = 0;
            for (int i = 0; i < turak.Count; i++)
            {
                osszesResztvevo += turak[i].Letszam;
            }
            Console.WriteLine($"2. feladat: Összes résztvevő: {osszesResztvevo} fő");

            int maxIndex = 0;
            for (int i = 1; i < turak.Count; i++)
            {
                if (turak[i].TavKm > turak[maxIndex].TavKm)
                {
                    maxIndex = i;
                }
            }
            Console.WriteLine($"3. feladat: A leghosszabb túra:\n\t{turak[maxIndex]}");

            double tavOsszeg = 0;
            for (int i = 0; i < turak.Count; i++)
            {
                tavOsszeg += turak[i].TavKm;
            }
            double atlag = tavOsszeg / turak.Count;
            Console.WriteLine($"4. feladat: Az átlagos táv: {atlag:F2} km");

            bool volt = false;
            int j = 0;
            while (j < turak.Count && !volt)
            {
                if (turak[j].Letszam > 30)
                {
                    volt = true;
                }
                j++;
            }
            if (volt)
            {
                Console.WriteLine("5. feladat: Volt olyan túra, amelyen 30 főnél többen vettek részt.");
            }
            else
            {
                Console.WriteLine("5. feladat: Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
            }

            List<Tour> rovidek = new List<Tour>();
            for (int i = 0; i < turak.Count; i++)
            {
                if (turak[i].TavKm <= 10.0)
                {
                    rovidek.Add(turak[i]);
                }
            }
            for (int i = 0; i < rovidek.Count - 1; i++)
            {
                for (int k = 0; k < rovidek.Count - i - 1; k++)
                {
                    if (rovidek[k].TavKm > rovidek[k + 1].TavKm)
                    {
                        Tour seged = rovidek[k];
                        rovidek[k] = rovidek[k + 1];
                        rovidek[k + 1] = seged;
                    }
                }
            }
            Console.WriteLine("6. feladat: A legfeljebb 10 km-es túrák:");
            for (int i = 0; i < rovidek.Count; i++)
            {
                Console.WriteLine($"\t{rovidek[i].Nev}: {rovidek[i].TavKm:F1} km");
            }

            string[] hegysegNevek = { "Börzsöny", "Cserhát", "Mátra", "Bükk", "Pilis" };
            int[] turaDarabok = new int[5];
            for (int i = 0; i < turak.Count; i++)
            {
                for (int h = 0; h < hegysegNevek.Length; h++)
                {
                    if (turak[i].Hegyseg == hegysegNevek[h])
                    {
                        turaDarabok[h]++;
                    }
                }
            }
            for (int i = 0; i < hegysegNevek.Length - 1; i++)
            {
                for (int k = 0; k < hegysegNevek.Length - i - 1; k++)
                {
                    if (turaDarabok[k] < turaDarabok[k + 1] || (turaDarabok[k] == turaDarabok[k + 1] && string.Compare(hegysegNevek[k], hegysegNevek[k + 1]) > 0))
                    {
                        int segedDb = turaDarabok[k];
                        turaDarabok[k] = turaDarabok[k + 1];
                        turaDarabok[k + 1] = segedDb;

                        string segedNev = hegysegNevek[k];
                        hegysegNevek[k] = hegysegNevek[k + 1];
                        hegysegNevek[k + 1] = segedNev;
                    }
                }

            }
        }
    }
}