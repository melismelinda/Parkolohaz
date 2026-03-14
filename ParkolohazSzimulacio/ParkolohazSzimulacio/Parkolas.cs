using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkolohazSzimulacio
{
    internal class Parkolas
    {
        static int szamlalo = 0;
        int sorszam;
        string rendszam;
        public string Rendszam
        {
            get
            {
                return rendszam;
            }
        }
        DateTime kezdete;
        public DateTime Kezdete
        {
            get
            {
                return kezdete;
            }
        }
        DateTime vege;
        public DateTime Vege
        {
            get
            {
                return vege;
            }
            set
            {
                if (value>kezdete)
                vege= value;

            }
        }

        public Parkolas(string rendszam, DateTime kezdete) 
        {
            this.sorszam = ++szamlalo;
            this.rendszam = rendszam;
            this.kezdete = kezdete;
        }
    }
}
