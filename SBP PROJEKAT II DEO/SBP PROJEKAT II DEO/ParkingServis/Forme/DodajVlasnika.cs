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
    public partial class DodajVlasnika : Form
    {

        public DodajVlasnika()
        {
            InitializeComponent();
            cbxVozila.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void PopulateInfo()
        {

            cbxVozila.Items.Clear();
            IEnumerable<VoziloPregled> vozila = DTOManager.GetVozilaBezVlasnika();
            foreach (VoziloPregled v in vozila)
            {
                cbxVozila.Items.Add(v.ID);
            }
            if (cbxVozila.Items.Count == 0)
            {
                cbxVozila.Items.Add($"Nema vozila bez vlasnika!");
            }
            cbxVozila.Refresh();
            cbxVozila.SelectedItem = cbxVozila.Items[0];
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            tbxJMBG.Text = "";
            tbxIme.Text = "";
            tbxPrezime.Text = "";
            dtpDatumRodj.Text = "";
            cbxVozila.SelectedIndex = cbxVozila.Items.IndexOf(0);
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (DTOManager.DodajVlasnika(tbxJMBG.Text, tbxIme.Text, tbxPrezime.Text, dtpDatumRodj.Value, Int32.Parse(cbxVozila.SelectedItem.ToString())) == true)
            {
                MessageBox.Show("Uspesno je dodat Vlasnik!");
            }
            else
            {
                MessageBox.Show("Neuspesno dodavanje Vlasnika!");
                return;
            }
            this.Close();
        }

        private void btnDodajVozilo_Click(object sender, EventArgs e)
        {
            DodajVozilo forma = new DodajVozilo();
            forma.ShowDialog();
        }

        private void DodajVlasnika_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }
    }
}
