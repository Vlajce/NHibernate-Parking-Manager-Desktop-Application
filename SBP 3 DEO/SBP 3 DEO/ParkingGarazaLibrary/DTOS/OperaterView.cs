

namespace ParkingGarazaLibrary.DTOS
{
    public class OperaterView : OsobaView
    {
        public DateTime DatumZaposlenja { get; set; }

        public OperaterView() { }

        public OperaterView(int iD, string jMBG, string licnoIme, string prezime, DateTime datumRodjenja, DateTime datumZaposlenja) : base(iD, jMBG, licnoIme, prezime, datumRodjenja)
        {
            DatumZaposlenja = datumZaposlenja;
        }
    }
}
