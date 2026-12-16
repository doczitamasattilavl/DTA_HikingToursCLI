using System;
using System.Globalization;

namespace HikingToursCLI
{
    internal class Tour
    {
        public string Nev { get; set; }
        public string Hegyseg { get; set; }
        public DateOnly Datum { get; set; }
        public double TavKm { get; set; }
        public int SzintM { get; set; }
        public int Letszam { get; set; }
        public string Vezeto { get; set; }

        public Tour(string sor)
        {
            string[] adatok = sor.Split(',');
            Nev = adatok[0];
            Hegyseg = adatok[1];
            Datum = DateOnly.Parse(adatok[2]);
            TavKm = Convert.ToDouble(adatok[3], CultureInfo.InvariantCulture); 
            SzintM = Convert.ToInt32(adatok[4]);
            Letszam = Convert.ToInt32(adatok[5]);
            Vezeto = adatok[6];
        }

        public override string ToString()
        {
            return $"{Nev} ({Hegyseg}), {Datum:yyyy.MM.dd.}, {TavKm:F1} km, {SzintM} m szint, {Letszam} fő, túravezető: {Vezeto}";
        }
    }
}
