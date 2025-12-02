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
    internal class VoziloMapiranje : ClassMap<Vozilo>
    {
        public VoziloMapiranje()
        {

            Table("VOZILO");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.RegBroj, "REG_BROJ");
            Map(x => x.Marka, "MARKA");
            Map(x => x.Tip, "TIP");

            References(x => x.Vlasnik).Column("ID_VLASNIKA").LazyLoad();

            //1:1 Vozilo-Parking_Mesto
            References(x => x.ParkingMesto)
                    .Column("ID_PARKING_MESTA")
                    .Unique()
                    .Cascade.None();

            //1:1 Vozilo - Pojedinacna karta
            HasOne(x => x.PojedinacnaKarta)
                .PropertyRef(nameof(PojedinacnaKarta.Vozilo))
                .Cascade.All();
                //.Cascade.None();
        }
    }
}
