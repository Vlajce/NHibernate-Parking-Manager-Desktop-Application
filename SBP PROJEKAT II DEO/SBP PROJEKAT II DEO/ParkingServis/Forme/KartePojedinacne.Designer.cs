namespace ParkingServis.Forme
{
    partial class KartePojedinacne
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
            this.VremeUlaska = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.VremeIzlaska = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnObrisiPojedinacnuKartu = new System.Windows.Forms.Button();
            this.btnAzurirajPojedinacnuKartu = new System.Windows.Forms.Button();
            this.btnDodajPojedinacnuKartu = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnOperater = new System.Windows.Forms.Button();
            this.btnVozilo = new System.Windows.Forms.Button();
            this.btnParkingMesto = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaKarata
            // 
            this.listaKarata.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.VremeUlaska,
            this.VremeIzlaska});
            this.listaKarata.FullRowSelect = true;
            this.listaKarata.GridLines = true;
            this.listaKarata.HideSelection = false;
            this.listaKarata.Location = new System.Drawing.Point(12, 12);
            this.listaKarata.MultiSelect = false;
            this.listaKarata.Name = "listaKarata";
            this.listaKarata.Size = new System.Drawing.Size(456, 414);
            this.listaKarata.TabIndex = 1;
            this.listaKarata.UseCompatibleStateImageBehavior = false;
            this.listaKarata.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // VremeUlaska
            // 
            this.VremeUlaska.Text = "Vreme Ulaska";
            this.VremeUlaska.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.VremeUlaska.Width = 200;
            // 
            // VremeIzlaska
            // 
            this.VremeIzlaska.Text = "Vreme Izlaska";
            this.VremeIzlaska.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.VremeIzlaska.Width = 200;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnObrisiPojedinacnuKartu);
            this.groupBox1.Controls.Add(this.btnAzurirajPojedinacnuKartu);
            this.groupBox1.Controls.Add(this.btnDodajPojedinacnuKartu);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(485, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 164);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Manipulacija podacima";
            // 
            // btnObrisiPojedinacnuKartu
            // 
            this.btnObrisiPojedinacnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiPojedinacnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnObrisiPojedinacnuKartu.Location = new System.Drawing.Point(18, 119);
            this.btnObrisiPojedinacnuKartu.Name = "btnObrisiPojedinacnuKartu";
            this.btnObrisiPojedinacnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnObrisiPojedinacnuKartu.TabIndex = 2;
            this.btnObrisiPojedinacnuKartu.Text = "Obrisi";
            this.btnObrisiPojedinacnuKartu.UseVisualStyleBackColor = false;
            this.btnObrisiPojedinacnuKartu.Click += new System.EventHandler(this.btnObrisiPojedinacnuKartu_Click);
            // 
            // btnAzurirajPojedinacnuKartu
            // 
            this.btnAzurirajPojedinacnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajPojedinacnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAzurirajPojedinacnuKartu.Location = new System.Drawing.Point(18, 70);
            this.btnAzurirajPojedinacnuKartu.Name = "btnAzurirajPojedinacnuKartu";
            this.btnAzurirajPojedinacnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnAzurirajPojedinacnuKartu.TabIndex = 1;
            this.btnAzurirajPojedinacnuKartu.Text = "Azuriraj";
            this.btnAzurirajPojedinacnuKartu.UseVisualStyleBackColor = false;
            this.btnAzurirajPojedinacnuKartu.Click += new System.EventHandler(this.btnAzurirajPojedinacnuKartu_Click);
            // 
            // btnDodajPojedinacnuKartu
            // 
            this.btnDodajPojedinacnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajPojedinacnuKartu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDodajPojedinacnuKartu.Location = new System.Drawing.Point(18, 21);
            this.btnDodajPojedinacnuKartu.Name = "btnDodajPojedinacnuKartu";
            this.btnDodajPojedinacnuKartu.Size = new System.Drawing.Size(161, 33);
            this.btnDodajPojedinacnuKartu.TabIndex = 0;
            this.btnDodajPojedinacnuKartu.Text = "Dodaj";
            this.btnDodajPojedinacnuKartu.UseVisualStyleBackColor = false;
            this.btnDodajPojedinacnuKartu.Click += new System.EventHandler(this.btnDodajPojedinacnuKartu_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnOperater);
            this.groupBox2.Controls.Add(this.btnVozilo);
            this.groupBox2.Controls.Add(this.btnParkingMesto);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox2.Location = new System.Drawing.Point(485, 208);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 218);
            this.groupBox2.TabIndex = 3;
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
            // btnVozilo
            // 
            this.btnVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnVozilo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnVozilo.Location = new System.Drawing.Point(18, 97);
            this.btnVozilo.Name = "btnVozilo";
            this.btnVozilo.Size = new System.Drawing.Size(161, 33);
            this.btnVozilo.TabIndex = 4;
            this.btnVozilo.Text = "Vozilo";
            this.btnVozilo.UseVisualStyleBackColor = false;
            this.btnVozilo.Click += new System.EventHandler(this.btnVozilo_Click);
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
            // KartePojedinacne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(697, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listaKarata);
            this.Name = "KartePojedinacne";
            this.Text = "KartePojedinacne";
            this.Load += new System.EventHandler(this.KartePojedinacne_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listaKarata;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader VremeUlaska;
        private System.Windows.Forms.ColumnHeader VremeIzlaska;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnObrisiPojedinacnuKartu;
        private System.Windows.Forms.Button btnAzurirajPojedinacnuKartu;
        private System.Windows.Forms.Button btnDodajPojedinacnuKartu;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnOperater;
        private System.Windows.Forms.Button btnVozilo;
        private System.Windows.Forms.Button btnParkingMesto;
    }
}