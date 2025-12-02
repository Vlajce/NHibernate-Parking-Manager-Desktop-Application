

namespace ParkingGarazaLibrary.DTOS
{
    public class PojedinacnaView : KartaView
    {
        public DateTime VremeUlaska { get; set; }
        public DateTime VremeIzlaska { get; set; } 

        public PojedinacnaView() { }

        public PojedinacnaView(int idKarte, DateTime VremeUlaska, DateTime VremeIzlaska) : base(idKarte)
        {
            this.VremeUlaska = VremeUlaska;
            this.VremeIzlaska = VremeIzlaska;
        }
    }
}
