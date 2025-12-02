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
    public partial class AzurirajPretplatnuKartu : Form
    {
        private PretplatnaKartaBasic pkb;

        public AzurirajPretplatnuKartu()
        {
            InitializeComponent();
        }

        public AzurirajPretplatnuKartu(PretplatnaKartaBasic pkb)
        {
            this.pkb = pkb;
            InitializeComponent();
            PopulateData();
            cbxOperater.DropDownStyle = ComboBoxStyle.DropDownList;
            tbxParkingMesto.Enabled = false;
        }

        private void PopulateData()
        {
            dtpDatumOd.Value = pkb.DatumOd;
            dtpDatumDo.Value = pkb.DatumDo;
            tbxParkingMesto.Text = pkb.IdParkingMesta.ToString();

            cbxOperater.Items.Clear();
            IEnumerable<OperaterPregled> operateri = DTOManager.GetPregledOperater();
            foreach (OperaterPregled o in operateri)
            {
                cbxOperater.Items.Add(o.ID);
            }
            if (cbxOperater.Items.Count == 0)
            {
                cbxOperater.Items.Add($"Nema operatera u smeni!");
            }
            cbxOperater.Refresh();
            cbxOperater.SelectedItem = cbxOperater.Items[0];
        }

        private void btnIzaberiPM_Click(object sender, EventArgs e)
        {
            IzaberiPM forma = new IzaberiPM();
            forma.ShowDialog();
            if (forma.PMID != null)
                tbxParkingMesto.Text = forma.PMID;
            else
                tbxParkingMesto.Text = pkb.IdParkingMesta.ToString();
        }

        private void btnAzurirajPretplatnuKartu_Click(object sender, EventArgs e)
        {
            if (dtpDatumOd.Value >= dtpDatumDo.Value || dtpDatumDo.Value <= DateTime.Now || dtpDatumOd.Value < DateTime.Now)
            {
                MessageBox.Show("Nije postavljeno validno vreme za kartu");
                return;
            }

            pkb.IdOperatera = Int32.Parse(cbxOperater.SelectedItem.ToString());
            pkb.DatumOd = dtpDatumOd.Value;
            pkb.DatumDo = dtpDatumDo.Value;

            DTOManager.AzurirajPretplatnuKartu(pkb, Int32.Parse(tbxParkingMesto.Text));
            MessageBox.Show("Uspesno azuriranje PRETPLATNE karte");
            this.Close();
        }
    }
}
