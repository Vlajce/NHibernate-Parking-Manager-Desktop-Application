

namespace ParkingGarazaLibrary.DTOS
{
    public class OsobaView
    {
        public int ID { get; set; }
        public string JMBG { get; set; }
        public string LicnoIme { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }

        public OsobaView() { }

        public OsobaView(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja)
        {
            ID = iD;
            JMBG = jMBG;
            LicnoIme = licnoIme;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
        }
    }
}
