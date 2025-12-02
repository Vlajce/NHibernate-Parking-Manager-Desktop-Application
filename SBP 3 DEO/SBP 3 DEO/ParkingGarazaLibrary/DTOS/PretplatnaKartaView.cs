

namespace ParkingGarazaLibrary.DTOS
{
    public class PretplatnaView : KartaView
    {
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public PretplatnaView() { }

        public PretplatnaView(int idKarte, DateTime DatumOd, DateTime DatumDo) : base(idKarte)
        {
            this.DatumOd = DatumOd;
            this.DatumDo = DatumDo;
        }
    }
}
