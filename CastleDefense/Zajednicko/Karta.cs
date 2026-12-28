using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajednicko
{
    public class Karta
    {
        public string Naziv { get; set; }
        public string Efekat { get; set; }

        public Karta(string naziv, string efekat)
        {
            Naziv = naziv;
            Efekat = efekat;
        }

        public string UPoruku()
        {
            return Naziv + "#" + Efekat;
        }

        public override string ToString()
        {
            return Naziv;
        }
    }
}
