using FluentNHibernate.Automapping.Steps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Karta
    {
        public virtual int ID { get; protected set; }
        public virtual string TipKarte { get; set; }

        public virtual Operater Operater { get; set; }
        public virtual Parking_Mesto ParkingMesto { get; set; }

        public Karta() { }

    }

    public class PretplatnaKarta : Karta
    {
        public virtual Vlasnik Vlasnik { get; set; }
        public virtual DateTime DatumOd { get; set; }
        public virtual DateTime DatumDo { get; set; }
    }

    public class PojedinacnaKarta : Karta
    {
        public virtual Vozilo Vozilo { get; set; }
        public virtual DateTime VremeIzlaska { get; set; }
        public virtual DateTime VremeUlaska { get; set; }
    }

}
