using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Osoba
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual string JMBG { get;  set;}
        internal protected virtual string TipOsobe{ get; set; }
        internal protected virtual string LicnoIme { get; set; }
        internal protected virtual string Prezime { get; set; }
        internal protected virtual DateTime DatumRodjenja { get; set; }

        internal Osoba() { }
    }

    internal class Operater : Osoba
    {
        internal protected virtual DateTime DatumZaposlenja { get; set; }

        internal protected virtual IList<Smena> KonotrolorSmena { get; set; }
        internal protected virtual IList<Karta> ProdajneKarte { get; set; }
        internal protected virtual IList<Radi_U> RadeOperateri { get; set; }

        internal Operater()
        {
            KonotrolorSmena = new List<Smena>();
            RadeOperateri = new List<Radi_U>();
            ProdajneKarte = new List<Karta>();
        }

    }

    internal class Vlasnik : Osoba
    {
        internal protected virtual IList<Karta> PretplatneKarte { get; set; }
        internal protected virtual IList<Vozilo> Vozila { get; set; }

        internal Vlasnik()
        {
            PretplatneKarte = new List<Karta>();
            Vozila = new List<Vozilo>();
        }
    }

}
