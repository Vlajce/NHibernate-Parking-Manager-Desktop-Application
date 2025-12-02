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
    internal class Parking_MestoMapiranje : ClassMap<Parking_Mesto>
    {
        public Parking_MestoMapiranje()
        {

            Table("PARKING_MESTO");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.Status, "STATUS");
            Map(x => x.Sprat, "SPRAT");
            Map(x => x.Kategorija, "KATEGORIJA");

            // 1:1 Parking_Mesto-Karta
            References(x => x.Karta)
                    .Column("ID_KARTE")
                    .Unique()
                    //.Cascade.None()
                    .Cascade.All();


            // 1:1 Parking_Mesto-Vozilo
            HasOne(x => x.Vozilo)
            .PropertyRef(nameof(Vozilo.ParkingMesto))
            //.Cascade.All();
            .Cascade.None();
        }
    }
}
