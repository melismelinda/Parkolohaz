using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkolohazSzimulacio
{
    internal class Parkolasok
    {
        List<Parkolas> tabla=new List<Parkolas>();
        public void Beszuras(Parkolas parkolas)
        {
            DateTime ures = DateTime.Parse("0001-01-01 00:00:00");
            bool lezaras = (parkolas.Kezdete==ures);
            foreach(Parkolas parkolas1 in tabla)
            {
               if (parkolas.Rendszam==parkolas1.Rendszam && parkolas1.Vege==DateTime.Parse("0001-01-01 00:00:00"))
                {
                    parkolas1.Vege=DateTime.Now;
                    lezaras=true;
                    break;
                }
            }
            if (!lezaras) tabla.Add(parkolas);
        }
    }
}
