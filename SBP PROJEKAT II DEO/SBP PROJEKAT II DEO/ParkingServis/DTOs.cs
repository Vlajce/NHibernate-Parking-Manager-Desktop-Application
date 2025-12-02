using FluentNHibernate.Conventions.Inspections;
using ParkingServis.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis
{
    #region Karta

    public class KartaBasic
    {
        public int IdKarte { get; set; }
        public int IdOperatera { get; set; }
        public int IdParkingMesta { get; set; }

        public KartaBasic() { }

        public KartaBasic(int idKarte, int idOperatera, int idParkingMesta)
        {
            this.IdKarte = idKarte;
            this.IdOperatera = idOperatera;
            this.IdParkingMesta = idParkingMesta;
        }
    }

    public class PretplatnaKartaBasic : KartaBasic
    {
        public string VlasnikJMBG { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public PretplatnaKartaBasic() { }

        public PretplatnaKartaBasic(int idKarte, DateTime datumOd, DateTime datumDo, int idoperatera, int idParkingMesta, string JMBGVlasnik) : base(idKarte, idoperatera, idParkingMesta)
        {
            this.VlasnikJMBG = JMBGVlasnik;
            this.DatumOd = datumOd;
            this.DatumDo = datumDo;
        }
    }

    public class PojedinacnaKartaBasic : KartaBasic
    {
        public int IdVozila { get; set; }
        public DateTime VremeUlaska { get; set; }
        public DateTime VremeIzlaska { get; set; }

        public PojedinacnaKartaBasic() { }

        public PojedinacnaKartaBasic(int idKartice, DateTime VremeUlaska, DateTime VremeIzlaska, int idoperatera, int idParkingMesta, int idVozila) : base(idKartice, idoperatera, idParkingMesta)
        {
            this.IdVozila = idVozila;
            this.VremeUlaska = VremeUlaska;
            this.VremeIzlaska = VremeIzlaska;
        }
    }

    public class KartaPregled
    {
        public int IdKartice { get; set; }
        //public int IdParkingMesta { get; set; }

        public KartaPregled() { }

        public KartaPregled(int idKartice /*int idParkingMesta*/)
        {
            IdKartice = idKartice;
            //IdParkingMesta = idParkingMesta;
        }
    }

    public class PretplatnaPregled : KartaPregled
    {
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public PretplatnaPregled() { }

        public PretplatnaPregled(int idKarte, DateTime DatumOd, DateTime DatumDo) : base(idKarte)
        {
            this.DatumOd = DatumOd;
            this.DatumDo = DatumDo;
        }
    }
    public class PojedinacnaPregled : KartaPregled
    {
        public DateTime VremeUlaska { get; set; }
        public DateTime VremeIzlaska { get; set; } //ovo uopste ni ne treba

        public PojedinacnaPregled() { }

        public PojedinacnaPregled(int idKarte, DateTime VremeUlaska, DateTime VremeIzlaska) : base(idKarte)
        {
            this.VremeUlaska = VremeUlaska;
            this.VremeIzlaska = VremeIzlaska;
        }
    }

    #endregion

    #region Osoba

    public class OsobaBasic
    {
        public int ID { get; set; }
        public string JMBG { get; set; }
        public string LicnoIme { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }

        public OsobaBasic() { }

        public OsobaBasic(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja)
        {
            ID = iD;
            JMBG = jMBG;
            LicnoIme = licnoIme;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
        }
    }

    public class OperaterBasic : OsobaBasic
    {
        public DateTime DatumZaposlenja { get; set; }

        public OperaterBasic() { }

        public OperaterBasic(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja, DateTime datumZaposlenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
            this.DatumZaposlenja = datumZaposlenja;
        }
    }

    public class VlasnikBasic : OsobaBasic
    {

        public VlasnikBasic() { }

        public VlasnikBasic(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
        }
    }

    public class KontrolorBasic : OperaterBasic
    {
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public KontrolorBasic() { }

        public KontrolorBasic(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja, DateTime datumZaposlenja, DateTime datumOd, DateTime datumDo) : base(iD, jMBG, licnoIme, prezime, datumRodjenja, datumZaposlenja)
        {
            this.DatumOd = datumOd;
            this.DatumDo = datumDo;
        }
    }

    public class OsobaPregled
    {
        public int ID { get; set; }
        public string JMBG { get; set; }
        public string LicnoIme { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }

        public OsobaPregled() { }

        public OsobaPregled(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja)
        {
            ID = iD;
            JMBG = jMBG;
            LicnoIme = licnoIme;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
        }
    }

    public class OperaterPregled : OsobaPregled
    {
        public DateTime DatumZaposlenja { get; set; }

        public OperaterPregled() { }

        public OperaterPregled(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja, DateTime datumZaposlenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
            DatumZaposlenja = datumZaposlenja;
        }
    }

    public class VlasnikPregled : OsobaPregled
    {

        public VlasnikPregled() { }

        public VlasnikPregled(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
        }
    }

    public class KontrolorPregled
    {
        public int ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }


        public KontrolorPregled() { }

        public KontrolorPregled(int iD, string licnoIme, string prezime, DateTime datumOd, DateTime datumDo)
        {
            this.ID = iD;
            this.Ime = licnoIme;
            this.Prezime = prezime;
            this.DatumOd = datumOd;
            this.DatumDo = datumDo;
        }
    }

    #endregion

    #region Parking_Mesto

    public class ParkingBasic
    {

    }


    public class ParkingPregled
    {
        public int IDParkingMesta { get; set; }

        public int Sprat { get; set; }

        public char Status { get; set; }

        public string Kategorija { get; set; }

        public ParkingPregled() { }

        public ParkingPregled(int IdParkingMesta, int sprat, string kategorija, char status)
        {
            IDParkingMesta = IdParkingMesta;
            Sprat = sprat;
            Kategorija = kategorija;
            Status = status;
        }
    }
    #endregion

    #region Radi_U
    #endregion

    #region Smena

    public class SmenaBasic
    {
        public int IdSmene { get; set; }
        public DateTime VremeOd { get; set; }
        public DateTime VremeDo { get; set; }
        public int IdKontrolora { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public SmenaBasic() { }

        public SmenaBasic(int idS, DateTime vreod, DateTime vredo, int idK, DateTime dod, DateTime ddo)
        {
            this.IdSmene = idS;
            this.VremeDo = vredo;
            this.VremeOd = vreod;
            this.DatumDo = ddo;
            this.DatumOd = dod;
            this.IdKontrolora = idK;
        }
    }
    public class SmenaPregled
    {
        public int IdSmene { get; set; }
        public DateTime VremeOd { get; set; }
        public DateTime VremeDo { get; set; }

        public SmenaPregled() { }

        public SmenaPregled(int idS, DateTime vremeOd, DateTime vremeDo)
        {
            this.IdSmene = idS;
            this.VremeOd = vremeOd;
            this.VremeDo = vremeDo;
        }
    }


    #endregion

    #region Vozilo
    public class VoziloPregled
    {
        public int ID { get; set; }
        public string RegBroj { get; set; }
        public string Marka { get; set; }
        public char Tip { get; set; }
   

        public VoziloPregled () { }


        public VoziloPregled(int iD, string Regbr, string m, char tip)
        {
            ID = iD;
            RegBroj = Regbr;
            Marka = m;
            Tip = tip;
           
        }
    }
    #endregion
}
