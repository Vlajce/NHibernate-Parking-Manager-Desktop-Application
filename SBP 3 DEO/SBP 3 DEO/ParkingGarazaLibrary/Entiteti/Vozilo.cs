using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Vozilo
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual string RegBroj { get;  set;}
        internal protected virtual string Marka { get; set; }
        internal protected virtual char Tip { get; set; }

        internal protected virtual Osoba Vlasnik { get; set; }
        internal protected virtual Parking_Mesto ParkingMesto { get; set; }
        internal protected virtual PojedinacnaKarta PojedinacnaKarta { get; set; }

        internal Vozilo() {
        
        } 
    }
}
