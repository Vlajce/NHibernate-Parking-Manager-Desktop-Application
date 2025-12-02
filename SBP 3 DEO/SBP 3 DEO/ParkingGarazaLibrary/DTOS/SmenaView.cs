

namespace ParkingGarazaLibrary.DTOS
{
    public class SmenaView
    {
        public int IdSmene { get; set; }
        public DateTime VremeOd { get; set; }
        public DateTime VremeDo { get; set; }

        public SmenaView() { }

        public SmenaView(int idS, DateTime vremeOd, DateTime vremeDo)
        {
            this.IdSmene = idS;
            this.VremeOd = vremeOd;
            this.VremeDo = vremeDo;
        }
    }
}
