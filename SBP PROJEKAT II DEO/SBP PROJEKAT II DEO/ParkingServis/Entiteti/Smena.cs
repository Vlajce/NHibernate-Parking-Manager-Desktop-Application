using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingServis.Entiteti
{
    public class Smena
    {
        public virtual int ID { get; protected set; }
        public virtual DateTime VremeOd { get; set; }
        public virtual DateTime VremeDo { get; set; }
        public virtual DateTime DatumOd { get; set; }
        public virtual DateTime DatumDo { get; set; }

        public virtual Operater Kontrolor { get; set; }
        public virtual IList<Radi_U> RadeUSmeni { get; set; }

        public Smena()
        {
            RadeUSmeni = new List<Radi_U>();
        }
    }
}
