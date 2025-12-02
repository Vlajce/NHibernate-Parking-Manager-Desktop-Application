using FluentNHibernate.Cfg.Db;
using FluentNHibernate.Cfg;
using NHibernate;
using ParkingServis.Mapiranja;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingGarazaLibrary;

namespace ParkingGarazaLibrary
{
    class DataLayer
    {
        private static ISessionFactory _factory = null;
        private static object lockObj = new object();


        public static ISession GetSession()
        {
            if (_factory == null)
            {
                lock (lockObj)
                {
                    if (_factory == null)
                    {
                        _factory = CreateSessionFactory();
                    }
                }
            }

            return _factory.OpenSession();
        }

        private static ISessionFactory CreateSessionFactory()
        {
            try
            {
                // ShowSql prikazuje SQL koji je generisan, ali u .NET Core aplikacijama se prikazuju u konzoli.
                // Ako se aplikacija pokrene sa dotnet bin\Debug\net8.0-windows\ProdavnicaIgracaka.dll, mogu da se vide

                var cfg = OracleManagedDataClientConfiguration.Oracle10
                            .ShowSql()
                            //.ConnectionString(c => c.Is("Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;User Id=S18904;Password=S18904"));
                            .ConnectionString(c => c.Is("DATA SOURCE=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;PERSIST SECURITY INFO=True;USER ID=S18904;Password=S18904"));
                            

                return Fluently.Configure()
                        .Database(cfg)
                        .Mappings(m => m.FluentMappings.AddFromAssemblyOf<OsobaMapiranje>())
                        //.ExposeConfiguration(BuildSchema)
                        .BuildSessionFactory();
            }
            catch (Exception e)
            {
                ErrorHandler.HandleError(e);
                return null;
            }
        }

        /*private static void BuildSchema(NHibernate.Cfg.Configuration cfg)
        {
            // Konfiguracija
        }*/
    }
}