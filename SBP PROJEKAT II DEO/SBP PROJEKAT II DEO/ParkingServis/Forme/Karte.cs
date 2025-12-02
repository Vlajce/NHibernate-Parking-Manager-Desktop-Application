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
    public partial class Karte : Form
    {
        public Karte()
        {
            InitializeComponent();
        }

        private void btnPretplatneKarte_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.KartePretplatne forma = new ParkingServis.Forme.KartePretplatne();
            forma.ShowDialog();
        }

        private void btnPojedinacneKarte_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.KartePojedinacne forma = new ParkingServis.Forme.KartePojedinacne();
            forma.ShowDialog();
        }
    }
}
