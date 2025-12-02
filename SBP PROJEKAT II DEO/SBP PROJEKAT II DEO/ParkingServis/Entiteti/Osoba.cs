using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Osoba
    {
        public virtual int ID { get; protected set; }
        public virtual string JMBG { get;  set;}
        public virtual string TipOsobe{ get; set; }
        public virtual string LicnoIme { get; set; }
        public virtual string Prezime { get; set; }
        public virtual DateTime DatumRodjenja { get; set; }

        public Osoba() { }
    }

    public class Operater : Osoba
    {
        public virtual DateTime DatumZaposlenja { get; set; }

        public virtual IList<Smena> KonotrolorSmena { get; set; }
        public virtual IList<Karta> ProdajneKarte { get; set; }
        public virtual IList<Radi_U> RadeOperateri { get; set; }

        public Operater()
        {
            KonotrolorSmena = new List<Smena>();
            RadeOperateri = new List<Radi_U>();
            ProdajneKarte = new List<Karta>();
        }

    }

    public class Vlasnik : Osoba
    {
        public virtual IList<Karta> PretplatneKarte { get; set; }
        public virtual IList<Vozilo> Vozila { get; set; }

        public Vlasnik()
        {
            PretplatneKarte = new List<Karta>();
            Vozila = new List<Vozilo>();
        }
    }

}
