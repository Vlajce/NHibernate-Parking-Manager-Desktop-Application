

namespace ParkingGarazaLibrary.DTOS
{
    public class KontrolorView
    {
        public int ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }


        public KontrolorView() { }

        public KontrolorView(int iD, string licnoIme, string prezime, DateTime datumOd, DateTime datumDo)
        {
            this.ID = iD;
            this.Ime = licnoIme;
            this.Prezime = prezime;
            this.DatumOd = datumOd;
            this.DatumDo = datumDo;
        }
    }
}
