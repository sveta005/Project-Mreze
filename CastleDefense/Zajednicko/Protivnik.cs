using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajednicko
{
    public class Protivnik
    {
        public string Ime { get; set; }
        public int ZivotniPoeni { get; set; }

        public Protivnik(string ime, int zivotniPoeni)
        {
            Ime = ime;
            ZivotniPoeni = zivotniPoeni;
        }

        public override string ToString()
        {
            return Ime + " (" + ZivotniPoeni + ")";
        }
    }
}
