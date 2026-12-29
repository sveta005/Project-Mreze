using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class MrezaServera
    {
        public const int UdpPort = 50000;
        public const int TcpPort = 50001;

        private readonly Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        private readonly Socket tcpOsluskivac = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        private readonly List<EndPoint> prijavljeni = new List<EndPoint>();
        private readonly List<Socket> igraci = new List<Socket>();
        private readonly byte[] bafer = new byte[4096];
        private int brojIgraca;
        private string ipServera = "127.0.0.1";

        public int BrojPrijavljenih
        {
            get { return prijavljeni.Count; }
        }

        public bool SviPrijavljeni
        {
            get { return prijavljeni.Count == brojIgraca; }
        }

        public List<Socket> Igraci
        {
            get { return igraci; }
        }

        public void Pokreni(int brojIgraca, string ipServera)
        {
            this.brojIgraca = brojIgraca;
            this.ipServera = ipServera;
            udp.Bind(new IPEndPoint(IPAddress.Any, UdpPort));
            tcpOsluskivac.Bind(new IPEndPoint(IPAddress.Any, TcpPort));
            tcpOsluskivac.Listen(brojIgraca);
        }

        public bool ObradiPrijavu()
        {
            if (udp.Available == 0)
            {
                return false;
            }
            EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
            int primljeno = udp.ReceiveFrom(bafer, ref posiljalac);
            string poruka = Encoding.UTF8.GetString(bafer, 0, primljeno);
            if (poruka != "PRIJAVA" || SviPrijavljeni || prijavljeni.Contains(posiljalac))
            {
                return false;
            }
            prijavljeni.Add(posiljalac);
            if (SviPrijavljeni)
            {
                byte[] odgovor = Encoding.UTF8.GetBytes("TCP|" + ipServera + "|" + TcpPort);
                foreach (EndPoint igrac in prijavljeni)
                {
                    udp.SendTo(odgovor, igrac);
                }
            }
            return true;
        }

        public bool PrihvatiIgraca()
        {
            if (igraci.Count >= brojIgraca || !tcpOsluskivac.Poll(0, SelectMode.SelectRead))
            {
                return false;
            }
            igraci.Add(tcpOsluskivac.Accept());
            return true;
        }

        public void Posalji(Socket igrac, string poruka)
        {
            igrac.Send(Encoding.UTF8.GetBytes(poruka));
        }
    }
}