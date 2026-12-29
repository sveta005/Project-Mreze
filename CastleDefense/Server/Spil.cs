using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class Spil
    {
        private readonly List<Karta> karte = new List<Karta>();
        private readonly Random random = new Random();

        public Spil(int brojIgraca)
        {
            DodajBoju("plava");
            if (brojIgraca >= 2)
            {
                DodajBoju("zelena");
            }
            if (brojIgraca >= 3)
            {
                DodajBoju("crvena");
            }

            Dodaj("Strelac (ljubičasta)", "udara jednog protivnika u strelac zoni", 1);
            Dodaj("Vitez (ljubičasta)", "udara jednog protivnika u vitez zoni", 1);
            Dodaj("Mačevalac (ljubičasta)", "udara jednog protivnika u mačevalac zoni", 1);
            Dodaj("Varvarin (ljubičasta)", "eliminiše jednog protivnika u bilo kojoj zoni", 1);
            Dodaj("Vraćanje nazad! (ljubičasta)", "vraća jednog protivnika nazad u šumu", 1);

            int brojCiglaMalter = 4;
            if (brojIgraca == 1)
            {
                brojCiglaMalter = 2;
            }
            else if (brojIgraca == 2)
            {
                brojCiglaMalter = 3;
            }
            Dodaj("Cigla (ljubičasta)", "igra se zajedno sa malterom - povećava broj zidina zamka", brojCiglaMalter);
            Dodaj("Malter (ljubičasta)", "igra se zajedno sa ciglom - povećava broj zidina zamka", brojCiglaMalter);
        }

        public int BrojKarata
        {
            get { return karte.Count; }
        }

        public List<Karta> Izvuci(int broj)
        {
            List<Karta> izvucene = new List<Karta>();
            for (int i = 0; i < broj && karte.Count > 0; i++)
            {
                int indeks = random.Next(karte.Count);
                izvucene.Add(karte[indeks]);
                karte.RemoveAt(indeks);
            }
            return izvucene;
        }

        private void DodajBoju(string boja)
        {
            Dodaj("Strelac (" + boja + ")", "udara jednog protivnika u strelac zoni", 3);
            Dodaj("Vitez (" + boja + ")", "udara jednog protivnika u vitez zoni", 3);
            Dodaj("Mačevalac (" + boja + ")", "udara jednog protivnika u mačevalac zoni", 3);
            Dodaj("Heroj (" + boja + ")", "udara jednog protivnika u bilo kojoj zoni", 1);
        }

        private void Dodaj(string naziv, string efekat, int broj)
        {
            for (int i = 0; i < broj; i++)
            {
                karte.Add(new Karta(naziv, efekat));
            }
        }
    }
}