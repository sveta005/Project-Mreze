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
                }
                return;
            }

            List<Karta> karte = veza.PrimiKarte();

            if (karte.Count == 0)
            {
                return;
            }

            LstKarte.Items.Clear();

            foreach (Karta karta in karte)
            {
                LstKarte.Items.Add(karta);
            }

            TxtStatus.Text = "Karte primljene";
        }
    }

}
