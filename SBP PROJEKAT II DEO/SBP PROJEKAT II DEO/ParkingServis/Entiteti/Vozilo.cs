using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Vozilo
    {
        public virtual int ID { get; protected set; }
        public virtual string RegBroj { get;  set;}
        public virtual string Marka { get; set; }
        public virtual char Tip { get; set; }

        public virtual Osoba Vlasnik { get; set; }
        public virtual Parking_Mesto ParkingMesto { get; set; }
        public virtual PojedinacnaKarta PojedinacnaKarta { get; set; }

        public Vozilo() {
        
        } 
    }
}
