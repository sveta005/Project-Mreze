using System;
using System.Linq;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class KontrolorIgre
    {
        public int BrojIgraca { get; private set; }
        public List<Traka> Trake { get; private set; }
        public Spil Spil { get; private set; }
        public List<Protivnik> Protivnici { get; private set; }

        private readonly Random random = new Random();

        public KontrolorIgre(int brojIgraca)
        {
            BrojIgraca = brojIgraca;
            Trake = NapraviTrake(brojIgraca);
            Spil = new Spil(brojIgraca);
            Protivnici = NapraviProtivnike(brojIgraca);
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

        public void ZapocniIgru()
        {
            string[] pocetni = { "Goblin", "Ork" };
            if (BrojIgraca == 2)
            {
                pocetni = new[] { "Goblin", "Goblin", "Ork", "Trol" };
            }
            else if (BrojIgraca == 3)
            {
                pocetni = new[] { "Goblin", "Goblin", "Goblin", "Ork", "Ork", "Trol" };
            }

            List<Traka> slobodneTrake = new List<Traka>(Trake);
            foreach (string vrsta in pocetni)
            {
                Protivnik protivnik = Protivnici.First(p => p.Ime.StartsWith(vrsta + "#"));
                Protivnici.Remove(protivnik);

                Traka traka = slobodneTrake[random.Next(slobodneTrake.Count)];
                slobodneTrake.Remove(traka);
                traka.StrelacZona.Add(protivnik);
            }
        }

        private static List<Protivnik> NapraviProtivnike(int brojIgraca)
        {
            List<Protivnik> lista = new List<Protivnik>();
            Dodaj(lista, "Goblin", 1, Broj(12, brojIgraca));
            Dodaj(lista, "Ork", 2, Broj(11, brojIgraca));
            Dodaj(lista, "Trol", 3, Broj(8, brojIgraca));
            Dodaj(lista, "Veliki kamen", 0, Broj(4, brojIgraca));
            Dodaj(lista, "Prelaze u sledeću traku", 0, 1);
            Dodaj(lista, "Prelaze u prethodnu traku", 0, 1);
            Dodaj(lista, "Postavi još tri protivnika", 0, 1);
            Dodaj(lista, "Plavi se pomeraju napred", 0, Broj(2, brojIgraca));
            if (brojIgraca >= 2)
            {
                Dodaj(lista, "Zeleni se pomeraju napred", 0, Broj(2, brojIgraca));
            }
            if (brojIgraca >= 3)
            {
                Dodaj(lista, "Crveni se pomeraju napred", 0, Broj(2, brojIgraca));
            }
            return lista;
        }

        private static int Broj(int ukupno, int brojIgraca)
        {
            if (brojIgraca == 3)
            {
                return ukupno;
            }
            if (brojIgraca == 2)
            {
                return Math.Max(1, ukupno / 2);
            }
            if (ukupno <= 4)
            {
                return 1;
            }
            return ukupno / 3;
        }

        private static void Dodaj(List<Protivnik> lista, string ime, int zivotniPoeni, int broj)
        {
            for (int i = 1; i <= broj; i++)
            {
                lista.Add(new Protivnik(ime + "#" + i, zivotniPoeni));
            }
        }
    }
}