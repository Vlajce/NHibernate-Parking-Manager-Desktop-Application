

namespace ParkingGarazaLibrary.DTOS
{
    public class VoziloView
    {
        public int ID { get; set; }
        public string RegBroj { get; set; }
        public string Marka { get; set; }
        public char Tip { get; set; }


        public VoziloView() { }


        public VoziloView(int iD, string Regbr, string m, char tip)
        {
            ID = iD;
            RegBroj = Regbr;
            Marka = m;
            Tip = tip;

        }
    }
}
