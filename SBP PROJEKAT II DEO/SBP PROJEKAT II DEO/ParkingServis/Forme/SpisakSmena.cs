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
    public partial class formSpisakSmena : Form
    {
        public SmenaBasic sb;
        public formSpisakSmena()
        {
            InitializeComponent();
        }
        private void formSpisakSmena_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaSmena.Items.Clear();
            List<SmenaPregled> smeneInfo = DTOManager.GetSmeneInfo();

            foreach (SmenaPregled s in smeneInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    s.IdSmene.ToString(),
                    s.VremeOd.ToString(),
                    s.VremeDo.ToString()
                });

                listaSmena.Items.Add(item);
            }
            listaSmena.Refresh();
        }

        private void btnDodajSmenu_Click(object sender, EventArgs e)
        {
            DodajSmenu forma = new DodajSmenu();
            forma.ShowDialog();
            this.PopulateInfo();
        }

        private void btnAzurirajSmenu_Click(object sender, EventArgs e)
        {
            if(listaSmena.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite smenu za azuriranje!");
                return;
            }

            int idSmene = Int32.Parse(listaSmena.SelectedItems[0].SubItems[0].Text);
            sb = DTOManager.GetSmena(idSmene);
            AzurirajSmenu forma = new AzurirajSmenu(sb);
            forma.ShowDialog();
            this.PopulateInfo();
        }

        private void btnObrisiSmenu_Click(object sender, EventArgs e)
        {
            if(listaSmena.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite smenu za brisanje!");
                return;
            }

            int idSmene = Int32.Parse(listaSmena.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranu smenu?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {

                if (DTOManager.ObrisiSmenu(idSmene) == true)
                    MessageBox.Show("Uspesno brisanje smene!");

                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja smene!");

                this.PopulateInfo();
            }
        }

        private void btnPrikaziKontrolora_Click(object sender, EventArgs e)
        {
            if (listaSmena.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite smenu za koju zelite da vidite kontrolora!");
                return;
            }

            int idSmene = Int32.Parse(listaSmena.SelectedItems[0].SubItems[0].Text);
            KontrolorPregled kp = DTOManager.GetSmenaKontrolor(idSmene);

            MessageBox.Show($"Smenu sa ID {idSmene} kontrolise {kp.ID} {kp.Ime} {kp.Prezime} {kp.DatumOd} {kp.DatumDo}");
        }
        private void btnZaposliOperatera_Click(object sender, EventArgs e)
        {
            if (listaSmena.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite smenu u kojoj zelite da zaposlite operatera!");
                return;
            }

            int idSmene = Int32.Parse(listaSmena.SelectedItems[0].SubItems[0].Text);

            RadniOdnosZaposli forma = new RadniOdnosZaposli(idSmene);
            forma.ShowDialog();
        }

        private void btnOtpustiOperatera_Click(object sender, EventArgs e)
        {
            if (listaSmena.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite smenu u kojoj zelite da otpustite operatera!");
                return;
            }

            int idSmene = Int32.Parse(listaSmena.SelectedItems[0].SubItems[0].Text);

            RadniOdnosOtpusti forma = new RadniOdnosOtpusti(idSmene);
            forma.ShowDialog();
        }

    }
}
