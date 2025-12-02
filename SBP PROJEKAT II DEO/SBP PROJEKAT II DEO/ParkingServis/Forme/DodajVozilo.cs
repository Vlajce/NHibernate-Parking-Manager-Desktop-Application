using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ParkingServis.Forme
{
    public partial class DodajVozilo : Form
    {
        public DodajVozilo()
        {
            InitializeComponent();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (DTOManager.DodajVozilo(tbxRegbr.Text, tbxMarka.Text,char.Parse(tbxTip.Text)) == true) 
            {
                MessageBox.Show("Uspesno je dodato vozilo!");
            }
            else
            {
                MessageBox.Show("Neuspesno dodavanje vozila!");
                return;
            }
            this.Close();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            tbxRegbr.Text = "";
            tbxMarka.Text = "";
            tbxTip.Text = "";

        }

        private void tbxTip_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !("ABC".Contains(e.KeyChar)))
            {
                e.Handled = true;
            }
        }
    }
}
