using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class TrakaPrikaz
    {
        public string Traka { get; private set; }
        public string Suma { get; private set; }
        public string Strelac { get; private set; }
        public string Vitez { get; private set; }
        public string Macevalac { get; private set; }
        public int Zidine { get; private set; }

        public TrakaPrikaz(Traka traka)
        {
            Traka = traka.Broj + " " + traka.Boja;
            Suma = Opisi(traka.Suma);
            Strelac = Opisi(traka.StrelacZona);
            Vitez = Opisi(traka.VitezZona);
            Macevalac = Opisi(traka.MacevalacZona);
            Zidine = traka.BrojZidina;
        }

        private static string Opisi(List<Protivnik> protivnici)
        {
            return string.Join(", ", protivnici);
        }
    }
}