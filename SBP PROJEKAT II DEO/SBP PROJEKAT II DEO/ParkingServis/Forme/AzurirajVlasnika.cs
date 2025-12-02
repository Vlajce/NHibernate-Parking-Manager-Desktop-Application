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
    public partial class AzurirajVlasnika : Form
    {
        private VlasnikPregled vp;
        public AzurirajVlasnika(VlasnikPregled vp)
        {
            InitializeComponent();
            this.vp = vp;
            this.PopulateInfo();
            tbxJMBG.Enabled = false;
            dtpDatumRodj.Enabled = false;
        }

        private void PopulateInfo()
        {
            dtpDatumRodj.Value = vp.DatumRodjenja;
            tbxJMBG.Text = vp.JMBG;
            tbxIme.Text = vp.LicnoIme;
            tbxPrezime.Text = vp.Prezime;
        }

        private void btnAzurirajVlasnika_Click(object sender, EventArgs e)
        {
            if (dtpDatumRodj.Value >= DateTime.Now)
            {
                MessageBox.Show("Nije postavljen validan datum rodjenja za vlasnika");
                return;
            }

            vp.DatumRodjenja = dtpDatumRodj.Value;
            vp.JMBG = tbxJMBG.Text;
            vp.LicnoIme = tbxIme.Text;
            vp.Prezime = tbxPrezime.Text;

            if (DTOManager.AzurirajVlasnika(vp) == true)
            {
                MessageBox.Show("Uspesno azuriranje Vlasnika");
            }
            else
                MessageBox.Show("Neuspesno azuriranje Vlasnika");

            this.Close();
        }
    }
}
