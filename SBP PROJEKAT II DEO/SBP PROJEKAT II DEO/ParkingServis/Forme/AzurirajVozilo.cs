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
    public partial class AzurirajVozilo : Form
    {

        private VoziloPregled vp;
        public AzurirajVozilo(VoziloPregled vp)
        {
            InitializeComponent();
            this.vp = vp;
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
     
            tbxRegbr.Text = vp.RegBroj;
            tbxMarka.Text = vp.Marka;
            tbxTip.Text = vp.Tip.ToString();
        }

        private void btnAzurirajVozilo_Click(object sender, EventArgs e)
        {
            vp.RegBroj = tbxRegbr.Text;
            vp.Marka = tbxMarka.Text;
            vp.Tip = char.Parse(tbxTip.Text);



            if (DTOManager.AzurirajVozilo(vp) == true)
            {
                MessageBox.Show("Uspesno azuriranje Vozila");
            }
            else
                MessageBox.Show("Neuspesno azuriranje Vozila");

            this.Close();
        }
    }
    }

