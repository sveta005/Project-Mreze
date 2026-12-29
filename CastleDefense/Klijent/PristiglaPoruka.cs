using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klijent
{

    public class PristiglaPoruka
    {
        public bool Stigla { get; private set; }
        public string Tekst { get; private set; }

        public PristiglaPoruka(bool stigla, string tekst)
        {
            Stigla = stigla;
            Tekst = tekst;
        }


        public static PristiglaPoruka Nista()
        {
         
            return new PristiglaPoruka(false, "");
        }
    }


}