

namespace ParkingGarazaLibrary.DTOS
{
    public class KartaView
    {
        public int IdKartice { get; set; }

        public KartaView() { }

        public KartaView(int idKartice)
        {
            IdKartice = idKartice;
           
        }
    }
}
