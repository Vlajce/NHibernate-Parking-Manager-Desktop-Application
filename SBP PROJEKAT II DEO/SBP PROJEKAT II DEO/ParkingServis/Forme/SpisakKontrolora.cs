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
    public partial class formSpisakKontrolora : Form
    {
        public formSpisakKontrolora()
        {
            InitializeComponent();
        }

        private void formSpisakKontrolora_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            listaKontrolora.Items.Clear();
            List<KontrolorPregled> kontrolori = DTOManager.GetKontroloriInfo();

            foreach (KontrolorPregled op in kontrolori)
            {
                ListViewItem item = new ListViewItem(new String[]
                {
                    op.ID.ToString(),
                    op.Ime.ToString(),
                    op.Prezime.ToString(),
                    op.DatumOd.ToString(),
                    op.DatumDo.ToString()
                });

                listaKontrolora.Items.Add(item);
            }
            listaKontrolora.Refresh();
        }

        private void btnIzadji_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
