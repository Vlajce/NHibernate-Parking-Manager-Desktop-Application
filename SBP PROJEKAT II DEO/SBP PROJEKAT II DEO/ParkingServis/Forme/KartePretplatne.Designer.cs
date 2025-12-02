namespace ParkingServis.Forme
{
    partial class KartePretplatne
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listaKarata = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumOd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumDo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnObrisiPretplatnuKartu = new System.Windows.Forms.Button();
            this.btnAzurirajPretplatnuKartu = new System.Windows.Forms.Button();
            this.btnDodajPretplatnuKartu = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnOperater = new System.Windows.Forms.Button();
            this.btnVlasnik = new System.Windows.Forms.Button();
            this.btnParkingMesto = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaKarata
            // 
            this.listaKarata.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.DatumOd,
            this.DatumDo});
            this.listaKarata.FullRowSelect = true;
            this.listaKarata.GridLines = true;
            this.listaKarata.HideSelection = false;
            this.listaKarata.Location = new System.Drawing.Point(12, 12);
            this.listaKarata.MultiSelect = false;
            this.listaKarata.Name = "listaKarata";
            this.listaKarata.Size = new System.Drawing.Size(447, 414);
            this.listaKarata.TabIndex = 0;
            this.listaKarata.UseCompatibleStateImageBehavior = false;
            this.listaKarata.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // DatumOd
            // 
            this.DatumOd.Text = "DatumOd";
            this.DatumOd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DatumOd.Width = 200;
            // 
            // DatumDo
            // 
            this.DatumDo.Text = "DatumDo";
            this.DatumDo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DatumDo.Width = 200;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnObrisiPretplatnuKartu);
            this.groupBox1.Controls.Add(this.btnAzurirajPretplatnuKartu);
            this.groupBox1.Controls.Add(this.btnDodajPretplatnuKartu);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(485, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 164);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Manipulacija podacima";
            // 
            // btnObrisiPretplatnuKartu
            // 
            this.btnObrisiPretplatnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiPretplatnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnObrisiPretplatnuKartu.Location = new System.Drawing.Point(18, 119);
            this.btnObrisiPretplatnuKartu.Name = "btnObrisiPretplatnuKartu";
            this.btnObrisiPretplatnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnObrisiPretplatnuKartu.TabIndex = 2;
            this.btnObrisiPretplatnuKartu.Text = "Obrisi";
            this.btnObrisiPretplatnuKartu.UseVisualStyleBackColor = false;
            this.btnObrisiPretplatnuKartu.Click += new System.EventHandler(this.btnObrisiPretplatnuKartu_Click);
            // 
            // btnAzurirajPretplatnuKartu
            // 
            this.btnAzurirajPretplatnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajPretplatnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAzurirajPretplatnuKartu.Location = new System.Drawing.Point(18, 70);
            this.btnAzurirajPretplatnuKartu.Name = "btnAzurirajPretplatnuKartu";
            this.btnAzurirajPretplatnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnAzurirajPretplatnuKartu.TabIndex = 1;
            this.btnAzurirajPretplatnuKartu.Text = "Azuriraj";
            this.btnAzurirajPretplatnuKartu.UseVisualStyleBackColor = false;
            this.btnAzurirajPretplatnuKartu.Click += new System.EventHandler(this.btnAzurirajPretplatnuKartu_Click);
            // 
            // btnDodajPretplatnuKartu
            // 
            this.btnDodajPretplatnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajPretplatnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDodajPretplatnuKartu.Location = new System.Drawing.Point(18, 21);
            this.btnDodajPretplatnuKartu.Name = "btnDodajPretplatnuKartu";
            this.btnDodajPretplatnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnDodajPretplatnuKartu.TabIndex = 0;
            this.btnDodajPretplatnuKartu.Text = "Dodaj";
            this.btnDodajPretplatnuKartu.UseVisualStyleBackColor = false;
            this.btnDodajPretplatnuKartu.Click += new System.EventHandler(this.btnDodajPretplatnuKartu_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnOperater);
            this.groupBox2.Controls.Add(this.btnVlasnik);
            this.groupBox2.Controls.Add(this.btnParkingMesto);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox2.Location = new System.Drawing.Point(485, 208);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 218);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dodatne informacije";
            // 
            // btnOperater
            // 
            this.btnOperater.BackColor = System.Drawing.SystemColors.Info;
            this.btnOperater.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnOperater.Location = new System.Drawing.Point(18, 158);
            this.btnOperater.Name = "btnOperater";
            this.btnOperater.Size = new System.Drawing.Size(161, 33);
            this.btnOperater.TabIndex = 5;
            this.btnOperater.Text = "Operater";
            this.btnOperater.UseVisualStyleBackColor = false;
            this.btnOperater.Click += new System.EventHandler(this.btnOperater_Click);
            // 
            // btnVlasnik
            // 
            this.btnVlasnik.BackColor = System.Drawing.SystemColors.Info;
            this.btnVlasnik.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnVlasnik.Location = new System.Drawing.Point(18, 97);
            this.btnVlasnik.Name = "btnVlasnik";
            this.btnVlasnik.Size = new System.Drawing.Size(161, 33);
            this.btnVlasnik.TabIndex = 4;
            this.btnVlasnik.Text = "Vlasnik";
            this.btnVlasnik.UseVisualStyleBackColor = false;
            this.btnVlasnik.Click += new System.EventHandler(this.btnVlasnik_Click);
            // 
            // btnParkingMesto
            // 
            this.btnParkingMesto.BackColor = System.Drawing.SystemColors.Info;
            this.btnParkingMesto.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnParkingMesto.Location = new System.Drawing.Point(18, 37);
            this.btnParkingMesto.Name = "btnParkingMesto";
            this.btnParkingMesto.Size = new System.Drawing.Size(161, 33);
            this.btnParkingMesto.TabIndex = 3;
            this.btnParkingMesto.Text = "Parking Mesto";
            this.btnParkingMesto.UseVisualStyleBackColor = false;
            this.btnParkingMesto.Click += new System.EventHandler(this.btnParkingMesto_Click);
            // 
            // KartePretplatne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(697, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listaKarata);
            this.Name = "KartePretplatne";
            this.Text = "KartePretplatne";
            this.Load += new System.EventHandler(this.PretplatneKartice_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listaKarata;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader DatumOd;
        private System.Windows.Forms.ColumnHeader DatumDo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAzurirajPretplatnuKartu;
        private System.Windows.Forms.Button btnDodajPretplatnuKartu;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnOperater;
        private System.Windows.Forms.Button btnVlasnik;
        private System.Windows.Forms.Button btnParkingMesto;
        private System.Windows.Forms.Button btnObrisiPretplatnuKartu;
    }
}