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
    public partial class DodajOperatera : Form
    {
        OperaterBasic operater;

        public DodajOperatera()
        {
            InitializeComponent();
            operater = new OperaterBasic();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            tbxIme.Text = "";
            tbxJMBG.Text = "";
            tbxPrezime.Text = "";
            dtpDatumRodj.Value = DateTime.Now;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            this.operater.JMBG = tbxJMBG.Text;
            this.operater.LicnoIme = tbxIme.Text;
            this.operater.Prezime = tbxPrezime.Text;
            this.operater.DatumRodjenja = dtpDatumRodj.Value;

            if (DTOManager.OperaterProvera(tbxJMBG.Text))
            {
                MessageBox.Show("Oprater sa datim JMBG-om vec postoji!");
                return;
            }
            if ( dtpDatumRodj.Value > DateTime.Now)
            {
                MessageBox.Show("Ne mozete izabrati zadati datum!");
                return;
            }

            DTOManager.DodajOperatera(operater);
            MessageBox.Show("Uspesno dodavanje novog operatera!");
            this.Close();
        }

        private void tbxJMBG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void tbxIme_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void tbxPrezime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
