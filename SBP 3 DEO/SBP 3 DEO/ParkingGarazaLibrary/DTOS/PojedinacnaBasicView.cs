

namespace ParkingGarazaLibrary.DTOS
{
    public class PojedinacnaBasicView : KartaBasicView
    {
        public int IdVozila { get; set; }
        public DateTime VremeUlaska { get; set; }
        public DateTime VremeIzlaska { get; set; }

        public PojedinacnaBasicView() { }

        public PojedinacnaBasicView(int idKartice, DateTime VremeUlaska, DateTime VremeIzlaska, int idoperatera, int idParkingMesta, int idVozila) : base(idKartice, idoperatera, idParkingMesta)
        {
            this.IdVozila = idVozila;
            this.VremeUlaska = VremeUlaska;
            this.VremeIzlaska = VremeIzlaska;
        }
    }
}
