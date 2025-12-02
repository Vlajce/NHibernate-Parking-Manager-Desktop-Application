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
    public partial class SpisakSvihZaposlenih : Form
    {
        public int brojZaposlenih = 0;

        public SpisakSvihZaposlenih()
        {
            InitializeComponent();
        }

        private void SpisakSvihZaposlenih_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
            tbxBrojOperatera.Enabled= false;
        }

        private void PopulateInfo()
        {
            this.brojZaposlenih = 0;
            listaOperatera.Items.Clear();

            List<OperaterPregled> operateriInfo = DTOManager.GetOperateriInfo();

            foreach (OperaterPregled op in operateriInfo)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    op.ID.ToString(),
                    op.JMBG.ToString(),
                    op.LicnoIme.ToString(),
                    op.Prezime.ToString(),
                    op.DatumRodjenja.ToString(),
                    op.DatumZaposlenja.ToString()
                });
                this.brojZaposlenih++;

                listaOperatera.Items.Add(item);
            }
            listaOperatera.Refresh();
            tbxBrojOperatera.Text = this.brojZaposlenih.ToString();
        }

        private void btnDodajOperatera_Click(object sender, EventArgs e)
        {
            DodajOperatera forma = new DodajOperatera();
            forma.ShowDialog();
            this.PopulateInfo();
        }

        private void btnAzurirajOperatera_Click(object sender, EventArgs e)
        {
            if(listaOperatera.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite operatera koga zelite da azurirate!");
                return;
            }

            int idOperatera = Int32.Parse(listaOperatera.SelectedItems[0].SubItems[0].Text);
            OperaterBasic operater = DTOManager.GetOperater(idOperatera);

            AzurirajOperatera forma = new AzurirajOperatera(operater);
            forma.ShowDialog();
            this.PopulateInfo();
        }

        private void btnObrisiOperatera_Click(object sender, EventArgs e)
        {
            if(listaOperatera.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite operatera kojeg zelite da obrisete!");
                return;
            }

            int operaterID = Int32.Parse(listaOperatera.SelectedItems[0].SubItems[0].Text);
            string poruka = "Da li ste sigurni da zelite da obrisete izabranog operatera?";
            string naslov = "Pitanje";

            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show(poruka, naslov, buttons);

            if (result == DialogResult.OK)
            {

                if (DTOManager.ObrisiOperatera(operaterID) == true)
                    MessageBox.Show("Uspesno brisanje operatera!");
                
                else
                    MessageBox.Show("Doslo je do greske prilikom brisanja operatera!");

                this.PopulateInfo();
            }
        }

        private void btnKontrolori_Click(object sender, EventArgs e)
        {
            formSpisakKontrolora forma = new formSpisakKontrolora();
            forma.ShowDialog();

        }

        private void listaOperatera_DoubleClick(object sender, EventArgs e)
        {
                       
        }

        private void btnSmene_Click(object sender, EventArgs e)
        {
            formSpisakSmena forma = new formSpisakSmena();
            forma.ShowDialog();
        }
    }
}
