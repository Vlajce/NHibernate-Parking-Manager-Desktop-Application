using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Radi_U
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual Operater Operater { get; set; }
        internal protected virtual Smena Smena { get; set; }

        internal Radi_U() {
        
        }
    }
}
