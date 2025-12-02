using FluentNHibernate.Automapping.Steps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Karta
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual string TipKarte { get; set; }

        internal protected virtual Operater Operater { get; set; }
        internal protected virtual Parking_Mesto ParkingMesto { get; set; }

        internal Karta() { }

    }

    internal class PretplatnaKarta : Karta
    {
        internal protected virtual Vlasnik Vlasnik { get; set; }
        internal protected virtual DateTime DatumOd { get; set; }
        internal protected virtual DateTime DatumDo { get; set; }
    }

    internal class PojedinacnaKarta : Karta
    {
        internal protected virtual Vozilo Vozilo { get; set; }
        internal protected virtual DateTime VremeIzlaska { get; set; }
        internal protected virtual DateTime VremeUlaska { get; set; }
    }

}
