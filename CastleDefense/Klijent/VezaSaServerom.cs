using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Klijent
{
    public class VezaSaServerom
    {

        private const int UdpPortServera = 50000;

        private readonly Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        private readonly Socket tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        private readonly byte[] bafer = new byte[4096];

        public bool Povezan { get; private set; }

        public bool PosaljiPrijavu(string ipServera)
        {
            IPAddress ip;
            if (!IPAddress.TryParse(ipServera, out ip))
            {
                return false;
            }
            EndPoint server = new IPEndPoint(ip, UdpPortServera);
            udp.SendTo(Encoding.UTF8.GetBytes("PRIJAVA"), server);
            return true;
        }


        public bool ObradiOdgovorNaPrijavu()
        {
            if (udp.Available == 0)
            {
                return false;
            }
            EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
            int primljeno = udp.ReceiveFrom(bafer, ref posiljalac);
            string[] delovi = Encoding.UTF8.GetString(bafer, 0, primljeno).Split('|');

            IPAddress ip;
            int port;
            if (delovi.Length != 3 || delovi[0] != "TCP"
                || !IPAddress.TryParse(delovi[1], out ip)
                || !int.TryParse(delovi[2], out port))
            {
                return false;
            }
            tcp.Connect(new IPEndPoint(ip, port));
            Povezan = true;
            return true;

        }

        public List<Karta> PrimiKarte()
        {
            List<Karta> karte = new List<Karta>();
            if (!Povezan || tcp.Available == 0)
            {
                return karte;
            }
            int primljeno = tcp.Receive(bafer);
            string poruka = Encoding.UTF8.GetString(bafer, 0, primljeno);
            if (!poruka.StartsWith("KARTE|"))
            {
                return karte;
            }
            foreach (string deo in poruka.Substring("KARTE|".Length).Split(';'))
            {
                karte.Add(Karta.IzPoruke(deo));
            }

            return karte;
        }

        public void Posalji(string poruka)
        {
            tcp.Send(Encoding.UTF8.GetBytes(poruka));
        }

        public IPAddress MojaIpAdresa()
        {
            return ((IPEndPoint)tcp.LocalEndPoint).Address;
        }
    }

}

