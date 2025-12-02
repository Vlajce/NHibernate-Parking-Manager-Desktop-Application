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
    public partial class AzurirajOperatera : Form
    {
        private OperaterBasic operater;
        public AzurirajOperatera()
        {
            InitializeComponent();
        }

        public AzurirajOperatera(OperaterBasic op)
        {
            this.operater = op;
            InitializeComponent();
        }

        private void PopulateInfo()
        {
            tbxJMBG.Text = operater.JMBG;
            tbxIme.Text = operater.LicnoIme;
            tbxPrezime.Text = operater.Prezime;
            dtpDatumRodj.Value = operater.DatumRodjenja;
            dtpDatumZaposlenja.Value = operater.DatumZaposlenja;
        }

        private void AzurirajOperatera_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
            tbxJMBG.Enabled = false;
        }

        private void btnAzurirajOperatera_Click(object sender, EventArgs e)
        {
            if(dtpDatumRodj.Value >= DateTime.Now)
            {
                MessageBox.Show("Uneli ste nevalidan datum rodjenja!");
                return;
            }
            if(dtpDatumZaposlenja.Value >= DateTime.Now)
            {
                MessageBox.Show("Uneli ste nevalidan datum zaposlenja!");
                return;
            }

            operater.JMBG = tbxJMBG.Text;
            operater.LicnoIme = tbxIme.Text;
            operater.Prezime = tbxPrezime.Text;
            operater.DatumRodjenja = dtpDatumRodj.Value;
            operater.DatumZaposlenja = dtpDatumZaposlenja.Value;

            DTOManager.AzurirajOperatera(operater);
            MessageBox.Show("Uspesno azuriranje operatera!");
            this.Close();
        }
    }
}
