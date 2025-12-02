using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Parking_Mesto
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual char Status { get; set; }
        internal protected virtual int Sprat { get; set; }
        internal protected virtual string Kategorija { get; set;}

        internal protected virtual Karta Karta { get; set; }
        internal protected virtual Vozilo Vozilo { get; set; }

        internal Parking_Mesto()
        {

        }
    }
}
