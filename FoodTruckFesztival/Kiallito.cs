using System;
using System.Collections.Generic;
using System.Text;

namespace FoodTruckFesztival
{
    public class Kiallito
    {
        public string FurgonNev { get; set; }
        public string Kategoria { get; set; }
        public int FoglaltNapok { get; set; }
        public int AlapTeruletNm { get; set; }
        public bool Aramigeny { get; set; }

        public Kiallito(string sor)
        {
            var adatok = sor.Split(';');
            FurgonNev = adatok[0];
            Kategoria = adatok[1];
            FoglaltNapok = int.Parse(adatok[2]);
            AlapTeruletNm = int.Parse(adatok[3]);
            Aramigeny = bool.Parse(adatok[4]);
        }
        public int FizetendoOsszeg()
        {
            double alap = 1500 * AlapTeruletNm*FoglaltNapok;
            if (Aramigeny) { alap += 6000 * FoglaltNapok; }
            if (FoglaltNapok >= 4) { alap=alap*0.9; }
            return (int)alap;

        }
        public override string ToString()
        {
            return $"{FurgonNev} ({Kategoria}): {FoglaltNapok} nap, {AlapTeruletNm} nm [{((Aramigeny) ? "Árammal" : "Áram nélkül")}] - Fizetendő: {FizetendoOsszeg} Ft";
        }

    }
}
