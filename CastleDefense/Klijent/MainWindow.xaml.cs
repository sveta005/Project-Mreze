using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Zajednicko;

namespace Klijent
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly VezaSaServerom veza = new VezaSaServerom();
        private readonly DispatcherTimer tajmer = new DispatcherTimer();
        private readonly ZamjenaKarata zamjena = new ZamjenaKarata();
        private List<Karta> mojeKarte = new List<Karta>();
        private bool potezZavrsen;
        private bool izbacio;
        private bool zamjenaIskoristena;
        private bool cekamOdgovor;
        private Karta poslataKarta = new Karta("", "");
        private bool imaZahtjev;
        private PristiglaKarta zahtjev = PristiglaKarta.Nista();


        public MainWindow()
        {
            InitializeComponent();

            tajmer.Interval = TimeSpan.FromMilliseconds(100);
            tajmer.Tick += Tajmer_Tick;
        }

        private void BtnPrijava_Click(object sender, RoutedEventArgs e)
        {
            if (!veza.PosaljiPrijavu(TxtIpServera.Text))
            {
                TxtStatus.Text = "Neispravna IP adresa";
                return;
            }
            BtnPrijava.IsEnabled = false;
            TxtStatus.Text = "Čekam ostale igrače...";
            tajmer.Start();
        }

        private void Tajmer_Tick(object sender, EventArgs e)
        {
            if (!veza.Povezan)
            {
                if (veza.ObradiOdgovorNaPrijavu())
                {
                    TxtStatus.Text = "Povezan, čekam karte...";
                    TxtMojaAdresa.Text = "Moja UDP adresa za zamjenu: " + veza.MojaIpAdresa() + ":" + zamjena.Port;
                }
                return;
            }

            ObradiZamjenu();
            PristiglaPoruka poruka = veza.PrimiPoruku();
            if (poruka.Stigla)
            {
                ObradiPoruku(poruka.Tekst);
            }
        }



        private void ObradiPoruku(string poruka)
        {
            if (poruka.StartsWith("KARTE|"))
            {
                mojeKarte.AddRange(VezaSaServerom.ProcitajKarte(poruka));
                ZapocniPotez();
            }
            else if (poruka == "KRAJ_POTEZA")
            {
                int nedostaje = 5 - mojeKarte.Count;
                veza.Posalji("NEDOSTAJE|" + nedostaje);
                TxtStatus.Text = "Svi su odigrali, tražim " + nedostaje + " novih karata...";
            }
            else if (poruka.StartsWith("KRAJ|"))
            {
                ZavrsiIgru(poruka.Substring("KRAJ|".Length));
            }
        }

        private void ZapocniPotez()
        {
            potezZavrsen = false;
            izbacio = false;
            zamjenaIskoristena = false;
            PrikaziKarte();
            TxtStatus.Text = "Tvoj potez";
        }

        private void ZavrsiIgru(string rezultat)
        {
            tajmer.Stop();
            potezZavrsen = true;
            if (rezultat == "POBJEDA")
            {
                TxtStatus.Text = "POBJEDA! Svi protivnici su pobijeđeni.";
            }
            else
            {
                TxtStatus.Text = "PORAZ. Sve zidine su srušene.";
            }
            MessageBox.Show(TxtStatus.Text, "Kraj igre");
        }

        private void PrikaziKarte()
        {
            LstKarte.Items.Clear();
            foreach (Karta karta in mojeKarte)
            {
                LstKarte.Items.Add(karta);
            }
        }

        private bool MozeDaIgra()
        {
            if (potezZavrsen)
            {
                TxtStatus.Text = "Potez je završen, čekaj ostale igrače";
                return false;
            }
            if (cekamOdgovor)
            {
                TxtStatus.Text = "Čekaš odgovor na zamjenu";
                return false;
            }
            if (LstKarte.SelectedIndex < 0)
            {
                TxtStatus.Text = "Prvo izaberi kartu";
                return false;
            }
            return true;
        }

        private Karta IzabranaKarta()
        {
            return mojeKarte[LstKarte.SelectedIndex];
        }

        private void BtnIzbaci_Click(object sender, RoutedEventArgs e)
        {
            if (!MozeDaIgra())
            {
                return;
            }
            if (izbacio)
            {
                TxtStatus.Text = "Već si izbacio kartu u ovom potezu";
                return;
            }
            Karta karta = IzabranaKarta();
            veza.Posalji("IZBACUJEM|" + karta.Naziv);
            mojeKarte.Remove(karta);
            izbacio = true;
            PrikaziKarte();
            TxtStatus.Text = "Izbačena karta: " + karta.Naziv;
        }

        private void BtnZamijeni_Click(object sender, RoutedEventArgs e)
        {
            if (LstKarte.SelectedIndex < 0)
            {
                TxtStatus.Text = "Prvo izaberi kartu";
                return;
            }
            Karta moja = IzabranaKarta();

            if (imaZahtjev)
            {
                zamjena.Posalji(zahtjev.Posiljalac, moja);
                mojeKarte.Remove(moja);
                mojeKarte.Add(zahtjev.Karta);
                imaZahtjev = false;
                zamjenaIskoristena = true;
                PrikaziKarte();
                TxtStatus.Text = "Zamjena obavljena, dobio si: " + zahtjev.Karta.Naziv;
                return;
            }

            if (!MozeDaIgra())
            {
                return;
            }
            if (zamjenaIskoristena)
            {
                TxtStatus.Text = "Zamjena je već iskorištena u ovom potezu";
                return;
            }
            if (!zamjena.Posalji(TxtZamjenaAdresa.Text, moja))
            {
                TxtStatus.Text = "Neispravna adresa, upiši IP:port";
                return;
            }
            poslataKarta = moja;
            cekamOdgovor = true;
            TxtStatus.Text = "Ponuda poslata, čekam odgovor...";
        }

        private void ObradiZamjenu()
        {
            PristiglaKarta pristigla = zamjena.Primi();
            if (!pristigla.Stigla)
            {
                return;
            }
            if (cekamOdgovor)
            {
                mojeKarte.Remove(poslataKarta);
                mojeKarte.Add(pristigla.Karta);
                cekamOdgovor = false;
                zamjenaIskoristena = true;
                PrikaziKarte();
                TxtStatus.Text = "Zamjena obavljena, dobio si: " + pristigla.Karta.Naziv;
                return;
            }
            zahtjev = pristigla;
            imaZahtjev = true;
            TxtStatus.Text = "Igrač nudi kartu " + pristigla.Karta.Naziv + ". Izaberi svoju i klikni Zamijeni.";
        }

        private void BtnOdigraj_Click(object sender, RoutedEventArgs e)
        {
            if (!MozeDaIgra())
            {
                return;
            }
            int traka;
            if (!int.TryParse(TxtTraka.Text, out traka) || traka < 1)
            {
                TxtStatus.Text = "Upiši broj trake (od 1)";
                return;
            }
            Karta karta = IzabranaKarta();
            if (karta.Naziv.StartsWith("Cigla") || karta.Naziv.StartsWith("Malter"))
            {
                OdigrajCigluIMalter(traka);
                return;
            }
            int protivnik;
            if (!int.TryParse(TxtProtivnik.Text, out protivnik) || protivnik < 0)
            {
                TxtStatus.Text = "Upiši redni broj protivnika (od 0)";
                return;
            }
            veza.Posalji("IGRAM|" + karta.Naziv + "|" + traka + "|" + CmbZona.Text + "|" + protivnik);
            mojeKarte.Remove(karta);
            ZavrsiPotez("Odigrana karta: " + karta.Naziv);
        }

        private void OdigrajCigluIMalter(int traka)
        {
            if (!mojeKarte.Exists(k => k.Naziv.StartsWith("Cigla"))
                || !mojeKarte.Exists(k => k.Naziv.StartsWith("Malter")))
            {
                TxtStatus.Text = "Za ovo ti trebaju i Cigla i Malter";
                return;
            }
            veza.Posalji("IGRAM|Cigla+Malter|" + traka);
            mojeKarte.Remove(mojeKarte.First(k => k.Naziv.StartsWith("Cigla")));
            mojeKarte.Remove(mojeKarte.First(k => k.Naziv.StartsWith("Malter")));
            ZavrsiPotez("Odigrani Cigla i Malter na traci " + traka);
        }

        private void BtnPreskoci_Click(object sender, RoutedEventArgs e)
        {
            if (potezZavrsen)
            {
                TxtStatus.Text = "Potez je već završen";
                return;
            }
            veza.Posalji("PRESKACEM");
            ZavrsiPotez("Preskočio si potez");


        }

        private void ZavrsiPotez(string poruka)
        {
            potezZavrsen = true;
            PrikaziKarte();
            TxtStatus.Text = poruka + ", čekam ostale igrače...";
        }
    }

}
