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
    public partial class RadniOdnosZaposli : Form
    {
        public int idSmene;
        public RadniOdnosZaposli()
        {
            InitializeComponent();
        }

        public RadniOdnosZaposli(int idSmene)
        {
            InitializeComponent();
            this.idSmene = idSmene;
        }

        private void RadniOdnos_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaOperatera.Items.Clear();

            List<OperaterPregled> operateriInfo = DTOManager.GetSlobodniOperateri(this.idSmene);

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

                listaOperatera.Items.Add(item);
            }
            listaOperatera.Refresh();
        }

        private void btnZaposliOperatera_Click(object sender, EventArgs e)
        {
            if (listaOperatera.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite operatera kojeg zelite da zaposlite!");
                return;
            }

            int idOperatera = Int32.Parse(listaOperatera.SelectedItems[0].SubItems[0].Text);
            DTOManager.ZaposliOperatera(this.idSmene, idOperatera);
            MessageBox.Show($"Operater je uspesno zaposlen u smenu sa id {idSmene}");
            this.PopulateInfo();
            this.Close();
        }
    }
}
