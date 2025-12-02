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
    public partial class KartePojedinacne : Form
    {
        public KartePojedinacne()
        {
            InitializeComponent();
        }

        private void KartePojedinacne_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaKarata.Items.Clear();

            List<PojedinacnaPregled> pojedinacneInfo = DTOManager.GetPojedinacneKarteInfo();

            foreach(PojedinacnaPregled pp in pojedinacneInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    pp.IdKartice.ToString(),
                    pp.VremeUlaska.ToString(),
                    pp.VremeIzlaska.ToString()
                });

                listaKarata.Items.Add(item);
            }
            listaKarata.Refresh();
        }

        private void btnDodajPojedinacnuKartu_Click(object sender, EventArgs e)
        {
            DodajPojedinacnuKartu forma = new DodajPojedinacnuKartu();
            forma.ShowDialog();
            PopulateInfo();
        }

        private void btnAzurirajPojedinacnuKartu_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite pretplatnu kartu koju zelite da azurirate!");
                return;
            }

            int kartaId = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            PojedinacnaKartaBasic pkb = DTOManager.GetPojedinacnaPregled(kartaId);
            if (pkb.VremeIzlaska < DateTime.Now)
            {
                MessageBox.Show("Vasa karta je istekla");
                return;
            }

            AzurirajPojedinacnuKartu forma = new AzurirajPojedinacnuKartu(pkb);
            forma.ShowDialog();
            PopulateInfo();
        }

        private void btnObrisiPojedinacnuKartu_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu koju zelite da obrisete!");
                return;
            }

            int kartaId = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranu kartu?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {
                if (DTOManager.ObrisiPojedinacnuKartu(kartaId) == true)
                    MessageBox.Show("Uspesno brisanje pojedinacne karte!");
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja karte!");
                this.PopulateInfo();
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

        private void btnVozilo_Click(object sender, EventArgs e)
        {
            if (listaKarata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite kartu cije vozilo zelite da prikazete!");
                return;
            }

            int idKarte = Int32.Parse(listaKarata.SelectedItems[0].SubItems[0].Text);
            VoziloPregled vp = DTOManager.GetPregledVoziloKarta(idKarte);

            if (vp != null)
            {
                MessageBox.Show($"Vozilo pojedinacne karte sa ID: {idKarte} ima registarski broj: {vp.RegBroj} marke : {vp.Marka} tipa: {vp.Tip} sa ID {vp.ID}");
            }
            else
            {
                MessageBox.Show("Doslo je greske prilikom pronalazenja vozila");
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

            if (op != null)
            {
                MessageBox.Show($"Operater sa ID {op.ID} koji je izdao kartu je: {op.LicnoIme} {op.Prezime} koji radi od {op.DatumZaposlenja.Year}.");
            }
            else
            {
                MessageBox.Show("Doslo je greske prilikom pronalazenja operatera");
            }
        }
    }
}
