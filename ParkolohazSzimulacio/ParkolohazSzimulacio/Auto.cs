using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkolohazSzimulacio
{
    internal class Auto
    {
        string rendszam;
        public string Rendszam
        {
            get
            { return rendszam; }
        }
        int osszeg;
        public Auto(string rendszam, int osszeg=0) 
        { 
            this.rendszam=rendszam;
            this.osszeg=osszeg;
        }
    }
}
