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
    public partial class DodajPojedinacnuKartu : Form
    {
        PojedinacnaKartaBasic pkb;
        public DodajPojedinacnuKartu()
        {
            InitializeComponent();
            pkb = new PojedinacnaKartaBasic();
            cbxOperater.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVozila.DropDownStyle = ComboBoxStyle.DropDownList;
            tbxParkingMesto.Enabled = false;
        }

        private void PopulateData()
        {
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

            cbxVozila.Items.Clear();
            IEnumerable<VoziloPregled> vozila = DTOManager.GetVozilaBezVlasnika();
            foreach (VoziloPregled v in vozila)
            {
                cbxVozila.Items.Add(v.ID);
            }
            if (cbxVozila.Items.Count == 0)
            {
                cbxVozila.Items.Add($"Nema dostupnih vozila!");
            }
            cbxVozila.Refresh();
            cbxVozila.SelectedItem = cbxVozila.Items[0];
        }

        private void DodajPojedinacnuKartu_Load(object sender, EventArgs e)
        {
            PopulateData();
        }

        private void btnIzaberiParkingMesto_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.IzaberiPM forma = new ParkingServis.Forme.IzaberiPM();
            forma.ShowDialog();
            tbxParkingMesto.Text = forma.PMID;
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            cbxOperater.SelectedIndex = cbxOperater.Items.IndexOf(0);
            cbxVozila.SelectedIndex = cbxVozila.Items.IndexOf(0);
            tbxParkingMesto.Text = "";
            dtpVremeIzlaska.Text = "";
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (cbxOperater.SelectedItem == null)
            {
                MessageBox.Show("Morate izabrati operatera!");
                return;
            }
            if (tbxParkingMesto.Text == "")
            {
                MessageBox.Show("Morate izabrati parking mesto!");
                return;
            }
            if (cbxOperater.SelectedItem == null)
            {
                MessageBox.Show("Morate odabrati vozilo za koje zelite da izadate pojedinacnu kartu!");
                return;
            }
            if (dtpVremeIzlaska.Value <= DateTime.Now)
            {
                MessageBox.Show("Nije postavljeno validno vreme za kartu");
                return;
            }

            pkb.IdOperatera = Int32.Parse(cbxOperater.SelectedItem.ToString());
            pkb.IdParkingMesta = Int32.Parse(tbxParkingMesto.Text);
            pkb.VremeUlaska = DateTime.Now;
            pkb.VremeIzlaska = dtpVremeIzlaska.Value;
            pkb.IdVozila = Int32.Parse(cbxVozila.SelectedItem.ToString());

            if(DTOManager.DodajPojedinacnuKartu(pkb) == false)
            {
                MessageBox.Show("Kategorija vozila ne odgovara parking mestu");
                return;
            }
            MessageBox.Show("Uspesno dodata pojedinacna karta");
            this.Close();
        }
    }
}
