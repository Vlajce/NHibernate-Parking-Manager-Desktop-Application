using NHibernate.Cfg.MappingSchema;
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
    public partial class VozilaVlasnika : Form
    {

        public List<VoziloPregled> vPregled;
        public VozilaVlasnika(List<VoziloPregled> vp)
        {
            InitializeComponent();
            this.vPregled = vp;
            PopulateData();
        }

        private void PopulateData()
        {
            listaVozila.Items.Clear();

            foreach (VoziloPregled vp in vPregled)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    vp.ID.ToString(),
                    vp.RegBroj.ToString(),
                    vp.Marka.ToString(),
                    vp.Tip.ToString()
                });

                listaVozila.Items.Add(item);
            }
            listaVozila.Refresh();
        }

        private void btnIzadji_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
