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
    public partial class SpisakSvihVozila : Form
    {
        public SpisakSvihVozila()
        {
            InitializeComponent();
        }

        private void SpisakSvihVozilaForma_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaVozila.Items.Clear();

            List<VoziloPregled> voziloInfo = DTOManager.GetVozilaInfo();

            foreach (VoziloPregled vp in voziloInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    vp.ID.ToString(),
                    vp.RegBroj.ToString(),
                    vp.Marka.ToString(),
                    vp.Tip.ToString()
                });

                listaVozila.Items.Add(item);
            }
            listaVozila.Refresh();
        }

        private void btnDodajVozilo_Click(object sender, EventArgs e)
        {
            DodajVozilo forma = new DodajVozilo();
            forma.ShowDialog();
            PopulateInfo();
        }

        private void btnaAzurirajVozilo_Click(object sender, EventArgs e)
        {
            if (listaVozila.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vozilo koje zelite da azurirate!");
                return;
            }

            int voziloID = Int32.Parse(listaVozila.SelectedItems[0].SubItems[0].Text);
            VoziloPregled v = DTOManager.GetVoziloPregled(voziloID);

            AzurirajVozilo forma = new AzurirajVozilo(v);
            forma.ShowDialog();
            PopulateInfo();

        }

        private void btnObrisiVozilo_Click(object sender, EventArgs e)
        {
            if (listaVozila.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vozilo koje zelite da obrisete!");
                return;
            }

            int voziloID = Int32.Parse(listaVozila.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabrano vozilo?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {
                if (DTOManager.ObrisiVozilo(voziloID) == true)
                    MessageBox.Show("Uspesno brisanje vozila!");
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja vozila!");
                this.PopulateInfo();
            }
        }

        private void btnVlasnikVozila_Click(object sender, EventArgs e)
        {
            if(listaVozila.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vozilo cijeg vlasnika zelite da prikazete!");
                return;
            }

            int idVozila = Int32.Parse(listaVozila.SelectedItems[0].SubItems[0].Text);
            VlasnikPregled vp = DTOManager.GetPregledVlasnikVozilo(idVozila);

            if (vp != null)
            {
                MessageBox.Show($"Vlasnik vozila sa ID: {idVozila} je {vp.LicnoIme} {vp.Prezime} sa ID {vp.ID}");
            }
            else
            {
                MessageBox.Show("Doslo je greske prilikom pronalazenja vlasnika ili vozilo ne poseduje vlasnika");
            }
        }
    }
}
