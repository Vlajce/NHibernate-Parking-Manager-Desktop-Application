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
    public partial class AzurirajPojedinacnuKartu : Form
    {

        private PojedinacnaKartaBasic pkb;

        public AzurirajPojedinacnuKartu()
        {
            InitializeComponent();
        }

        public AzurirajPojedinacnuKartu(PojedinacnaKartaBasic pkb)
        {
            this.pkb = pkb;
            InitializeComponent();
            cbxOperater.DropDownStyle = ComboBoxStyle.DropDownList;
            tbxParkingMesto.Enabled = false;
            dtpVremeUlaska.Enabled = false;
        }
        private void AzurirajPojedinacnuKartu_Load(object sender, EventArgs e)
        {
            this.PopulateData();
        }
        private void PopulateData()
        {
            dtpVremeUlaska.Value = pkb.VremeUlaska;
            dtpVremeIzlaska.Value = pkb.VremeIzlaska;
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

        private void btnIzaberiParkingMesto_Click(object sender, EventArgs e)
        {
            IzaberiPM forma = new IzaberiPM();
            forma.ShowDialog();
            if (forma.PMID != null)
                tbxParkingMesto.Text = forma.PMID;
            else
                tbxParkingMesto.Text = pkb.IdParkingMesta.ToString();
        }

        private void btnAzurirajPojedinacnuKartu_Click(object sender, EventArgs e)
        {
            if(dtpVremeUlaska.Value >= DateTime.Now || dtpVremeUlaska.Value > dtpVremeIzlaska.Value)
            {
                MessageBox.Show("Nije postavljeno validno vreme ulaska za kartu");
                return;
            }
            if (dtpVremeIzlaska.Value < DateTime.Now)
            {
                MessageBox.Show("Nije postavljeno validno vreme izlaska za kartu");
                return;
            }

            pkb.VremeIzlaska = dtpVremeIzlaska.Value;
            pkb.VremeUlaska = dtpVremeUlaska.Value;
            pkb.IdOperatera = Int32.Parse(cbxOperater.SelectedItem.ToString());

            DTOManager.AzurirajPojedinacnuKartu(pkb, Int32.Parse(tbxParkingMesto.Text));
            MessageBox.Show("Uspesno azuriranje POJEDINACNE karte");

            this.Close();
        }

    }
}
