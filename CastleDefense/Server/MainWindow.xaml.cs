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
using System.Net;
using System.Net.Sockets;
using System.Windows.Threading;
using Zajednicko;

namespace Server
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly MrezaServera mreza = new MrezaServera();
        private readonly DispatcherTimer tajmer = new DispatcherTimer();
        private KontrolorIgre igra = new KontrolorIgre(1);
        private int brojIgraca;
        private bool kartePodijeljene;
        public MainWindow()
        {
            InitializeComponent();
            tajmer.Interval = TimeSpan.FromMilliseconds(100);
            tajmer.Tick += Tajmer_Tick;
        }
        private void BtnPokreni_Click(object sender, RoutedEventArgs e)
        {
            IPAddress ip;
            if (!IPAddress.TryParse(TxtIpServera.Text, out ip))
            {
                TxtStatus.Text = "Neispravna IP adresa";
                return;
            }
            brojIgraca = CmbBrojIgraca.SelectedIndex + 1;
            mreza.Pokreni(brojIgraca, TxtIpServera.Text);
            BtnPokreni.IsEnabled = false;
            CmbBrojIgraca.IsEnabled = false;
            TxtStatus.Text = "Čekam prijave: 0/" + brojIgraca;
            Log("Server pokrenut. UDP port " + MrezaServera.UdpPort + ", TCP port " + MrezaServera.TcpPort);
            tajmer.Start();
        }

        private void Tajmer_Tick(object sender, EventArgs e)
        {
            if (mreza.ObradiPrijavu())
            {
                TxtStatus.Text = "Čekam prijave: " + mreza.BrojPrijavljenih + "/" + brojIgraca;
                Log("Prijavio se igrač " + mreza.BrojPrijavljenih);
                if (mreza.SviPrijavljeni)
                {
                    igra = new KontrolorIgre(brojIgraca);
                    PrikaziTrake();
                    Log("Svi igrači prijavljeni, poslata TCP adresa i kreirane trake");
                }
            }

            if (mreza.PrihvatiIgraca())
            {
                Log("TCP konekcija: igrač " + mreza.Igraci.Count);
            }

            if (!kartePodijeljene && mreza.Igraci.Count == brojIgraca)
            {
                PodijeliKarte();
            }
        }

        private void PodijeliKarte()
        {
            foreach (Socket igrac in mreza.Igraci)
            {
                List<Karta> karte = igra.Spil.Izvuci(5);
                mreza.Posalji(igrac, "KARTE|" + string.Join(";", karte.Select(k => k.UPoruku())));
            }
            igra.ZapocniIgru();
            PrikaziTrake();
            Log("Početni protivnici postavljeni u Strelac zonu. U listi protivnika ostalo " + igra.Protivnici.Count);
            kartePodijeljene = true;
            TxtStatus.Text = "Igra počela";
            Log("Svakom igraču poslato po 5 karata. U špilu je ostalo " + igra.Spil.BrojKarata);
        }

        private void PrikaziTrake()
        {
            GridTrake.ItemsSource = igra.Trake.Select(t => new TrakaPrikaz(t)).ToList();
        }

        private void Log(string poruka)
        {
            LstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + poruka);
            LstLog.ScrollIntoView(LstLog.Items[LstLog.Items.Count - 1]);
        }
    }
}
