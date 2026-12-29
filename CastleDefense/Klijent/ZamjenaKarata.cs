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
    public class ZamjenaKarata
    {
        private readonly Socket udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        private readonly byte[] bafer = new byte[4096];

        public ZamjenaKarata()
        {
            udp.Bind(new IPEndPoint(IPAddress.Any, 0));
        }

        public int Port
        {
            get { return ((IPEndPoint)udp.LocalEndPoint).Port; }
        }

        public bool Posalji(string adresa, Karta karta)
        {
            string[] delovi = adresa.Split(':');
            IPAddress ip;
            int port;
            if (delovi.Length != 2
                || !IPAddress.TryParse(delovi[0], out ip)
                || !int.TryParse(delovi[1], out port)
                || port < IPEndPoint.MinPort || port > IPEndPoint.MaxPort)
            {
                return false;
            }
            Posalji(new IPEndPoint(ip, port), karta);
            return true;
        }

        public void Posalji(EndPoint cilj, Karta karta)
        {
            udp.SendTo(Encoding.UTF8.GetBytes("ZAMJENA|" + karta.UPoruku()), cilj);
        }

        public PristiglaKarta Primi()
        {
            if (udp.Available == 0)
            {
                return PristiglaKarta.Nista();
            }
            EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
            int primljeno = udp.ReceiveFrom(bafer, ref posiljalac);
            string poruka = Encoding.UTF8.GetString(bafer, 0, primljeno);
            if (!poruka.StartsWith("ZAMJENA|"))
            {
                return PristiglaKarta.Nista();
            }
            Karta karta = Karta.IzPoruke(poruka.Substring("ZAMJENA|".Length));
            return new PristiglaKarta(true, karta, posiljalac);
        }
    }

    public class PristiglaKarta
    {
        public bool Stigla { get; private set; }
        public Karta Karta { get; private set; }
        public EndPoint Posiljalac { get; private set; }

        public PristiglaKarta(bool stigla, Karta karta, EndPoint posiljalac)
        {
            Stigla = stigla;
            Karta = karta;
            Posiljalac = posiljalac;
        }

        public static PristiglaKarta Nista()
        {
            return new PristiglaKarta(false, new Karta("", ""), new IPEndPoint(IPAddress.Any, 0));
        }
    }
}