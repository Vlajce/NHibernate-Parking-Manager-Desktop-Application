using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Parking_Mesto
    {
        public virtual int ID { get; protected set; }
        public virtual char Status { get; set; }
        public virtual int Sprat { get; set; }
        public virtual string Kategorija { get; set;}

        public virtual Karta Karta { get; set; }
        public virtual Vozilo Vozilo { get; set; }

        public Parking_Mesto()
        {

        }
    }
}
