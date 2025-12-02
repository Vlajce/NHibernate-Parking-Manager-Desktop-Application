

namespace ParkingGarazaLibrary.DTOS
{
    public class VlasnikView : OsobaView
    {

        public VlasnikView() { }

        public VlasnikView(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
        }
    }
}
