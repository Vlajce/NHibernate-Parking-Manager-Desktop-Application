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
    public partial class KartePretplatne : Form
    {
        public KartePretplatne()
        {
            InitializeComponent();
        }

        private void PretplatneKartice_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaKarata.Items.Clear();

            List<PretplatnaPregled> pretplatneInfo = DTOManager.GetPretplatneKarteInfo();

            foreach (PretplatnaPregled pk in pretplatneInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    pk.IdKartice.ToString(),
                    pk.DatumOd.ToString(),
                    pk.DatumDo.ToString()
                });

                listaKarata.Items.Add(item);
            }
            listaKarata.Refresh();
        }

        private void btnDodajPretplatnuKartu_Click(object sender, EventArgs e)
        {
            DodajPretplatnuKartu forma = new DodajPretplatnuKartu();
            forma.ShowDialog();
            PopulateInfo();
        }

        private void btnAzurirajPretplatnuKartu_Click(object sender, EventArgs e)
        {
            if(listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite pretplatnu kartu koju zelite da azurirate!");
                return;
            }

            int kartaId = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            PretplatnaKartaBasic pkb = DTOManager.GetPretplatnaPregled(kartaId);
            if (pkb.DatumDo < DateTime.Now)
            {
                MessageBox.Show("Vasa karta je istekla");
                return;
            }

            AzurirajPretplatnuKartu forma = new AzurirajPretplatnuKartu(pkb);
            forma.ShowDialog();
            PopulateInfo();
        }
        private void btnObrisiPretplatnuKartu_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu koju zelite da obrisete!");
            }

            int kartaId = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranu kartu?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {
                if (DTOManager.ObrisiPretplatnuKartu(kartaId) == true)
                    MessageBox.Show("Uspesno brisanje pretplatne karte!");
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja karte!");
                this.PopulateInfo();
            }
        }

        private void btnOperater_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu kako biste videli ko je izdao kartu!");
                return;
            }

            int idKarte = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            OperaterPregled op = DTOManager.GetPregledOperaterKarta(idKarte);

            if(op != null)
            {
                MessageBox.Show($"Operater sa ID {op.ID} koji je izdao kartu je: {op.LicnoIme} {op.Prezime} koji radi od {op.DatumZaposlenja.Year}.");
            }
            else
            {
                MessageBox.Show("Doslo je greske prilikom pronalazenja operatera");
            }
        }

        private void btnParkingMesto_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu kako bi videli za koje parking mesto je izadana!");
                return;
            }

            int idKarte = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            ParkingPregled pp = DTOManager.GetKartePregledParkingMesto(idKarte);

            ParkingMestoInfo parking_mesto = new ParkingMestoInfo(pp);
            parking_mesto.ShowDialog();
        }

        private void btnVlasnik_Click(object sender, EventArgs e)
        {
            if(listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu cijeg vlasnika zelite da prikazete!");
                return;
            }

            int idKarte = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            VlasnikPregled vp = DTOManager.GetPregledVlasnikKarta(idKarte);

            if(vp != null)
            {
                MessageBox.Show($"Vlasnik pretplatne karte sa ID: {idKarte} je {vp.LicnoIme} {vp.Prezime} sa ID {vp.ID}");
            }
            else
            {
                MessageBox.Show("Doslo je greske prilikom pronalazenja vlasnika");
            }
        }
    }
}
