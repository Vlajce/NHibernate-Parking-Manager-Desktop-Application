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
    public partial class AzurirajParkingMesto : Form
    {
        ParkingPregled pp;
        public AzurirajParkingMesto()
        {
            InitializeComponent();
        }

        public AzurirajParkingMesto(ParkingPregled pp)
        {
            InitializeComponent();
            this.pp = pp;
            cbxKategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            tbxSprat.Enabled = false;
            tbxStatus.Enabled = false;
            PopulateData();
        }

        private void PopulateData()
        {
            if (pp.Status == 'Z') tbxStatus.Text = "ZAUZETO";
            else tbxStatus.Text = "SLOBODNO";

            tbxSprat.Text = pp.Sprat.ToString();

            cbxKategorija.Items.Clear();
            int index=0, i = 0;
            List<String> kategorije = DTOManager.GetKategorije();
            foreach (String k in kategorije)
            {
                cbxKategorija.Items.Add(k);
                if (String.Equals(k, pp.Kategorija))
                {
                    index = i;
                }
                i++;
            }
            cbxKategorija.Refresh();
            cbxKategorija.SelectedItem = cbxKategorija.Items[index];
        }

        private void btnAzurirajParkingMesto_Click(object sender, EventArgs e)
        {
            if(DTOManager.AzurirajParkingMesto(pp.IDParkingMesta, cbxKategorija.SelectedItem.ToString()) == true)
            {
                MessageBox.Show("Uspesno azuriranje parking mesta!");
            }
            else
            {
                MessageBox.Show("Neuspesno azuriranje parking mesta!");
            }
            this.Close();
        }
    }
}
