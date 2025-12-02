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
    public partial class DodajVlasnikuVozilo : Form
    {
        VlasnikPregled vlasnik;
        public DodajVlasnikuVozilo()
        {
            InitializeComponent();
        }

        public DodajVlasnikuVozilo(VlasnikPregled v)
        {
            InitializeComponent();
            vlasnik = v;
        }

        private void cmdDodajVozilo_Click(object sender, EventArgs e)
        {
            if (listaVozila.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite vozilo koje zelite da dodate vlasniku!");
                return;
            }
            int voziloID = Int32.Parse(listaVozila.SelectedItems[0].SubItems[0].Text);
            if (DTOManager.DodajVlasnikuVozilo(vlasnik.ID, voziloID) == true)
            { 
                MessageBox.Show("Uspesno je dodato vlasniku vozilo!");
            }
            else
            {
                MessageBox.Show("Neuspesno dodavanje Vozila vlasniku!");
                return;
            }
            this.PopulateInfo();
            this.Close();
        }

        private void DodajVlasnikuVozilo_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaVozila.Items.Clear();

            IEnumerable<VoziloPregled> vozila = DTOManager.GetVozilaBezVlasnika();

            foreach (VoziloPregled vp in vozila)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    vp.ID.ToString(),
                    vp.RegBroj.ToString(),
                    vp.Marka.ToString(),
                    vp.Tip.ToString(),
                });

                listaVozila.Items.Add(item);
            }
            listaVozila.Refresh();
        }
    }
}
