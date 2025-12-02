using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingServis.Entiteti;
using FluentNHibernate.Conventions;
using NHibernate.Linq;

namespace ParkingGarazaLibrary
{
    public class DTOManager
    {

        #region Pretplatna Karta
        public static Result<List<PretplatnaView>, string> GetPretplatneKarteInfo()
        {
            List<PretplatnaView> pretplatneInfo = new List<PretplatnaView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<PretplatnaKarta> pretplatne = from pr in session.Query<PretplatnaKarta>() select pr;

                foreach (PretplatnaKarta pk in pretplatne)
                {
                    pretplatneInfo.Add(new PretplatnaView(pk.ID, pk.DatumOd, pk.DatumDo));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti pretplatne karte.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return pretplatneInfo;
        }

        public async static Task<Result<PretplatnaBasicView, string>> GetPretplatnaPregledAsync(int kartaId)
        {
            

            ISession? session = null;

            PretplatnaBasicView pkb = new PretplatnaBasicView();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                PretplatnaKarta pk = await session.LoadAsync<PretplatnaKarta>(kartaId);

                pkb = new PretplatnaBasicView(pk.ID, pk.DatumOd, pk.DatumDo, pk.Operater.ID, pk.ParkingMesto.ID, pk.Vlasnik.JMBG);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti pretplatnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return pkb;
        }

        public async static Task<Result<bool,string>> DodajPretplatnuKartuAsync(PretplatnaBasicView pkb)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater op =  await session.LoadAsync<Operater>(pkb.IdOperatera);

                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pkb.IdParkingMesta);

                Vlasnik vl = await (from v in session.Query<Vlasnik>()
                                          where v.JMBG == pkb.VlasnikJMBG
                                          select v).FirstOrDefaultAsync();


                PretplatnaKarta pk = new PretplatnaKarta();
                pk.DatumOd = pkb.DatumOd;
                pk.DatumDo = pkb.DatumDo;
                pk.Operater = op;
                pk.ParkingMesto = pm;
                pk.Vlasnik = vl;

                await  session.SaveOrUpdateAsync(pk);
                await session.FlushAsync();

                pm.Status = 'Z';
                pm.Karta = pk;
                await session.UpdateAsync(pm);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati pretplatnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        public async static Task<Result<bool, string>> AzurirajPretplatnuAsync(int operaterId,int kartaId, int pmId,DateTime DatumOd , DateTime DatumDo)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater op = await session.LoadAsync<Operater>(operaterId);

                PretplatnaKarta pk = await session.LoadAsync<PretplatnaKarta>(kartaId);

                Parking_Mesto staroPM = await session.LoadAsync<Parking_Mesto>(pk.ParkingMesto.ID);
                Parking_Mesto novoPM = await session.LoadAsync<Parking_Mesto>(pmId);

                pk.DatumOd = DatumOd;
                pk.DatumDo = DatumDo;
                pk.ParkingMesto = novoPM;
                pk.Operater = op;

                await session.SaveOrUpdateAsync(pk);
                await session.FlushAsync();

                if (staroPM.ID != novoPM.ID)
                {
                    staroPM.Status = 'S';
                    staroPM.Karta = null;
                    await session.SaveOrUpdateAsync(staroPM);
                    await session.FlushAsync();
                }

                novoPM.Status = 'Z';
                novoPM.Karta = pk;
                await session.SaveOrUpdateAsync(novoPM);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće ažurirati pretplatnu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return true;
        }

