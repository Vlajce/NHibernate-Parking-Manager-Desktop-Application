using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ParkingServis.Forme
{

  
    public partial class DodajPretplatnuKartu : Form
    {
        PretplatnaKartaBasic pkb;
     
        public DodajPretplatnuKartu()
        {
            InitializeComponent();
            pkb = new PretplatnaKartaBasic();
            cbxOperater.DropDownStyle = ComboBoxStyle.DropDownList;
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
            if (DTOManager.VlasnikProvera(tbxVlasnikJMBG.Text) == false)
            {
                MessageBox.Show("Ne postoji u bazi vlasnik sa datim jmbg-om");
                return;
            }
            if (dtpDatumOd.Value >= dtpDatumDo.Value || dtpDatumDo.Value <= DateTime.Now || dtpDatumOd.Value < DateTime.Now)
            {
                MessageBox.Show("Nije postavljeno validno vreme za kartu");
                return;
            }

            pkb.VlasnikJMBG = tbxVlasnikJMBG.Text;
            pkb.DatumOd = dtpDatumOd.Value;
            pkb.DatumDo = dtpDatumDo.Value;
            pkb.IdParkingMesta = Int32.Parse(tbxParkingMesto.Text);
            pkb.IdOperatera = Int32.Parse(cbxOperater.SelectedItem.ToString());

            DTOManager.DodajPretplatnuKartu(pkb);
  
            MessageBox.Show("Uspesno dodata PRETPLATNA karta");
            this.Close();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            cbxOperater.SelectedIndex = cbxOperater.Items.IndexOf(0);
            tbxParkingMesto.Text = "";
            tbxVlasnikJMBG.Text = "";
            dtpDatumOd.Text = "";
            dtpDatumDo.Text = "";
        }

        private void btnIzaberiParkingMesto_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.IzaberiPM forma = new ParkingServis.Forme.IzaberiPM();
            forma.ShowDialog();
            tbxParkingMesto.Text = forma.PMID;
        }

        private void DodajPretplatnuKartu_Load_1(object sender, EventArgs e)
        {
            PopulateData();
        }
    }
}
