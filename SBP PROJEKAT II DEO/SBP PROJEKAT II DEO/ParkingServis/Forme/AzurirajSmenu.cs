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
    public partial class AzurirajSmenu : Form
    {
        public SmenaBasic sb;
        public AzurirajSmenu()
        {
            InitializeComponent();
        }

        public AzurirajSmenu(SmenaBasic smenaBasic)
        {
            InitializeComponent();
            sb = smenaBasic;
            cbxKontrolori.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void AzurirajSmenu_Load(object sender, EventArgs e)
        {
            this.PopulateInfo();
        }

        private void PopulateInfo()
        {
            dtpVremeOd.Value = sb.VremeOd;
            dtpVremeDo.Value = sb.VremeDo;
            dtpDatumOd.Value = sb.DatumOd;
            dtpDatumDo.Value = sb.DatumDo;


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
            cbxKontrolori.SelectedItem = sb.IdKontrolora;
        }

        private void btnAzurirajSmenu_Click(object sender, EventArgs e)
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
            sb.DatumOd = dtpDatumOd.Value;
            sb.DatumDo = dtpDatumDo.Value;
            sb.IdKontrolora = Int32.Parse(cbxKontrolori.SelectedItem.ToString());

            DTOManager.AzurirajSmenu(sb);
            MessageBox.Show("Uspesno azuriranje smene!");
            this.Close();
        }
    }
}
