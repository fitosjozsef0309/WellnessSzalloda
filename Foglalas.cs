using System;
using System.Collections.Generic;
using System.Text;

namespace WellnessSzalloda
{
    internal class Foglalas
    {
        public string VendegNev { get; set; }

        public string SzobaTipus { get; set;}

        public int EjszakakSzama { get; set; }

        public int VendegekSzama { get; set; }

        public bool WellnessCsomag { get; set; }


        public Foglalas(string sor)
        {
            string[] sorok = sor.Split(";");
            VendegNev = sorok[0];

            SzobaTipus = sorok[1];

            EjszakakSzama =int.Parse(sorok[2]);

            VendegekSzama = int.Parse(sorok[3]);

            WellnessCsomag = bool.Parse(sorok[3]);

        }

        int vissza = 0;
        string well = "";
        public int FizetendoOsszeg()
        {
            if(WellnessCsomag == true)
            {
                return well = "Wellnessel";
                return vissza += 4500;
            }
            if (WellnessCsomag == false)
            {
                return well= "Wellness nélkül";
            }
            if (SzobaTipus == "STANDARD")
            {
                return vissza += 22000;
            }
            if (SzobaTipus == "LAKOSZTALY")
            {
                return vissza += 38000;
            }
            if (EjszakakSzama > 4)
            {
                return vissza+=(vissza/100)*10;
            }

        }
        public override string ToString()
        {
            return$"{VendegNev} ({SzobaTipus}): {EjszakakSzama} éjszaka,  {VendegekSzama} [{well}] - Fizetendő: {FizetendoOsszeg} Ft";
        }

    }
};