using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Radi_U
    {
        public virtual int ID { get; protected set; }
        public virtual Operater Operater { get; set; }
        public virtual Smena Smena { get; set; }

        public Radi_U() {
        
        }
    }
}
