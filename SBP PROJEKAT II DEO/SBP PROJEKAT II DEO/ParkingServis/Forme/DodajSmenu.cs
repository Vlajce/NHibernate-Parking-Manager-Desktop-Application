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
    public partial class DodajSmenu : Form
    {
        public SmenaBasic sb;
        public DodajSmenu()
        {
            InitializeComponent();
            sb = new SmenaBasic();
            cbxKontrolori.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void DodajSmenu_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            cbxKontrolori.Items.Clear();
            IEnumerable<OperaterPregled> operateri = DTOManager.GetOperateriInfo();
            foreach (OperaterPregled o in operateri)
            {
                cbxKontrolori.Items.Add(o.ID);
            }
            if (cbxKontrolori.Items.Count == 0)
            {
                cbxKontrolori.Items.Add("Nema dostupnih operatera!");
            }
            cbxKontrolori.Refresh();
            cbxKontrolori.SelectedItem = cbxKontrolori.Items[0];
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            dtpVremeOd.Text = "";
            dtpVremeDo.Text = "";
            dtpDatumOd.Text = "";
            dtpDatumDo.Text = "";
            cbxKontrolori.SelectedItem = cbxKontrolori.Items[0];
        }

        private void btnDodajSmenu_Click(object sender, EventArgs e)
        {
            if (cbxKontrolori.SelectedItem == null)
            {
                MessageBox.Show("Morate izabrati operatera!");
                return;
            }
            if (dtpVremeOd.Value >= dtpVremeDo.Value)
            {
                MessageBox.Show("Nije postavljeno validno vreme za smenu!");
                return;
            }
            if (dtpDatumOd.Value >= dtpDatumDo.Value)
            {
                MessageBox.Show("Nije postavljeno validan datum za kontrolora!");
                return;
            }

            sb.VremeOd = dtpVremeOd.Value;
            sb.VremeDo = dtpDatumDo.Value;
            sb.DatumDo = dtpDatumDo.Value;
            sb.DatumOd = dtpDatumOd.Value;
            sb.IdKontrolora = Int32.Parse(cbxKontrolori.SelectedItem.ToString());

            DTOManager.DodajSmenu(sb);

            MessageBox.Show("Uspesno dodata nova smena!");
            this.Close();
        }

    }
}
