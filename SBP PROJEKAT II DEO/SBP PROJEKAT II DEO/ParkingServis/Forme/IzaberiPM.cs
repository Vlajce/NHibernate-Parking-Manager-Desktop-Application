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
    public partial class IzaberiPM : Form
    {
        
        private string pmid;

        public IzaberiPM()
        {
            InitializeComponent();
        }

        private void IzaberiPM_Load_1(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaSlobodnihPM.Items.Clear();

            List<ParkingPregled> slobodna = DTOManager.GetSlobodnaParkingMestaInfo();

            foreach (ParkingPregled pp in slobodna)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    pp.IDParkingMesta.ToString(),
                    pp.Sprat.ToString(),
                    pp.Kategorija.ToString()
                });

                listaSlobodnihPM.Items.Add(item);
            }
            listaSlobodnihPM.Refresh();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnZauzmi_Click(object sender, EventArgs e)
        {
            if (listaSlobodnihPM.SelectedItems.Count == 0)
            {
                MessageBox.Show("Odaberite parking mesto");
                return;
            }
            this.pmid = listaSlobodnihPM.SelectedItems[0].SubItems[0].Text;
            this.Close();
        }

        public string PMID 
        {   
            get { return pmid; }
        }
    }
}
