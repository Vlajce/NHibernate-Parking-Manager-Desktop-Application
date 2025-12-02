using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingServis
{
    public partial class RadniOdnosOtpusti : Form
    {
        public int idSmene;
        public RadniOdnosOtpusti()
        {
            InitializeComponent();
        }
        public RadniOdnosOtpusti(int smenaId)
        {
            InitializeComponent();
            this.idSmene = smenaId;
        }
        private void RadniOdnosOtpusti_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }
        private void PopulateInfo()
        {
            listaOperatera.Items.Clear();

            List<OperaterPregled> operateriUSmeni = DTOManager.GetOperateriUSmeni(this.idSmene);

            foreach (OperaterPregled op in operateriUSmeni)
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

        private void btnOtpustiOperatera_Click(object sender, EventArgs e)
        {
            if (listaOperatera.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite operatera kojeg zelite da otpustite!");
                return;
            }

            int idOperatera = Int32.Parse(listaOperatera.SelectedItems[0].SubItems[0].Text);
            DTOManager.OtpustiOperatera(this.idSmene, idOperatera);
            MessageBox.Show($"Operater je uspesno otpusten iz smene sa ID {idSmene}");
            this.Close();
        }
    }
}
