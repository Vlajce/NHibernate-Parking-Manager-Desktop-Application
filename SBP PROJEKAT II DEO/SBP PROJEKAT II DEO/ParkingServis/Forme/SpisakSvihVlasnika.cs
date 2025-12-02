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
    public partial class SpisakSvihVlasnika : Form
    {
        public SpisakSvihVlasnika()
        {
            InitializeComponent();
        }

        private void SpisakSvihVlasnikaForma_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }
        private void PopulateInfo()
        {
            listaVlasnika.Items.Clear();

            List<VlasnikPregled> vlasnikInfo = DTOManager.GetVlasnikInfo();

            foreach (VlasnikPregled vp in vlasnikInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    vp.ID.ToString(),
                    vp.JMBG.ToString(),
                    vp.LicnoIme.ToString(),
                    vp.Prezime.ToString(),
                    vp.DatumRodjenja.ToString()
                });

                listaVlasnika.Items.Add(item);
            }
            listaVlasnika.Refresh();
        }

        private void cmdDodajVlasnika_Click(object sender, EventArgs e)
        {
            DodajVlasnika forma = new DodajVlasnika();
            forma.ShowDialog();
            PopulateInfo();
        }

        private void cmdIzmeniVlasnika_Click(object sender, EventArgs e)
        {
            if (listaVlasnika.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vlasnika kog zelite da azurirate!");
                return;
            }

            int vlasnikID = Int32.Parse(listaVlasnika.SelectedItems[0].SubItems[0].Text);
            VlasnikPregled v = DTOManager.GetVlasnikPregled(vlasnikID);
            
            AzurirajVlasnika forma = new AzurirajVlasnika(v);
            forma.ShowDialog();
            PopulateInfo();

        }

        private void cmdObrisiVlasnika_Click(object sender, EventArgs e)
        {
            if (listaVlasnika.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vlasnika kog zelite da obrisete!");
                return;
            }

            int vlasnikId = Int32.Parse(listaVlasnika.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranog vlasnika?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {
                if (DTOManager.ObrisiVlasnika(vlasnikId) == true)
                    MessageBox.Show("Uspesno brisanje vlasnika!");
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja vlasnika!");
                this.PopulateInfo();
            }
        }

        private void btnVlasnikovaVozila_Click(object sender, EventArgs e)
        {
            if (listaVlasnika.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vlasnika kako bi videli koja vozila on poseduje!");
                return;
            }

            int idVlasnika = Int32.Parse(listaVlasnika.SelectedItems[0].SubItems[0].Text);
            List<VoziloPregled> vp = DTOManager.GetVlasnikovaVozila(idVlasnika);

            VozilaVlasnika vlasnikovavozila = new VozilaVlasnika(vp);
            vlasnikovavozila.ShowDialog();
        }

        private void btnDodajVlasnikuVozilo_Click(object sender, EventArgs e)
        {
            if (listaVlasnika.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vlasnika kome bi hteli da dodate vozilo!");
                return;
            }
            int vlasnikID = Int32.Parse(listaVlasnika.SelectedItems[0].SubItems[0].Text);
            VlasnikPregled v = DTOManager.GetVlasnikPregled(vlasnikID);

            DodajVlasnikuVozilo forma = new DodajVlasnikuVozilo(v);
            forma.ShowDialog();
        }
    }
}
