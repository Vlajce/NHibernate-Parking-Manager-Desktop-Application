using ParkingServis.Entiteti;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingServis.Forme
{
    public partial class formParkingMesta : Form
    {
        public formParkingMesta()
        {
            InitializeComponent();
            cbxMestaStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public int brojZauzetihMesta = 0;
        public int brojSlobodnihMesta = 0;

        private void formParkingMesta_Load(object sender, EventArgs e)
        {
            cbxMestaStatus.Items.Clear();
            cbxMestaStatus.Items.Add("SVA");
            cbxMestaStatus.Items.Add("SLOBODNA");
            cbxMestaStatus.Items.Add("ZAUZETA");
            tbxSlobodnaMesta.Enabled = false;
            tbxZauzetaMesta.Enabled = false;
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            this.brojSlobodnihMesta = 0;
            this.brojZauzetihMesta = 0;

            cbxMestaStatus.SelectedItem = cbxMestaStatus.Items[0];
            listaParkingMesta.Items.Clear();
            List<ParkingPregled> parkingInfo = DTOManager.GetParkingMestaInfo();

            foreach (ParkingPregled p in parkingInfo)
            {
                if (p.Status == 'Z') this.brojZauzetihMesta++;
                else this.brojSlobodnihMesta++;

                    ListViewItem item = new ListViewItem(new String[]
                    {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                    });

                listaParkingMesta.Items.Add(item);
            }
            tbxSlobodnaMesta.Text = this.brojSlobodnihMesta.ToString();
            tbxZauzetaMesta.Text = this.brojZauzetihMesta.ToString();
            listaParkingMesta.Refresh();
        }

        private void btnDodajParkingMesto_Click(object sender, EventArgs e)
        {
            DodajParkingMesto forma = new DodajParkingMesto();
            forma.ShowDialog();
            PopulateInfo();
        }

        private void btnAzurirajParkingMesto_Click(object sender, EventArgs e)
        {
            if (listaParkingMesta.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite parking mesto koje zelite da azurirate!");
                return;
            }

            int parkingId = Int32.Parse(listaParkingMesta.SelectedItems[0].SubItems[0].Text);
            ParkingPregled pp= DTOManager.GetParkingMestoPregled(parkingId);
            if (pp.Status == 'Z')
            {
                MessageBox.Show("Parking mesto je trenutno zauzeto!");
                return;
            }

            AzurirajParkingMesto forma = new AzurirajParkingMesto(pp);
            forma.ShowDialog();
            PopulateInfo();
        }
        private void btnObrisiParkingMesto_Click(object sender, EventArgs e)
        {
            if(listaParkingMesta.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite parking mesto koje zelite da obrisete!");
                return;
            }

            int parkingId = Int32.Parse(listaParkingMesta.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranu kartu?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {
                if (DTOManager.ObrisiParkingMesto(parkingId) == true)
                    MessageBox.Show("Uspesno brisanje parking mesta!");
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja parking mesta!");

                this.PopulateInfo();
            }  
        }

        private void btnPrikaziVozilo_Click(object sender, EventArgs e)
        {
            if (listaParkingMesta.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite parking mesto kako biste videli vozilo!");
                return;
            }
            if (listaParkingMesta.SelectedItems[0].SubItems[1].Text == "S")
            {
                MessageBox.Show("Odaberite parking mesto koje je zauzeto!");
                return;
            }
            int parkingId = Int32.Parse(listaParkingMesta.SelectedItems[0].SubItems[0].Text);
            VoziloPregled vp = DTOManager.GetParkingPregledVozilo(parkingId);
            if (vp == null)
            {
                MessageBox.Show("Doslo je do greske prilikom pronalaska vozila!");
                return;
            }
            MessageBox.Show($"Na parking mestu sa ID {parkingId} nalazi se vozilo sa ID {vp.ID} registarskih oznaka {vp.RegBroj} i marke {vp.Marka}");
        }

        private void btnPrikazuKartu_Click(object sender, EventArgs e)
        {
            if (listaParkingMesta.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite parking mesto kako biste videli vozilo!");
                return;
            }
            if (listaParkingMesta.SelectedItems[0].SubItems[1].Text == "S")
            {
                MessageBox.Show("Odaberite parking mesto koje je zauzeto!");
                return;
            }

            int parkingId = Int32.Parse(listaParkingMesta.SelectedItems[0].SubItems[0].Text);
            KartaPregled karta = DTOManager.GetParkingPregledKarta(parkingId);
            if (karta == null)
            {
                MessageBox.Show("Doslo je do greske prilikom pronalaska karte!");
                return;
            }
            MessageBox.Show($"Za parking mesto sa ID {parkingId} izdata je karta sa ID {karta.IdKartice}");

        }

        private void btnPrikaziSlobodnaMesta_Click(object sender, EventArgs e)
        {
            List<ParkingPregled> slobodnaPM = DTOManager.GetSlobodnaParkingMestaInfo();
            if (slobodnaPM == null)
            {
                MessageBox.Show("Greska prilikom ucitavanja slobodni mesta!");
                return;
            }
            if(slobodnaPM.Count == 0)
            {
                MessageBox.Show("Trenutno nema slobodnih parking mesta!");
                return;
            }

            listaParkingMesta.Items.Clear();
            foreach (ParkingPregled p in slobodnaPM)
            {
                ListViewItem item = new ListViewItem(new string[]
                {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                });

                listaParkingMesta.Items.Add(item);
            }
            listaParkingMesta.Refresh();

        }

        private void btnIzmeniParkingMesto_Click(object sender, EventArgs e)
        {
            List<ParkingPregled> slobodnaPM = DTOManager.GetSlobodnaParkingMestaInfo();
            if (slobodnaPM == null)
            {
                MessageBox.Show("Greska prilikom ucitavanja slobodni mesta!");
                return;
            }
            if (slobodnaPM.Count == 0)
            {
                MessageBox.Show("Trenutno nema slobodnih parking mesta!");
                return;
            }

            listaParkingMesta.Items.Clear();
            foreach (ParkingPregled p in slobodnaPM)
            {
                ListViewItem item = new ListViewItem(new string[]
                {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                });

                listaParkingMesta.Items.Add(item);
            }
            listaParkingMesta.Refresh();
        }

        private void cbxMestaStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaParkingMesta.Items.Clear();
            if (cbxMestaStatus.SelectedIndex == 0)
            {
                List<ParkingPregled> parkingInfo = DTOManager.GetParkingMestaInfo();
                if (parkingInfo == null)
                {
                    MessageBox.Show("Greska prilikom ucitavanja parking mesta!");
                    return;
                }

                foreach (ParkingPregled p in parkingInfo)
                {
                    ListViewItem item = new ListViewItem(new String[]
                    {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                    });

                    listaParkingMesta.Items.Add(item);
                }
                listaParkingMesta.Refresh();
            }
            else if(cbxMestaStatus.SelectedIndex == 1)
            {
                List<ParkingPregled> slobodnaPM = DTOManager.GetSlobodnaParkingMestaInfo();
                if (slobodnaPM == null)
                {
                    MessageBox.Show("Greska prilikom ucitavanja slobodni mesta!");
                    return;
                }

                listaParkingMesta.Items.Clear();
                foreach (ParkingPregled p in slobodnaPM)
                {
                    ListViewItem item = new ListViewItem(new string[]
                    {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                    });

                    listaParkingMesta.Items.Add(item);
                }
                listaParkingMesta.Refresh();
            }
            else
            {
                List<ParkingPregled> zauzetaPM = DTOManager.GetZauzetaParkingMestaInfo();
                if (zauzetaPM == null)
                {
                    MessageBox.Show("Greska prilikom ucitavanja zauzetih mesta!");
                    return;
                }

                listaParkingMesta.Items.Clear();
                foreach (ParkingPregled p in zauzetaPM)
                {
                    ListViewItem item = new ListViewItem(new string[]
                    {
                    p.IDParkingMesta.ToString(),
                    p.Status.ToString(),
                    p.Sprat.ToString(),
                    p.Kategorija
                    });

                    listaParkingMesta.Items.Add(item);
                }
                listaParkingMesta.Refresh();
            }
        }
    }
}
