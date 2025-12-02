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
    public partial class DodajParkingMesto : Form
    {
        public DodajParkingMesto()
        {
            InitializeComponent();
            cbxSprat.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxKategorije.DropDownStyle = ComboBoxStyle.DropDownList;
            this.PopulateData();
        }

        private void PopulateData()
        {
            cbxSprat.Items.Clear();
            List<int> spratovi = DTOManager.GetSpratovi();
            foreach (int s in spratovi)
            {
                cbxSprat.Items.Add(s);
            }
            cbxSprat.Refresh();
            cbxSprat.SelectedItem = cbxSprat.Items[0];


            cbxKategorije.Items.Clear();
            List<String> kategorije = DTOManager.GetKategorije();
            foreach (String s in kategorije)
            {
                cbxKategorije.Items.Add(s);
            }
            cbxKategorije.Refresh();
            cbxKategorije.SelectedItem = cbxKategorije.Items[0];
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if(DTOManager.DodajParkingMesto(Int32.Parse(cbxSprat.SelectedItem.ToString()),cbxKategorije.SelectedItem.ToString()) == true) //da li da vratimo id i prikazemo u msgboxu?
            {
                MessageBox.Show("Uspesno je dodato parking mesto!");
            }
            else
            {
                MessageBox.Show("Neuspesno dodavanje parking mesta!");
                return;
            }
            this.Close();
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            cbxSprat.SelectedItem = cbxSprat.Items[0];
            cbxKategorije.SelectedItem = cbxKategorije.Items[0];
        }
    }
}
