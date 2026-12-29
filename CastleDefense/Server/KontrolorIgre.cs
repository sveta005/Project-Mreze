using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class KontrolorIgre
    {
        public int BrojIgraca { get; private set; }
        public List<Traka> Trake { get; private set; }
        public Spil Spil { get; private set; }

        public KontrolorIgre(int brojIgraca)
        {
            BrojIgraca = brojIgraca;
            Trake = NapraviTrake(brojIgraca);
            Spil = new Spil(brojIgraca);
        }

        private static List<Traka> NapraviTrake(int brojIgraca)
        {
            BojaTrake[] boje = { BojaTrake.Plava, BojaTrake.Zelena, BojaTrake.Crvena };
            List<Traka> trake = new List<Traka>();
            for (int i = 0; i < brojIgraca * 2; i++)
            {
                trake.Add(new Traka(i + 1, boje[i / 2]));
            }
            return trake;
        }
    }
}