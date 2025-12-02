using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingServis.Entiteti;
using FluentNHibernate.Mapping;
using FluentNHibernate.Conventions.Helpers;
using static ParkingServis.Entiteti.Karta;

namespace ParkingServis.Mapiranja
{
    internal class KartaMapiranje : ClassMap<Karta>
    {
        public KartaMapiranje()
        {
            Table("KARTA");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            //mapiranje podklasa
            DiscriminateSubClassesOnColumn("TIP_KARTE");

            //N:1 Karta-Operater
            References(x => x.Operater).Column("ID_OPERATERA").LazyLoad();

            //1:1 Karta-Parking_Mesto
            HasOne(x => x.ParkingMesto)
                    .PropertyRef(nameof(Parking_Mesto.Karta))
                    //.Cascade.All();
                    .Cascade.None();
        }
    }

    internal class PretplatnaKartaMapiranje : SubclassMap<PretplatnaKarta>
    {
        public PretplatnaKartaMapiranje()
        {
            DiscriminatorValue("PRETPLATNA");

            Map(x => x.DatumOd, "DATUM_OD");
            Map(x => x.DatumDo, "DATUM_DO");

            //N:1 Karta-Vlasnik
            References(x => x.Vlasnik).Column("ID_VLASNIKA").LazyLoad();
        }
    }

    internal class PojedinacnaKartaMapiranje : SubclassMap<PojedinacnaKarta>
    {
        public PojedinacnaKartaMapiranje()
        {
            DiscriminatorValue("POJEDINACNA");

            Map(x => x.VremeUlaska, "VREME_ULASKA");
            Map(x => x.VremeIzlaska, "VREME_IZLASKA");

            //1:1 Karta-Vozilo
            //HasOne(x => x.Vozilo).Cascade.All();
            References(x => x.Vozilo)
                .Column("ID_VOZILA")
                .Unique()
                .Cascade.None(); //Ostavljamo vozilo u bazi u dogovoru sa profesorom Darkom
        }
    }

}
