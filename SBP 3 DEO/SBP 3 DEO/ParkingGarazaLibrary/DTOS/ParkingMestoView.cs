

namespace ParkingGarazaLibrary.DTOS
{
    public class ParkingView
    {
        public int IDParkingMesta { get; set; }

        public int Sprat { get; set; }

        public char Status { get; set; }

        public string Kategorija { get; set; }

        public ParkingView() { }

        public ParkingView(int IdParkingMesta, int sprat, string kategorija, char status)
        {
            IDParkingMesta = IdParkingMesta;
            Sprat = sprat;
            Kategorija = kategorija;
            Status = status;
        }
    }
}
