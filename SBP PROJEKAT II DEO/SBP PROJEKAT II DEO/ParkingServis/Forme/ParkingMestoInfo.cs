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

 
    public partial class ParkingMestoInfo : Form
    {
        public ParkingPregled pPregled;

        public ParkingMestoInfo()
        {
            InitializeComponent();
        }

        public ParkingMestoInfo(ParkingPregled pp)
        {
           
            InitializeComponent();
            this.pPregled = pp;
            PopulateData();
        }

        private void PopulateData()
        {
            tbxID.Text = pPregled.IDParkingMesta.ToString();
            tbxID.Enabled = false;
            tbxSprat.Text = pPregled.Sprat.ToString();
            tbxSprat.Enabled = false;
            tbxKategorija.Text = pPregled.Kategorija.ToString();
            tbxKategorija.Enabled = false;
        }

        private void btnIzadji_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
