namespace ParkingGarazaLibrary.DTOS
{
    public class SmenaBasicView
    {
        public int IdSmene { get; set; }
        public DateTime VremeOd { get; set; }
        public DateTime VremeDo { get; set; }
        public int IdKontrolora { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }

        public SmenaBasicView() { }

        public SmenaBasicView(int idS, DateTime vreod, DateTime vredo, int idK, DateTime dod, DateTime ddo)
        {
            this.IdSmene = idS;
            this.VremeDo = vredo;
            this.VremeOd = vreod;
            this.DatumDo = ddo;
            this.DatumOd = dod;
            this.IdKontrolora = idK;
        }
    }
}
