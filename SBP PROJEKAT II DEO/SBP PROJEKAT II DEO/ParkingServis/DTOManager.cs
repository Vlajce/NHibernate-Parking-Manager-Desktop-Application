using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ParkingServis.Entiteti;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using FluentNHibernate.Conventions;

namespace ParkingServis
{
    public class DTOManager
    {

        #region Pretplatna Karta
        public static List<PretplatnaPregled> GetPretplatneKarteInfo()
        {
            List<PretplatnaPregled> pretplatneInfo = new List<PretplatnaPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<PretplatnaKarta> pretplatne = from pr in session.Query<PretplatnaKarta>() select pr;

                foreach (PretplatnaKarta pk in pretplatne)
                {
                    pretplatneInfo.Add(new PretplatnaPregled(pk.ID, pk.DatumOd, pk.DatumDo));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return pretplatneInfo;
        }

        public static PretplatnaKartaBasic GetPretplatnaPregled(int kartaId)
        {
            PretplatnaKartaBasic pkb = new PretplatnaKartaBasic();

            ISession session = null;
            try
            {
                session = DataLayer.GetSession();

                PretplatnaKarta pk = session.Load<PretplatnaKarta>(kartaId);

                pkb = new PretplatnaKartaBasic(pk.ID, pk.DatumOd, pk.DatumDo, pk.Operater.ID, pk.ParkingMesto.ID, pk.Vlasnik.JMBG);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return pkb;
        }

        public static void DodajPretplatnuKartu(PretplatnaKartaBasic pkb)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = session.Load<Operater>(pkb.IdOperatera);

                Parking_Mesto pm = session.Load<Parking_Mesto>(pkb.IdParkingMesta);

                Vlasnik vl = (from v in session.Query<Vlasnik>()
                                          where v.JMBG == pkb.VlasnikJMBG
                                          select v).FirstOrDefault();


                PretplatnaKarta pk = new PretplatnaKarta();
                pk.DatumOd = pkb.DatumOd;
                pk.DatumDo = pkb.DatumDo;
                pk.Operater = op;
                pk.ParkingMesto = pm;
                pk.Vlasnik = vl;

                session.SaveOrUpdate(pk);
                session.Flush();

                pm.Status = 'Z';
                pm.Karta = pk;
                session.Update(pm);
                session.Flush();
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static void AzurirajPretplatnuKartu(PretplatnaKartaBasic pkb, int pmId)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = session.Load<Operater>(pkb.IdOperatera);

                Parking_Mesto staroPM = session.Load<Parking_Mesto>(pkb.IdParkingMesta);
                Parking_Mesto novoPM = session.Load<Parking_Mesto>(pmId);

                PretplatnaKarta pk = session.Load<PretplatnaKarta>(pkb.IdKarte);

                pk.DatumOd = pkb.DatumOd;
                pk.DatumDo = pkb.DatumDo;
                pk.ParkingMesto = novoPM;
                pk.Operater = op;

                session.SaveOrUpdate(pk);
                session.Flush();

                if (staroPM.ID != novoPM.ID)
                {
                    staroPM.Status = 'S';
                    staroPM.Karta = null;
                    session.SaveOrUpdate(staroPM);
                    session.Flush();
                }

                novoPM.Status = 'Z';
                novoPM.Karta = pk;
                session.SaveOrUpdate(novoPM);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static bool ObrisiPretplatnuKartu(int idKarte)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                PretplatnaKarta pk = session.Load<PretplatnaKarta>(idKarte);
                if (pk == null)
                    return false;

                Parking_Mesto pm = session.Load<Parking_Mesto>(pk.ParkingMesto.ID);

                pm.Status = 'S';
                pm.Karta = null;
                session.SaveOrUpdate(pm);
                session.Flush();

                session.Delete(pk);
                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return true;
        }

        public static OperaterPregled GetPregledOperaterKarta(int idKarte) //operater koji je izdao kartu
        {
            ISession session = null;
            OperaterPregled op = null;

            try
            {
                session = DataLayer.GetSession();

                Karta karta = session.Load<Karta>(idKarte);

                IEnumerable<Operater> operater = from o in session.Query<Operater>()
                                                 where o.ProdajneKarte.Contains(karta)
                                                 select o;
                Operater oper = operater.FirstOrDefault();
                if (oper == null)
                    return null;

                op = new OperaterPregled(oper.ID, oper.JMBG, oper.LicnoIme, oper.Prezime, oper.DatumRodjenja, oper.DatumZaposlenja);

                session.Close();
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }
            return op;
        }

        public static ParkingPregled GetKartePregledParkingMesto(int idKPU)
        {
            ParkingPregled pp = new ParkingPregled();
            try
            {
                ISession s = DataLayer.GetSession();

                Karta pk = s.Load<Karta>(idKPU);
                Parking_Mesto pm = s.Load<Parking_Mesto>(pk.ParkingMesto.ID);

                pp = new ParkingPregled(pm.ID, pm.Sprat, pm.Kategorija, pm.Status);

                s.Close();

            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }

            return pp;
        }

        public static VlasnikPregled GetPregledVlasnikKarta(int idKarte)
        {
            ISession session = null;
            VlasnikPregled vp = null;

            try
            {
                session = DataLayer.GetSession();

                PretplatnaKarta karta = session.Load<PretplatnaKarta>(idKarte);
                Vlasnik vlasnik = session.Load<Vlasnik>(karta.Vlasnik.ID);

                if (vlasnik == null)
                    return null;

                vp = new VlasnikPregled(vlasnik.ID, vlasnik.JMBG, vlasnik.LicnoIme, vlasnik.Prezime, vlasnik.DatumRodjenja);

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vp;
        }

        #endregion

        #region Pojedinacna Karta
        public static List<PojedinacnaPregled> GetPojedinacneKarteInfo()
        {
            List<PojedinacnaPregled> pojedinacneInfo = new List<PojedinacnaPregled>();
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<PojedinacnaKarta> pojedinacne = from pr in session.Query<PojedinacnaKarta>() select pr;

                foreach (PojedinacnaKarta pk in pojedinacne)
                {
                    pojedinacneInfo.Add(new PojedinacnaPregled(pk.ID, pk.VremeUlaska, pk.VremeIzlaska));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return pojedinacneInfo;
        }

        public static PojedinacnaKartaBasic GetPojedinacnaPregled(int kartaId)
        {
            PojedinacnaKartaBasic pkb = new PojedinacnaKartaBasic();

            ISession session = null;
            try
            {
                session = DataLayer.GetSession();

                PojedinacnaKarta pk = session.Load<PojedinacnaKarta>(kartaId);

                pkb = new PojedinacnaKartaBasic(pk.ID, pk.VremeUlaska, pk.VremeIzlaska, pk.Operater.ID, pk.ParkingMesto.ID, pk.Vozilo.ID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return pkb;
        }


        public static bool DodajPojedinacnuKartu(PojedinacnaKartaBasic pkb)
        {
            ISession session = null;
            try
            {
                session = DataLayer.GetSession();

                Operater o = session.Load<Operater>(pkb.IdOperatera);
                Parking_Mesto pm = session.Load<Parking_Mesto>(pkb.IdParkingMesta);
                Vozilo v = session.Load<Vozilo>(pkb.IdVozila);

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

                session.SaveOrUpdate(pk);
                session.Flush();

                pm.Status = 'Z';
                pm.Karta = pk;
                session.SaveOrUpdate(pm);
                session.Flush();

                //ovo je dodato!
                v.ParkingMesto = pm;
                v.PojedinacnaKarta = pk;
                session.SaveOrUpdate(v);
                session.Flush();
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        public static void AzurirajPojedinacnuKartu(PojedinacnaKartaBasic pkb, int pmId)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = session.Load<Operater>(pkb.IdOperatera);

                Parking_Mesto staroPM = session.Load<Parking_Mesto>(pkb.IdParkingMesta);
                Parking_Mesto novoPM = session.Load<Parking_Mesto>(pmId);

                Vozilo v = session.Load<Vozilo>(pkb.IdVozila);

                PojedinacnaKarta pk = session.Load<PojedinacnaKarta>(pkb.IdKarte);

                pk.VremeUlaska = pkb.VremeUlaska;
                pk.VremeIzlaska = pkb.VremeIzlaska;
                pk.ParkingMesto = novoPM;
                pk.Operater = op;

                session.SaveOrUpdate(pk);
                session.Flush();

                if (staroPM.ID != novoPM.ID)
                {
                    staroPM.Status = 'S';
                    staroPM.Karta = null;
                    session.SaveOrUpdate(staroPM);
                    session.Flush();
                }

                novoPM.Status = 'Z';
                novoPM.Karta = pk;
                session.SaveOrUpdate(novoPM);
                session.Flush();

                v.ParkingMesto = novoPM;
                session.SaveOrUpdate(v);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static bool ObrisiPojedinacnuKartu(int idKarte)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                PojedinacnaKarta pk = session.Load<PojedinacnaKarta>(idKarte);
                if (pk == null)
                    return false;

                Parking_Mesto pm = session.Load<Parking_Mesto>(pk.ParkingMesto.ID);
                Vozilo v = session.Load<Vozilo>(pk.Vozilo.ID);

                session.Delete(pk);

                v.ParkingMesto = null;
                session.SaveOrUpdate(v);

                pm.Status = 'S';
                pm.Karta = null;
                session.SaveOrUpdate(pm);

                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return true;
        }

        public static VoziloPregled GetPregledVoziloKarta(int idKarte)
        {
            ISession session = null;
            VoziloPregled vp = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo vozilo = (from v in session.Query<Vozilo>()
                                where v.PojedinacnaKarta.ID == idKarte
                                select v).FirstOrDefault();

                if (vozilo == null)
                    return null;

                vp = new VoziloPregled(vozilo.ID, vozilo.RegBroj, vozilo.Marka, vozilo.Tip);

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vp;
        }

        #endregion

        #region Vozilo
        public static List<VoziloPregled> GetVozilaInfo()
        {
            List<VoziloPregled> voziloInfo = new List<VoziloPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Vozilo> vozilo = from v in session.Query<Vozilo>() select v;

                foreach (Vozilo v in vozilo)
                {
                    voziloInfo.Add(new VoziloPregled(v.ID, v.RegBroj, v.Marka, v.Tip));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return voziloInfo;
        }

        public static VoziloPregled GetVoziloPregled(int voziloID)
        {
            VoziloPregled vp = new VoziloPregled();

            ISession session = null;
            try
            {
                session = DataLayer.GetSession();

                Vozilo v = session.Load<Vozilo>(voziloID);

                vp = new VoziloPregled(v.ID, v.RegBroj, v.Marka, v.Tip);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return vp;
        }

        public static bool DodajVozilo(string Regbr, string Marka, char Tip)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo novoV = new Vozilo();

                novoV.RegBroj = Regbr;
                novoV.Marka = Marka;
                novoV.Tip = Tip;

                session.SaveOrUpdate(novoV);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }
        public static bool AzurirajVozilo(VoziloPregled vp) 
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo v = session.Load<Vozilo>(vp.ID);

                if (v == null)
                    return false;


                v.RegBroj = vp.RegBroj;
                v.Marka = vp.Marka;
                v.Tip = vp.Tip;

                session.SaveOrUpdate(v);
                session.Flush();

                session.Close();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return false;
        }

        public static bool ObrisiVozilo(int idVozila)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo v = session.Load<Vozilo>(idVozila);
                if (v == null)
                    return false;

                if(v.ParkingMesto != null)
                {
                    Parking_Mesto pm = session.Load<Parking_Mesto>(v.ParkingMesto.ID);
                    pm.Status = 'S';
                    pm.Karta = null;
                    session.SaveOrUpdate(pm);
                }

                session.Delete(v);
                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return true;
        }

        public static List<VoziloPregled> GetVlasnikovaVozila(int idVlasnik)
        {
            List<VoziloPregled> vp = new List<VoziloPregled>();
            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Vozilo> vozilo = from v in s.Query<Vozilo>()
                                             where v.Vlasnik.ID == idVlasnik
                                             select v;

                foreach (var vo in vozilo)
                {
                    vp.Add(new VoziloPregled(vo.ID, vo.RegBroj, vo.Marka, vo.Tip));
                }


                s.Close();

            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }

            return vp;
        }

        public static bool VoziloProvera(int vID)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Vozilo v = s.Load<Vozilo>(vID);
                if (v == null)
                    return false;

                s.Close();
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }

            return true;
        }

        public static VlasnikPregled GetPregledVlasnikVozilo(int idVozila)
        {
            ISession session = null;
            VlasnikPregled vp = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo vozilo = session.Load<Vozilo>(idVozila);
                if (vozilo.Vlasnik == null)
                {
                    return null;
                }
                Vlasnik vlasnik = session.Load<Vlasnik>(vozilo.Vlasnik.ID);

                vp = new VlasnikPregled(vlasnik.ID, vlasnik.JMBG, vlasnik.LicnoIme, vlasnik.Prezime, vlasnik.DatumRodjenja);

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vp;
        }

        public static List<VoziloPregled> GetVozilaBezVlasnika()
        {
            ISession session = null;
            List<VoziloPregled> vozila = new List<VoziloPregled>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Vozilo> voz = from v in session.Query<Vozilo>()
                                              where v.Vlasnik == null &&
                                              v.ParkingMesto == null
                                              select v;
                foreach (Vozilo v in voz)
                {
                    vozila.Add(new VoziloPregled(v.ID, v.RegBroj, v.Marka, v.Tip));
                }
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }
            finally
            {
                session.Close();
            }
            return vozila;
        }


        #endregion

        #region Parking Mesto

        public static List<ParkingPregled> GetParkingMestaInfo()
        {
            ISession session = null;
            List<ParkingPregled> parkingInfos = new List<ParkingPregled>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Parking_Mesto> pMesta = from p in session.Query<Parking_Mesto>() select p;

                foreach(Parking_Mesto pm in pMesta)
                {
                    parkingInfos.Add(new ParkingPregled(pm.ID, pm.Sprat, pm.Kategorija, pm.Status));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return parkingInfos;
        }

        public static ParkingPregled GetParkingMestoPregled(int pmId)
        {
            ISession session = null;
            ParkingPregled parkingInfo = new ParkingPregled();

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto pm = session.Load<Parking_Mesto>(pmId);

                parkingInfo = new ParkingPregled(pm.ID, pm.Sprat, pm.Kategorija, pm.Status);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return parkingInfo;
        }

        public static bool DodajParkingMesto(int sprat, string kategorija)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto novoPm = new Parking_Mesto();

                novoPm.Status = 'S';
                novoPm.Sprat = sprat;
                novoPm.Kategorija = kategorija;

                session.SaveOrUpdate(novoPm);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        public static bool AzurirajParkingMesto(int pmId, string kategorija)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto pm = session.Load<Parking_Mesto>(pmId);
                if (pm == null)
                    return false;

                pm.Kategorija = kategorija;

                session.SaveOrUpdate(pm);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;

        }
        
        public static bool ObrisiParkingMesto(int pmId)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto pm = session.Load<Parking_Mesto>(pmId);
                if (pm == null) return false;

                if (pm.Vozilo != null)
                {
                    Vozilo v = session.Load<Vozilo>(pm.Vozilo.ID);
                    v.ParkingMesto = null;
                    session.SaveOrUpdate(v);
                }

                session.Delete(pm);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        public static List<int> GetSpratovi()
        {
            ISession session = null;
            List<int> spratovi = new List<int>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<int> spr = (from parking in session.Query<Parking_Mesto>()
                                           select parking.Sprat).Distinct();
                foreach(int s in spr)
                {
                    spratovi.Add(s);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return spratovi;
        }

        public static List<String> GetKategorije()
        {
            ISession session = null;
            List<String> kategorije = new List<String>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<String> kat = (from parking in session.Query<Parking_Mesto>()
                                           select parking.Kategorija).Distinct();
                foreach (String s in kat)
                    kategorije.Add(s);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return kategorije;
        }

        public static VoziloPregled GetParkingPregledVozilo(int pmId)
        {
            ISession session = null;
            VoziloPregled vozilo = new VoziloPregled();

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto pm = session.Load<Parking_Mesto>(pmId);
                Vozilo voz = (from v in session.Query<Vozilo>()
                             where v.ID == pm.Vozilo.ID
                             select v).FirstOrDefault();

                vozilo = new VoziloPregled(voz.ID, voz.RegBroj, voz.Marka, voz.Tip);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return vozilo;
        }

        public static KartaPregled GetParkingPregledKarta(int pmId)
        {
            ISession session = null;
            KartaPregled kp = new KartaPregled();

            try
            {
                session = DataLayer.GetSession();

                Parking_Mesto pm = session.Load<Parking_Mesto>(pmId);

                Karta karta = (from k in session.Query<Karta>()
                               where pm.Karta.ID == k.ID
                               select k).FirstOrDefault();
                if (karta == null) return null;

                kp = new KartaPregled(karta.ID);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return kp;
        }

        public static List<ParkingPregled> GetSlobodnaParkingMestaInfo()
        {
            ISession session = null;
            List<ParkingPregled> slobodnaInfos = new List<ParkingPregled>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Parking_Mesto> slobodnaPM = from s in session.Query<Parking_Mesto>()
                                                        where s.Status == 'S'
                                                        select s;
                if (slobodnaPM == null)
                    return null;

                foreach(Parking_Mesto p in slobodnaPM)
                {
                    slobodnaInfos.Add(new ParkingPregled(p.ID, p.Sprat, p.Kategorija, p.Status));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return slobodnaInfos;
        }

        public static List<ParkingPregled> GetZauzetaParkingMestaInfo()
        {
            ISession session = null;
            List<ParkingPregled> zauzetaInfos = new List<ParkingPregled>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Parking_Mesto> zauzetaPM = from s in session.Query<Parking_Mesto>()
                                                        where s.Status == 'Z'
                                                        select s;
                if (zauzetaPM == null)
                    return null;

                foreach (Parking_Mesto p in zauzetaPM)
                {
                    zauzetaInfos.Add(new ParkingPregled(p.ID, p.Sprat, p.Kategorija, p.Status));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return zauzetaInfos;
        }

        #endregion

        #region Operater
        public static List<OperaterPregled> GetPregledOperater() //za prodaju karata, trenutni u smeni
        {
            List<OperaterPregled> op = new List<OperaterPregled>();
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<int> smeneIds = from s in session.Query<Smena>()
                                           where s.VremeOd <= DateTime.Now && s.VremeDo > DateTime.Now
                                           select s.ID;

                IEnumerable<int> opIds = (from r in session.Query<Radi_U>()
                                         where smeneIds.Contains(r.Smena.ID)
                                         select r.Operater.ID).Distinct();

                foreach (var r in opIds)
                {
                    Operater operater = (from oper in session.Query<Operater>()
                                              where r == oper.ID
                                              select oper).FirstOrDefault();

                    op.Add(new OperaterPregled(operater.ID, operater.JMBG, operater.LicnoIme, operater.Prezime, operater.DatumRodjenja, operater.DatumZaposlenja));
                }
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }
            finally
            {
                session.Close();
            }

            return op;
        }
        public static List<OperaterPregled> GetOperateriInfo()
        {
            List<OperaterPregled> operaterInfo = new List<OperaterPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Operater> operater = from o in session.Query<Operater>() select o;

                foreach (Operater o in operater)
                {
                    operaterInfo.Add(new OperaterPregled(o.ID, o.JMBG, o.LicnoIme, o.Prezime, o.DatumRodjenja,o.DatumZaposlenja));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return operaterInfo;
        }

        public static OperaterBasic GetOperater(int opId) 
        {
            OperaterBasic operater = new OperaterBasic();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = session.Load<Operater>(opId);
                if (op == null)
                    return null;

                operater = new OperaterBasic(op.ID,op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return operater;
        }

        public static List<OperaterPregled> GetSlobodniOperateri(int smenaId)
        {
            List<OperaterPregled> operateri = new List<OperaterPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                var zaposleniOperateriIds = session.Query<Radi_U>()
                                                   .Where(ro => ro.Smena.ID == smenaId)
                                                   .Select(ro => ro.Operater.ID)
                                                   .ToList();
          
                var slobodniOperateri = session.Query<Operater>()
                                               .Where(op => !zaposleniOperateriIds.Contains(op.ID))
                                               .ToList();
      
                foreach (var op in slobodniOperateri)
                {
                    operateri.Add(new OperaterPregled(op.ID, op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return operateri;
        }

        public static List<OperaterPregled> GetOperateriUSmeni(int smenaId)
        {
            List<OperaterPregled> operateri = new List<OperaterPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<int> ids = from ro in session.Query<Radi_U>()
                                            where ro.Smena.ID == smenaId
                                            select ro.Operater.ID;

                foreach (int i in ids)
                {                 
                    Operater op = session.Load<Operater>(i);
                    operateri.Add(new OperaterPregled(op.ID, op.JMBG, op.LicnoIme, op.Prezime, op.DatumRodjenja, op.DatumZaposlenja));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return operateri;
        }


        public static bool OperaterProvera(string jmbg)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = (from o in session.Query<Operater>()
                               where o.JMBG == jmbg
                               select o).FirstOrDefault();

                if(op == null)
                    return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        public static void DodajOperatera(OsobaBasic osoba)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = new Operater();

                op.JMBG = osoba.JMBG;
                op.LicnoIme = osoba.LicnoIme;
                op.Prezime = osoba.Prezime;
                op.DatumRodjenja = osoba.DatumRodjenja;
                op.DatumZaposlenja = DateTime.Now;

                session.SaveOrUpdate(op);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static void AzurirajOperatera(OperaterBasic operater)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater op = (from o in session.Query<Operater>()
                              where operater.ID == o.ID
                              select o).FirstOrDefault();

                op.LicnoIme = operater.LicnoIme;
                op.Prezime = operater.Prezime;
                op.DatumRodjenja = operater.DatumRodjenja;
                op.DatumZaposlenja = operater.DatumZaposlenja;

                session.SaveOrUpdate(op);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static bool ObrisiOperatera(int opId)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater operater = session.Load<Operater>(opId);
                //operater.RadeOperateri.Clear();

                session.Delete(operater);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        #endregion

        #region Vlasnik

        public static List<VlasnikPregled> GetVlasnikInfo()
        {
            List<VlasnikPregled> vlasnikInfo = new List<VlasnikPregled>();

            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Vlasnik> vlasnik = from v in session.Query<Vlasnik>() select v;

                foreach (Vlasnik v in vlasnik)
                {
                    vlasnikInfo.Add(new VlasnikPregled(v.ID, v.JMBG, v.LicnoIme, v.Prezime, v.DatumRodjenja));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return vlasnikInfo;
        }

        public static VlasnikPregled GetVlasnikPregled(int vlasnikID)
        {
            VlasnikPregled vp = new VlasnikPregled();

            ISession session = null;
            try
            {
                session = DataLayer.GetSession();

                Vlasnik v = session.Load<Vlasnik>(vlasnikID);

                vp = new VlasnikPregled(v.ID, v.JMBG, v.LicnoIme, v.Prezime, v.DatumRodjenja);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return vp;
        }

        public static bool VlasnikProvera(string vJmbg)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Vlasnik> vl = from v in s.Query<Vlasnik>()
                                          where v.JMBG == vJmbg
                                          select v;
                Vlasnik vlasnik = vl.FirstOrDefault();
                if (vlasnik == null)
                    return false;

                s.Close();
            }
            catch (Exception ec)
            {
                MessageBox.Show(ec.Message);
            }

            return true;
        }

        public static bool AzurirajVlasnika(VlasnikPregled vp)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vlasnik v = session.Load<Vlasnik>(vp.ID);

                if (v == null)
                    return false;


                v.LicnoIme = vp.LicnoIme;
                v.Prezime = vp.Prezime;

                session.SaveOrUpdate(v);
                session.Flush();



                session.Close();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return false;
        }

        public static bool ObrisiVlasnika(int idVlasnika)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vlasnik v = session.Load<Vlasnik>(idVlasnika);
                if (v == null)
                    return false;

                session.Delete(v);
                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return true;
        }

        public static bool DodajVlasnika(string JMBG, string Ime , string Prezime , DateTime Datumrodj, int voziloID)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo v = session.Load<Vozilo>(voziloID);

                Vlasnik noviVl = new Vlasnik();

                noviVl.JMBG = JMBG;
                noviVl.LicnoIme = Ime;
                noviVl.Prezime = Prezime;
                noviVl.DatumRodjenja = Datumrodj;
                noviVl.Vozila.Add(v);
                v.Vlasnik = noviVl;

                session.SaveOrUpdate(v);
                session.SaveOrUpdate(noviVl);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        public static bool DodajVlasnikuVozilo(int vlasnikID, int voziloID)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Vozilo v = session.Load<Vozilo>(voziloID);
                Vlasnik vl = session.Load<Vlasnik>(vlasnikID);

                v.Vlasnik = vl;
                vl.Vozila.Add(v);

                session.SaveOrUpdate(v);
                session.SaveOrUpdate(vl);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        #endregion

        #region Smena/Kontrolor

        public static List<KontrolorPregled> GetKontroloriInfo()
        {
            ISession session = null;
            HashSet<KontrolorPregled> kontrolori = new HashSet<KontrolorPregled>();
            
            try
            {
                session = DataLayer.GetSession();

                IEnumerable<int> kontroloriId = (from s in session.Query<Smena>()
                                                select s.Kontrolor.ID).Distinct();

                foreach(int f in kontroloriId)
                {
                    Smena s = (from sm in session.Query<Smena>()
                                  where sm.Kontrolor.ID == f
                                  select sm).FirstOrDefault();
                    kontrolori.Add(new KontrolorPregled(s.Kontrolor.ID, s.Kontrolor.LicnoIme, s.Kontrolor.Prezime, s.DatumOd, s.DatumDo));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return kontrolori.ToList();
        }

        public static KontrolorPregled GetSmenaKontrolor(int idSmene)
        {
            ISession session = null;
            KontrolorPregled kontrolor = null;

            try
            {
                session = DataLayer.GetSession();

                Smena s = session.Load<Smena>(idSmene);

                Operater op = session.Load<Operater>(s.Kontrolor.ID);

                kontrolor = new KontrolorPregled(op.ID, op.LicnoIme, op.Prezime, s.DatumOd, s.DatumDo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return kontrolor;
        }

        public static List<SmenaPregled> GetSmeneInfo()
        {
            ISession session = null;
            List<SmenaPregled> smene = new List<SmenaPregled>();

            try
            {
                session = DataLayer.GetSession();

                IEnumerable<Smena> listaSmena = from s in session.Query<Smena>()
                                                select s;

                foreach (Smena s in listaSmena)
                {
                    smene.Add(new SmenaPregled(s.ID, s.VremeOd, s.VremeDo));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return smene;
        }

        public static SmenaBasic GetSmena(int idSmene)
        {
            ISession session = null;
            SmenaBasic smena = new SmenaBasic();

            try
            {
                session = DataLayer.GetSession();

                Smena sm = session.Load<Smena>(idSmene);

                smena = new SmenaBasic(sm.ID, sm.VremeOd, sm.VremeDo, sm.Kontrolor.ID, sm.DatumOd, sm.DatumDo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return smena;
        }

        public static void DodajSmenu(SmenaBasic sb) //dodavanje smene I kontrolora
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();
                Smena s = new Smena();

                Operater op = session.Load<Operater>(sb.IdKontrolora);


                s.VremeOd = sb.VremeOd;
                s.VremeDo = sb.VremeOd;
                s.Kontrolor = op;
                s.DatumOd = sb.DatumOd;
                s.DatumDo = sb.DatumDo;

                session.SaveOrUpdate(s);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static void AzurirajSmenu(SmenaBasic sb) 
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Operater o = session.Load<Operater>(sb.IdKontrolora);

                Smena smena = session.Load<Smena>(sb.IdSmene);

                smena.VremeOd = sb.VremeOd;
                smena.VremeDo = sb.VremeDo;
                smena.DatumOd = sb.DatumOd;
                smena.DatumDo = sb.DatumDo;
                smena.Kontrolor = o;

                session.SaveOrUpdate(smena);
                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static bool ObrisiSmenu(int idSmene)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Smena s = session.Load<Smena>(idSmene);
                //s.RadeUSmeni.Clear();

                session.Delete(s);
                session.Flush();

                session.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return true;
        }

        #endregion

        #region Radi_U

        public static void ZaposliOperatera(int idSmene, int idOperatera)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Smena s = session.Load<Smena>(idSmene);
                Operater op = session.Load<Operater>(idOperatera);

                Radi_U radniOdnos = new Radi_U();

                radniOdnos.Smena = s;
                radniOdnos.Operater = op;

                session.SaveOrUpdate(radniOdnos);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }
        }

        public static bool OtpustiOperatera(int idSmene, int idOperatera)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                Radi_U radniOdnos = (from s in session.Query<Radi_U>()
                                    where s.Operater.ID == idOperatera &&
                                    s.Smena.ID == idSmene
                                    select s).FirstOrDefault();

                session.Delete(radniOdnos);
                session.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session.Close();
            }

            return true;
        }

        #endregion
    }
}
