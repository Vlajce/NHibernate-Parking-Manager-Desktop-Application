using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NHibernate;
using ParkingServis.Entiteti;
using ParkingServis.Mapiranja;

namespace ParkingServis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private async void cmdUcitavanjeOsobe_Click_1(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Osoba o = await session.LoadAsync<Osoba>(2);
                    MessageBox.Show($"Prodavnica sa ID: 61 \"{o.LicnoIme}\" je pronađena.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void Dodaj_Osobu_Click(object sender, EventArgs e)
        {
            {
                ISession session = null;

                try
                {
                    session = DataLayer.GetSession();

                    if (session != null)
                    {
                        //Osoba o = new Osoba()
                        //{
                        //    JMBG = "1122334455667",
                        //    TipOsobe = "OPERATER",
                        //    LicnoIme = "Aleksa",
                        //    Prezime = "Stankovic",
                        //    DatumRodjenja = new DateTime(1989, 5, 19),
                        //    DatumZaposlenja = DateTime.Now,
                        //};

                        //await session.SaveAsync(p);
                        //await session.SaveOrUpdateAsync(o);
                        await session.FlushAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    session?.Close();
                }
            }
        }

        private async void cmdUcitavanjeSmene_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Smena smena = await session.LoadAsync<Smena>(1);

                    MessageBox.Show("Smena pocinje u " + smena.VremeOd.ToString() + "\ni zavrsava se u " + smena.VremeDo.ToString());
                    MessageBox.Show("Smenu kontrolise: " + smena.Kontrolor.LicnoIme + " " + smena.Kontrolor.Prezime);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeSmena_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Osoba osoba = await session.LoadAsync<Osoba>(1);

                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine($"Osoba sa ID: 1 zove se: {osoba.LicnoIme} kontrolise smene: ");

                    //foreach (Smena s in osoba.KonotrolorSmena)
                    //{
                    //    sb.AppendLine($"  Smena ID: {s.ID} sa pocetkom u {s.VremeOd} i krajem u {s.VremeDo}");
                    //}

                    MessageBox.Show(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeVozila_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Vozilo vozilo = await session.LoadAsync<Vozilo>(1);

                    MessageBox.Show($"Vozilo sa ID : 1 i pripada vlasniku: {vozilo.Vlasnik.LicnoIme} {vozilo.Vlasnik.Prezime}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeListeVozila_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Osoba osoba = await session.LoadAsync<Osoba>(5);

                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine($"Osoba sa ID: 5 zove se: {osoba.LicnoIme} {osoba.Prezime} i poseduje: ");

                    //foreach (Vozilo v in osoba.Vozila)
                    //{
                    //    sb.AppendLine($"  Vozilo ID: {v.ID} marke: {v.Marka} i tipa: {v.Tip}");
                    //}

                    MessageBox.Show(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeKarte_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Karta karta = await session.LoadAsync<Karta>(4);

                    MessageBox.Show($"Karta sa ID 4: je {karta.TipKarte} i prodao je {karta.Operater.LicnoIme} {karta.Operater.Prezime}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeKarata_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Osoba osoba = await session.LoadAsync<Osoba>(1);

                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine($"Operater sa ID: 1 zove se: {osoba.LicnoIme} {osoba.Prezime} i prodao je karte: ");

                    //foreach (Karta k in osoba.ProdajneKarte)
                    //{
                    //    sb.AppendLine($"  Karta ID: {k.ID} tip karte: {k.TipKarte}");
                    //}

                    MessageBox.Show(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeKarteZaParking_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Parking_Mesto parkingMesto = await session.LoadAsync<Parking_Mesto>(5);

                    //MessageBox.Show($"Za parking mesto sa ID: 5 izdata je karta {parkingMesto.Karta.ID} u {parkingMesto.Karta.VremeUlaska}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeParkingaZaKartu_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Karta karta = await session.LoadAsync<Karta>(5);

                    MessageBox.Show($"Karta sa ID: 5 izdata je za parking mesto sa ID: {karta.ParkingMesto.ID} na spratu {karta.ParkingMesto.Sprat}\n" +
                        $"za vozilo kategorije {karta.ParkingMesto.Kategorija} ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeVozilaZaParking_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Parking_Mesto parkingMesto = await session.LoadAsync<Parking_Mesto>(5);

                    MessageBox.Show($"Na parking mestu sa ID: 5 nalazi se vozilo marke {parkingMesto.Vozilo.Marka} registarskih tablica {parkingMesto.Vozilo.RegBroj}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeParkingaZaVozilo_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Vozilo vozilo = await session.LoadAsync<Vozilo>(1);

                    MessageBox.Show($"Vozilo sa ID: 1 nalazi se na parking mestu {vozilo.ParkingMesto.ID} koje je na {vozilo.ParkingMesto.Sprat}. spratu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeVozilaZaKartu_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Karta karta = await session.LoadAsync<Karta>(5);

                    //MessageBox.Show($"Pojedinacna karta sa ID: 5 izdata je za vozilo {karta.Vozilo.ID} marke {karta.Vozilo.Marka} registartske oznake {karta.Vozilo.RegBroj}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeKarteZaVozilo_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Vozilo vozilo = await session.LoadAsync<Vozilo>(5);

                    //MessageBox.Show($"Za vozilo sa ID: 5 izdata je pojedinacna karta u {vozilo.PojedinacnaKarta.VremeUlaska}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjeVlasnikaPretplatneKarte_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Karta karta = await session.LoadAsync<Karta>(2);
                    
                    if(karta.TipKarte == "POJEDINACNA")
                    {
                        MessageBox.Show("Za pojedinacne karte se ne cuvaju vlasnici!");
                        return;
                    }

                    //MessageBox.Show($"Pretplatna karta sa ID: 2 je izdata osobi {karta.Vlasnik.LicnoIme}  {karta.Vlasnik.Prezime}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }

        private async void cmdUcitavanjePretplatnihKarataVlansika_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();

                if (session != null)
                {
                    Osoba vlasnik = await session.LoadAsync<Osoba>(5);

                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine($"Osoba sa ID: 5 zove se: {vlasnik.LicnoIme} {vlasnik.Prezime} i poseduje pretplatne karte: ");
                    if(vlasnik.TipOsobe == "OPERATER")
                    {
                        MessageBox.Show("Izabrali ste operatera umesto vlasnika");
                        return;
                    }

                    //foreach (Karta k in vlasnik.PretplatneKarte)
                    {
                        //sb.AppendLine($"  Karta ID: {k.ID} od {k.DatumOd} do {k.DatumDo}\n");
                    }

                    MessageBox.Show(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                session?.Close();
            }
        }
        private async void cmdKreiranjeManyToMany_Click(object sender, EventArgs e)
        {
            ISession session = null;

            try
            {
                session = DataLayer.GetSession();


                Operater o = await session.LoadAsync<Operater>(2);
                Smena s = await session.LoadAsync<Smena>(6);

                Radi_U ru = new Radi_U();
                ru.Operater = o;
                ru.Smena = s;

                //o.RadeOperateri.Add(ru);
                s.RadeUSmeni.Add(ru);

                session.Save(ru);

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
    }
}
