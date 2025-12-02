using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingServis.Entiteti;
using FluentNHibernate.Mapping;
using FluentNHibernate.Conventions.Helpers;
using System.Data.SqlTypes;

namespace ParkingServis.Mapiranja
{
    internal class SmenaMapiranje : ClassMap<Smena>
    {

        public SmenaMapiranje()
        {

            Table("SMENA");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.VremeOd, "VREME_OD");
            Map(x => x.VremeDo, "VREME_DO");
            Map(x => x.DatumOd, "DATUM_OD");
            Map(x => x.DatumDo, "DATUM_DO");

            // HasManyToMany(x => x.Osobe).Table("RADI_U")
            //  .ParentKeyColumn("Id_SMENE")
            //    .ChildKeyColumn("Id_OPERATERA").
            //    Cascade.All().Inverse();

            //N:M Smena-Operater => RADI_U
            HasMany(x => x.RadeUSmeni).KeyColumn("ID_SMENE").LazyLoad().Cascade.All().Inverse();

            // 1:N Kontrolor(Operater)-Smena
            References(p => p.Kontrolor).Column("ID_KONTROLORA").LazyLoad();

        }
    }
}
