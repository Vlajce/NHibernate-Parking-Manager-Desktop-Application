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
    internal class OsobaMapiranje : ClassMap<ParkingServis.Entiteti.Osoba>
    {
        public OsobaMapiranje()
        {
            Table("OSOBA");

            Id(x => x.ID, "ID").GeneratedBy.TriggerIdentity();

            //mapiranje podklasa
            DiscriminateSubClassesOnColumn("TIP_OSOBE");


            Map(x => x.JMBG, "JMBG");
            Map(x => x.LicnoIme, "LICNO_IME");
            Map(x => x.Prezime, "PREZIME");
            Map(x => x.DatumRodjenja, "DATUM_RODJENJA");
        }
    }

    internal class OperaterMapiranje : SubclassMap<Operater>
    {
        public OperaterMapiranje()
        {
            DiscriminatorValue("OPERATER");

            Map(x => x.DatumZaposlenja, "DATUM_ZAPOSLENJA");

            HasMany(x => x.ProdajneKarte).KeyColumn("ID_OPERATERA").LazyLoad().Cascade.All().Inverse();
            HasMany(x => x.KonotrolorSmena).KeyColumn("ID_KONTROLORA").LazyLoad().Cascade.All().Inverse();

            HasMany(x => x.RadeOperateri).KeyColumn("ID_OPERATERA").LazyLoad().Cascade.All().Inverse();
        }
    }
    internal class VlasnikMapiranje : SubclassMap<Vlasnik>
    {
        public VlasnikMapiranje()
        {
            DiscriminatorValue("VLASNIK");

            //1:N Vlasnik-Vozilo
            HasMany(x => x.Vozila).KeyColumn("ID_VLASNIKA").LazyLoad().Cascade.All().Inverse();
            //1:N Vlasnik-Karta IZDAJE_SE
            HasMany(x => x.PretplatneKarte).KeyColumn("ID_VLASNIKA").LazyLoad().Cascade.All().Inverse();
        }
    }
}
