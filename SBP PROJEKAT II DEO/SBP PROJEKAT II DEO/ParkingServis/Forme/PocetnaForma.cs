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
    public partial class PocetnaForma : Form
    {
        public PocetnaForma()
        {
            InitializeComponent();
        }

        private void cmdSpisakSvihParkingMesta_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.formParkingMesta forma = new ParkingServis.Forme.formParkingMesta();
            forma.ShowDialog();
        }

        private void cmdSpisakSvihZaposlenih_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.SpisakSvihZaposlenih forma = new ParkingServis.Forme.SpisakSvihZaposlenih();
            forma.ShowDialog();
        }

        private void btnKarte_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.Karte forma = new ParkingServis.Forme.Karte();
            forma.ShowDialog();
        }

        private void cmdSpisakSvihVlasnika_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.SpisakSvihVlasnika forma = new ParkingServis.Forme.SpisakSvihVlasnika();
            forma.ShowDialog();
        }

        private void cmdSpisakSvihVozila_Click(object sender, EventArgs e)
        {
            ParkingServis.Forme.SpisakSvihVozila forma = new ParkingServis.Forme.SpisakSvihVozila();
            forma.ShowDialog();
        }
    }
}
