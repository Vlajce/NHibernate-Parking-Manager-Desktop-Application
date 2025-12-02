using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingServis.Entiteti;
using FluentNHibernate.Mapping;
using FluentNHibernate.Conventions.Helpers;

namespace ParkingServis.Mapiranja
{
    internal class Radi_UMapiranje : ClassMap<Radi_U>
    {

        public Radi_UMapiranje()
        {
            Table("RADI_U");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            References(x => x.Operater).Column("ID_OPERATERA").LazyLoad();//.Cascade.None();
            References(x => x.Smena).Column("ID_SMENE").LazyLoad();//.Cascade.None();
        }
    }
}
