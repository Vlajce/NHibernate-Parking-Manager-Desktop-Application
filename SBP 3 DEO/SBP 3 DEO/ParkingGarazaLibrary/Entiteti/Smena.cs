using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    internal class Smena
    {
        internal protected virtual int ID { get; protected set; }
        internal protected virtual DateTime VremeOd { get; set; }
        internal protected virtual DateTime VremeDo { get; set; }
        internal protected virtual DateTime DatumOd { get; set; }
        internal protected virtual DateTime DatumDo { get; set; }

        internal protected virtual Operater Kontrolor { get; set; }
        internal protected virtual IList<Radi_U> RadeUSmeni { get; set; }

        internal Smena()
        {
            RadeUSmeni = new List<Radi_U>();
        }
    }
}