        public async static Task<Result<bool, string>> ObrisiPretplatnuKartuAsync(int idKarte)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                PretplatnaKarta pk = await session.LoadAsync<PretplatnaKarta>(idKarte);
                if (pk == null)
                    return false;

                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pk.ParkingMesto.ID);

                pm.Status = 'S';
                pm.Karta = null;
                await session.SaveOrUpdateAsync(pm);
                await session.FlushAsync();

                await session.DeleteAsync(pk);
                await session.FlushAsync();

                
            }
            catch (Exception)
            {
                return "Nemoguće obrisati pretplatnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

       

        #endregion

        #region Pojedinacna Karta
        public static Result<List<PojedinacnaView>,string> GetPojedinacneKarteInfo()
        {
            List<PojedinacnaView> pojedinacneInfo = new List<PojedinacnaView>();
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<PojedinacnaKarta> pojedinacne = from pr in session.Query<PojedinacnaKarta>() select pr;

                foreach (PojedinacnaKarta pk in pojedinacne)
                {
                    pojedinacneInfo.Add(new PojedinacnaView(pk.ID, pk.VremeUlaska, pk.VremeIzlaska));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti pojedinacne karte.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return pojedinacneInfo;
        }

        public async static Task<Result<PojedinacnaBasicView, string>> GetPojedinacnaPregledAsync(int kartaId)
        {
            PojedinacnaBasicView pkb = new PojedinacnaBasicView();

            ISession? session = null;
            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                PojedinacnaKarta pk  = await session.LoadAsync<PojedinacnaKarta>(kartaId);

                pkb = new PojedinacnaBasicView(pk.ID, pk.VremeUlaska, pk.VremeIzlaska, pk.Operater.ID, pk.ParkingMesto.ID, pk.Vozilo.ID);
            }
            catch (Exception ex)
            {
                return "Nemoguce vratiti pojedinacnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return pkb;
        }


        public async static Task<Result<bool, string>> DodajPojedinacnuKartuAsync(PojedinacnaBasicView pkb)
        {
            ISession? session = null;
            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater o = await session.LoadAsync<Operater>(pkb.IdOperatera);
                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pkb.IdParkingMesta);
                Vozilo v = await session.LoadAsync<Vozilo>(pkb.IdVozila);

                if(!pm.Kategorija.Contains(v.Tip))
                {
                    return false;
                }

                PojedinacnaKarta pk = new PojedinacnaKarta();
                pk.VremeUlaska = pkb.VremeUlaska;
                pk.VremeIzlaska = pkb.VremeIzlaska;
                pk.Operater = o;
                pk.ParkingMesto = pm;
                pk.Vozilo = v;

                await session.SaveOrUpdateAsync(pk);
                await session.FlushAsync();

                pm.Status = 'Z';
                pm.Karta = pk;
                await session.SaveOrUpdateAsync(pm);
                await session.FlushAsync();

               
                v.ParkingMesto = pm;
                v.PojedinacnaKarta = pk;
                await session.SaveOrUpdateAsync(v);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati pojedinacnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        public async static Task<Result<bool, string>> AzurirajPojedinacnuKartuAsync(int operaterId,int kartaId,int voziloId, int pmId,DateTime VremeUlaska, DateTime VremeIzlaska)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                PojedinacnaKarta pk = await session.LoadAsync<PojedinacnaKarta>(kartaId);

                Operater op = await session.LoadAsync<Operater>(operaterId);

                Parking_Mesto staroPM = await session.LoadAsync<Parking_Mesto>(pk.ParkingMesto.ID);
                Parking_Mesto novoPM = await session.LoadAsync<Parking_Mesto>(pmId);

                Vozilo v = await session.LoadAsync<Vozilo>(voziloId);

               

                pk.VremeUlaska = VremeUlaska;
                pk.VremeIzlaska = VremeIzlaska;
                pk.ParkingMesto = novoPM;
                pk.Operater = op;

                await session.SaveOrUpdateAsync(pk);
                await session.FlushAsync();

                if (staroPM.ID != novoPM.ID)
                {
                    staroPM.Status = 'S';
                    staroPM.Karta = null;
                    await session.SaveOrUpdateAsync(staroPM);
                    await session.FlushAsync();
                }

                novoPM.Status = 'Z';
                novoPM.Karta = pk;
                await session.SaveOrUpdateAsync(novoPM);
                await session.FlushAsync();

                v.ParkingMesto = novoPM;
                await session.SaveOrUpdateAsync(v);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće ažurirati pojedinacnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return true;
        }

        public async static Task<Result<bool, string>> ObrisiPojedinacnuKartuAsync(int idKarte)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                PojedinacnaKarta pk = await session.LoadAsync<PojedinacnaKarta>(idKarte);
                if (pk == null)
                    return false;

                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pk.ParkingMesto.ID);
                Vozilo v = await session.LoadAsync<Vozilo>(pk.Vozilo.ID);

                await session.DeleteAsync(pk);

                v.ParkingMesto = null;
                await session.SaveOrUpdateAsync(v);

                pm.Status = 'S';
                pm.Karta = null;
                await session.SaveOrUpdateAsync(pm);

                await session.FlushAsync();
    
            }
            catch (Exception)
            {
                return "Nemoguće obrisati pojedinacnu kartu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

      

        #endregion

        #region Vozilo
        public static Result<List<VoziloView>, string> GetVozilaInfo()
        {
            List<VoziloView> voziloInfo = new List<VoziloView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Vozilo> vozilo = from v in session.Query<Vozilo>() select v;

                foreach (Vozilo v in vozilo)
                {
                    voziloInfo.Add(new VoziloView(v.ID, v.RegBroj, v.Marka, v.Tip));
                }

            }
            catch (Exception)
            {
                return "Neuspesno vracena sva vozila!";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return voziloInfo;
        }

        public async static Task<Result<VoziloView, string>> GetVoziloAsync(int voziloID)
        {
            VoziloView vp = new VoziloView();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vozilo v = await session.LoadAsync<Vozilo>(voziloID);

                vp = new VoziloView(v.ID, v.RegBroj, v.Marka, v.Tip);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti vozilo.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return vp;
        }

        public async static Task<Result<bool, string>> DodajVoziloAsync(string Regbr, string Marka, char Tip)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                if (Tip != 'A' && Tip != 'B' && Tip != 'C')
                {
                    return "Niste uneli valdini tip vozila (Unesite A B ili C).";
                }

                Vozilo novoV = new Vozilo();

                novoV.RegBroj = Regbr;
                novoV.Marka = Marka;
                novoV.Tip = Tip;

                await session.SaveOrUpdateAsync(novoV);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati vozilo.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }
        public async static Task<Result<VoziloView, string>> AzurirajVoziloAsync(VoziloView vp) 
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vozilo v = await session.LoadAsync<Vozilo>(vp.ID);

                if (vp.Tip != 'A' && vp.Tip != 'B' && vp.Tip != 'C')
                {
                    return "Niste uneli valdini tip vozila (Unesite A B ili C).";
                }

                v.RegBroj = vp.RegBroj;
                v.Marka = vp.Marka;
                v.Tip = vp.Tip;

                await session.SaveOrUpdateAsync(v);
                await session.FlushAsync();


            }
            catch (Exception)
            {
                return "Nemoguće ažurirati vozilo.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return vp;
        }

        public async static Task<Result<bool, string>> ObrisiVoziloAsync(int idVozila)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo v = await session.LoadAsync<Vozilo>(idVozila);
                if (v == null)
                    return false;

                if(v.ParkingMesto != null)
                {
                    Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(v.ParkingMesto.ID);
                    pm.Status = 'S';
                    pm.Karta = null;
                    await session.SaveOrUpdateAsync(pm);
                }

                await session.DeleteAsync(v);
                await session.FlushAsync();

            }
            catch (Exception)
            {
                return "Nemoguće obrisati vozilo.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }     

        #endregion

        #region Parking Mesto

        public static Result<List<ParkingView>, string> GetParkingMestaInfo()
        {
            ISession? session = null;
            List<ParkingView> parkingInfos = new List<ParkingView>();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Parking_Mesto> pMesta = from p in session.Query<Parking_Mesto>() select p;

                foreach(Parking_Mesto pm in pMesta)
                {
                    parkingInfos.Add(new ParkingView(pm.ID, pm.Sprat, pm.Kategorija, pm.Status));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti parking mesta.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return parkingInfos;
        }

        public async static Task<Result<ParkingView, string>> GetParkingMestoPregledAsync(int pmId)
        {
            ISession? session = null;
            ParkingView parkingInfo = new ParkingView();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Parking_Mesto pm =await  session.LoadAsync<Parking_Mesto>(pmId);

                parkingInfo = new ParkingView(pm.ID, pm.Sprat, pm.Kategorija, pm.Status);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti parking mesto.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return parkingInfo;
        }

        public async static Task<Result<bool, string>> DodajParkingMestoAsync(int sprat, string kategorija)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Parking_Mesto novoPm = new Parking_Mesto();

                novoPm.Status = 'S';
                novoPm.Sprat = sprat;
                novoPm.Kategorija = kategorija;

                await session.SaveOrUpdateAsync(novoPm);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati parking mesto.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        public async static Task<Result<bool, string>> AzurirajParkingMestoAsync(int pmId, string kategorija)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pmId);

                if (pm== null)
                {
                    return false;
                }

                pm.Kategorija = kategorija;

                await session.SaveOrUpdateAsync(pm);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće ažurirati parking mesto.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;

        }
        
        public async static Task<Result<bool, string>> ObrisiParkingMestoAsync(int pmId)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Parking_Mesto pm = await session.LoadAsync<Parking_Mesto>(pmId);
                if (pm == null) return false;

                if (pm.Vozilo != null)
                {
                    Vozilo v = await session.LoadAsync<Vozilo>(pm.Vozilo.ID);
                    v.ParkingMesto = null;
                    await session.SaveOrUpdateAsync(v);
                }

                await session.DeleteAsync(pm);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće obrisati parking mesto.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

       
        public static Result<List<ParkingView>, string> GetSlobodnaParkingMestaInfo()
        {
            ISession? session = null;

            List<ParkingView> slobodnaInfos = new List<ParkingView>();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Parking_Mesto> slobodnaPM = from s in session.Query<Parking_Mesto>()
                                                        where s.Status == 'S'
                                                        select s;

                foreach(Parking_Mesto p in slobodnaPM)
                {
                    slobodnaInfos.Add(new ParkingView(p.ID, p.Sprat, p.Kategorija, p.Status));
                }
            }
            catch (Exception)
            {
                return "Nemoguce vratiti slobodna parking mesta.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return slobodnaInfos;
        }


        #endregion

        #region Operater
        public static  Result<List<OperaterView>, string> GetPregledTrenutniOperater() 
        {
            List<OperaterView> op = new List<OperaterView>();
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<int> smeneIds = from s in session.Query<Smena>()
                                           where s.VremeOd <= DateTime.Now && s.VremeDo > DateTime.Now
                                           select s.ID;

                IEnumerable<int> opIds = (from r in session.Query<Radi_U>()
                                         where smeneIds.Contains(r.Smena.ID)
                                         select r.Operater.ID).Distinct();

                foreach (var r in opIds)
                {
                    Operater operater =  (from oper in session.Query<Operater>()
                                              where r == oper.ID
                                              select oper).FirstOrDefault();

                    op.Add(new OperaterView(operater.ID, operater.JMBG, operater.LicnoIme, operater.Prezime, operater.DatumRodjenja, operater.DatumZaposlenja));
                }
            }
            catch (Exception)
            {
                return "Nemoguce vratiti trenutne operatere.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return op;
        }
        public static Result<List<OperaterView>, string> GetOperateriInfo()
        {
            List<OperaterView> operaterInfo = new List<OperaterView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Operater> operater = from o in session.Query<Operater>() select o;

                foreach (Operater o in operater)
                {
                    operaterInfo.Add(new OperaterView(o.ID, o.JMBG, o.LicnoIme, o.Prezime, o.DatumRodjenja,o.DatumZaposlenja));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti operatere.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return operaterInfo;
        }

        public async static Task<Result<OperaterView, string>> GetOperaterAsync(int opId) 
        {
            OperaterView operater = new OperaterView();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater op = await session.LoadAsync<Operater>(opId);

                operater = new OperaterView(op.ID,op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja);
            }
            catch (Exception ex)
            {
                return "Nemoguce vratiti operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return operater;
        }

        public async static Task<Result<List<OperaterView>, string>> GetSlobodniOperateriAsync(int smenaId)
        {
            List<OperaterView> operateri = new List<OperaterView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                var zaposleniOperateriIds =await session.Query<Radi_U>()
                                                   .Where(ro => ro.Smena.ID == smenaId)
                                                   .Select(ro => ro.Operater.ID)
                                                   .ToListAsync();
          
                var slobodniOperateri = await session.Query<Operater>()
                                               .Where(op => !zaposleniOperateriIds.Contains(op.ID))
                                               .ToListAsync();
      
                foreach (var op in slobodniOperateri)
                {
                    operateri.Add(new OperaterView(op.ID, op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja));
                }
            }
            catch (Exception )
            {
                return "Nemoguce vratiti slobodne operatere.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return operateri;
        }

        public async static Task<Result<List<OperaterView>, string>> GetOperateriUSmeniAsync(int smenaId)
        {
            List<OperaterView> operateri = new List<OperaterView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<int> ids = from ro in session.Query<Radi_U>()
                                            where ro.Smena.ID == smenaId
                                            select ro.Operater.ID;

                foreach (int i in ids)
                {                 
                    Operater op = await session.LoadAsync<Operater>(i);
                    operateri.Add(new OperaterView(op.ID, op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti operatere u smeni.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return operateri;
        }


        public async static Task<Result<bool, string>> DodajOperateraAsync(OperaterView osoba)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater op = new Operater();

                op.JMBG = osoba.JMBG;
                op.LicnoIme = osoba.LicnoIme;
                op.Prezime = osoba.Prezime;
                op.DatumRodjenja = osoba.DatumRodjenja;
                op.DatumZaposlenja = DateTime.Now;

                await session.SaveOrUpdateAsync(op);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return true;
        }

        public async static Task<Result<OperaterView, string>> AzurirajOperateraAsync(OperaterView operater)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater op = await (from o in session.Query<Operater>()
                              where operater.ID == o.ID
                              select o).FirstOrDefaultAsync();

                op.LicnoIme = operater.LicnoIme;
                op.Prezime = operater.Prezime;
                op.DatumRodjenja = operater.DatumRodjenja;
                op.DatumZaposlenja = operater.DatumZaposlenja;

                await session.SaveOrUpdateAsync(op);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće ažurirati operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return operater;
        }

        public async static Task<Result<bool, string>> ObrisiOperateraAsync(int opId)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater operater = await session.LoadAsync<Operater>(opId);


                await session.DeleteAsync(operater);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće obrisati operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        #endregion

        #region Vlasnik

        public static Result<List<VlasnikView>, string> GetVlasnikInfo()
        {
            List<VlasnikView> vlasnikInfo = new List<VlasnikView>();

            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Vlasnik> vlasnik = from v in session.Query<Vlasnik>() select v;

                foreach (Vlasnik v in vlasnik)
                {
                    vlasnikInfo.Add(new VlasnikView(v.ID, v.JMBG, v.LicnoIme, v.Prezime, v.DatumRodjenja));
                }

            }
            catch (Exception)
            {
                return "Nemoguce vratiti vlasnike.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return vlasnikInfo;
        }

        public async static Task<Result<VlasnikView, string>> GetVlasnikPregledAsync(int vlasnikID)
        {
            VlasnikView vp = new VlasnikView();

            ISession? session = null;
            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vlasnik v = await session.LoadAsync<Vlasnik>(vlasnikID);

                vp = new VlasnikView(v.ID, v.JMBG, v.LicnoIme, v.Prezime, v.DatumRodjenja);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti vlasnika.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return vp;
        }

        public async static Task<Result<VlasnikView, string>> AzurirajVlasnikaAsync(VlasnikView vp)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vlasnik v = await session.LoadAsync<Vlasnik>(vp.ID);


                v.LicnoIme = vp.LicnoIme;
                v.Prezime = vp.Prezime;
                v.DatumRodjenja = vp.DatumRodjenja;

                await session.SaveOrUpdateAsync(v);
                await session.FlushAsync();
              
            }
            catch (Exception)
            {
                return "Nemoguće ažurirati vlasnika.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return vp;
        }

        public async static Task<Result<bool, string>> ObrisiVlasnikaAsync(int idVlasnika)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vlasnik v =await session.LoadAsync<Vlasnik>(idVlasnika);
                if (v == null)
                    return false;

                await session.DeleteAsync(v);
                await session.FlushAsync();

            }
            catch (Exception)
            {
                return "Nemoguće obrisati vlasnika.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        public async static Task<Result<bool, string>> DodajVlasnikaAsync(string JMBG, string Ime , string Prezime , DateTime Datumrodj, int voziloID)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Vozilo v = await session.LoadAsync<Vozilo>(voziloID);

                Vlasnik noviVl = new Vlasnik();

                noviVl.JMBG = JMBG;
                noviVl.LicnoIme = Ime;
                noviVl.Prezime = Prezime;
                noviVl.DatumRodjenja = Datumrodj;
                noviVl.Vozila.Add(v);
                v.Vlasnik = noviVl;

                await session.SaveOrUpdateAsync(v);
                await session.SaveOrUpdateAsync(noviVl);
                await session.FlushAsync();
            }
            catch (Exception ex)
            {
                return "Nemoguće dodati vlasnika.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }


        #endregion

        #region Smena/Kontrolor

        public async static Task<Result<List<KontrolorView>, string>> GetKontroloriInfoAsync()
        {
            ISession? session = null;
            HashSet<KontrolorView> kontrolori = new HashSet<KontrolorView>();
            
            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<int> kontroloriId = (from s in session.Query<Smena>()
                                                select s.Kontrolor.ID).Distinct();

                foreach(int f in kontroloriId)
                {
                    Smena s = await (from sm in session.Query<Smena>()
                                  where sm.Kontrolor.ID == f
                                  select sm).FirstOrDefaultAsync();
                    kontrolori.Add(new KontrolorView(s.Kontrolor.ID, s.Kontrolor.LicnoIme, s.Kontrolor.Prezime, s.DatumOd, s.DatumDo));
                }
            }
            catch (Exception)
            {
                return "Nemoguce vratiti kontrolere.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return kontrolori.ToList();
        }

        public async static Task<Result<KontrolorView, string>> GetSmenaKontrolorAsync(int idSmene)
        {
            ISession? session = null;
            KontrolorView kontrolor = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Smena s = await session.LoadAsync<Smena>(idSmene);

                Operater op = await session.LoadAsync<Operater>(s.Kontrolor.ID);

                kontrolor = new KontrolorView(op.ID, op.LicnoIme, op.Prezime, s.DatumOd, s.DatumDo);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti kontrolora smene.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return kontrolor;
        }

        public static Result<List<SmenaView>, string> GetSmeneInfo()
        {
            ISession? session = null;
            List<SmenaView> smene = new List<SmenaView>();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                IEnumerable<Smena> listaSmena = from s in session.Query<Smena>()
                                                select s;

                foreach (Smena s in listaSmena)
                {
                    smene.Add(new SmenaView(s.ID, s.VremeOd, s.VremeDo));
                }
            }
            catch (Exception)
            {
                return "Nemoguce vratiti smene.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return smene;
        }

        public async static Task<Result<SmenaView, string>> GetSmenaAsync(int idSmene)
        {
            ISession? session = null;
            SmenaView smena = new SmenaView();

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Smena sm = await session.LoadAsync<Smena>(idSmene);

                smena = new SmenaView(sm.ID, sm.VremeOd, sm.VremeDo);
            }
            catch (Exception)
            {
                return "Nemoguce vratiti smenu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return smena;
        }

        public async static Task<Result<bool, string>> DodajSmenuAsync(SmenaBasicView sb)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }
                Smena s = new Smena();

                Operater op = await session.LoadAsync<Operater>(sb.IdKontrolora);


                s.VremeOd = sb.VremeOd;
                s.VremeDo = sb.VremeDo;
                s.Kontrolor = op;
                s.DatumOd = sb.DatumOd;
                s.DatumDo = sb.DatumDo;

                await session.SaveOrUpdateAsync(s);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće dodati smenu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return true;
        }

        public async static Task<Result<SmenaBasicView, string>> AzurirajSmenuAsync(SmenaBasicView sb) 
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Operater o = await session.LoadAsync<Operater>(sb.IdKontrolora);

                Smena smena = await session.LoadAsync<Smena>(sb.IdSmene);

                smena.VremeOd = sb.VremeOd;
                smena.VremeDo = sb.VremeDo;
                smena.DatumOd = sb.DatumOd;
                smena.DatumDo = sb.DatumDo;
                smena.Kontrolor = o;

                await session.SaveOrUpdateAsync(smena);
                await session.FlushAsync();

            }
            catch (Exception ex)
            {
                return "Nemoguće ažurirati smenu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return sb;
        }

        public async static Task<Result<bool, string>> ObrisiSmenuAsync(int idSmene)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Smena s = await session.LoadAsync<Smena>(idSmene);


                await session.DeleteAsync(s);
                await session.FlushAsync();

            }
            catch (Exception ex)
            {
                return "Nemoguće obrisati smenu.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        #endregion

        #region Radi_U

        public async static Task<Result<bool, string>> ZaposliOperateraAsync(int idSmene, int idOperatera)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Smena s = await session.LoadAsync<Smena>(idSmene);
                Operater op = await session.LoadAsync<Operater>(idOperatera);

                Radi_U radniOdnos = new Radi_U();

                radniOdnos.Smena = s;
                radniOdnos.Operater = op;

                await session.SaveOrUpdateAsync(radniOdnos);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće zaposliti operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }
            return true;
        }

        public async static Task<Result<bool, string>> OtpustiOperateraAsync(int idSmene, int idOperatera)
        {
            ISession? session = null;

            try
            {
                session = DataLayer.GetSession();

                if (!(session?.IsConnected ?? false))
                {
                    return "Nemoguće otvoriti sesiju.";
                }

                Radi_U radniOdnos =await (from s in session.Query<Radi_U>()
                                    where s.Operater.ID == idOperatera &&
                                    s.Smena.ID == idSmene
                                    select s).FirstOrDefaultAsync();

                await session.DeleteAsync(radniOdnos);
                await session.FlushAsync();
            }
            catch (Exception)
            {
                return "Nemoguće otpustiti operatera.";
            }
            finally
            {
                session?.Close();
                session?.Dispose();
            }

            return true;
        }

        #endregion
    }
}
