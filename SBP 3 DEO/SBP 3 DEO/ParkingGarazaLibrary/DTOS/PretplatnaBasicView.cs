

namespace ParkingGarazaLibrary.DTOS
{

    public class PretplatnaBasicView : KartaBasicView
    {
        public string VlasnikJMBG { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public PretplatnaBasicView() { }

        public PretplatnaBasicView(int idKarte, DateTime datumOd, DateTime datumDo, int idoperatera, int idParkingMesta, string JMBGVlasnik) : base(idKarte, idoperatera, idParkingMesta)
        {
            this.VlasnikJMBG = JMBGVlasnik;
            this.DatumOd = datumOd;
            this.DatumDo = datumDo;
        }
    }
}
