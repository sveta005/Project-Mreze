using System.Collections.Generic;

namespace Zajednicko
{
    public class Traka
    {
        public int Broj { get; set; }
        public BojaTrake Boja { get; set; }
        public List<Protivnik> Suma { get; set; }
        public List<Protivnik> StrelacZona { get; set; }
        public List<Protivnik> VitezZona { get; set; }
        public List<Protivnik> MacevalacZona { get; set; }
        public int BrojZidina { get; set; }

        public Traka(int broj, BojaTrake boja)
        {
            Broj = broj;
            Boja = boja;
            Suma = new List<Protivnik>();
            StrelacZona = new List<Protivnik>();
            VitezZona = new List<Protivnik>();
            MacevalacZona = new List<Protivnik>();
            BrojZidina = 2;
        }
    }
}