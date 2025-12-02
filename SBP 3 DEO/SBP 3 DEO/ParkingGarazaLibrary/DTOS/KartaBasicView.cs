

namespace ParkingGarazaLibrary.DTOS
{
    public class KartaBasicView
    {
        public int IdKarte { get; set; }
        public int IdOperatera { get; set; }
        public int IdParkingMesta { get; set; }

        public KartaBasicView() { }

        public KartaBasicView(int idKarte, int idOperatera, int idParkingMesta)
        {
            this.IdKarte = idKarte;
            this.IdOperatera = idOperatera;
            this.IdParkingMesta = idParkingMesta;
        }
    }
}
