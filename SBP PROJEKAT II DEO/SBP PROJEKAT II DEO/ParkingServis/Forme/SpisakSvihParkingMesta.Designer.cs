namespace ParkingServis.Forme
{
    partial class formParkingMesta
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
            this.listaParkingMesta = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Sprat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Kategorija = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpbxListaParkingMesta = new System.Windows.Forms.GroupBox();
            this.grpboxPodaciOparkingMestu = new System.Windows.Forms.GroupBox();
            this.btnAzurirajParkingMesto = new System.Windows.Forms.Button();
            this.btnObrisiParkingMesto = new System.Windows.Forms.Button();
            this.btnDodajParkingMesto = new System.Windows.Forms.Button();
            this.grpboxPodaciOVozilu = new System.Windows.Forms.GroupBox();
            this.btnPrikaziVozilo = new System.Windows.Forms.Button();
            this.grpboxPodaciOKarti = new System.Windows.Forms.GroupBox();
            this.btnPrikazuKartu = new System.Windows.Forms.Button();
            this.cbxMestaStatus = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxSlobodnaMesta = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbxZauzetaMesta = new System.Windows.Forms.TextBox();
            this.grpbxListaParkingMesta.SuspendLayout();
            this.grpboxPodaciOparkingMestu.SuspendLayout();
            this.grpboxPodaciOVozilu.SuspendLayout();
            this.grpboxPodaciOKarti.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaParkingMesta
            // 
            this.listaParkingMesta.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.Status,
            this.Sprat,
            this.Kategorija});
            this.listaParkingMesta.FullRowSelect = true;
            this.listaParkingMesta.GridLines = true;
            this.listaParkingMesta.HideSelection = false;
            this.listaParkingMesta.Location = new System.Drawing.Point(6, 19);
            this.listaParkingMesta.MultiSelect = false;
            this.listaParkingMesta.Name = "listaParkingMesta";
            this.listaParkingMesta.Size = new System.Drawing.Size(273, 374);
            this.listaParkingMesta.TabIndex = 0;
            this.listaParkingMesta.UseCompatibleStateImageBehavior = false;
            this.listaParkingMesta.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // Status
            // 
            this.Status.Text = "Status";
            this.Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Sprat
            // 
            this.Sprat.Text = "Sprat";
            this.Sprat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Kategorija
            // 
            this.Kategorija.Text = "Kategorija";
            this.Kategorija.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Kategorija.Width = 90;
            // 
            // grpbxListaParkingMesta
            // 
            this.grpbxListaParkingMesta.Controls.Add(this.listaParkingMesta);
            this.grpbxListaParkingMesta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaParkingMesta.ForeColor = System.Drawing.SystemColors.Control;
            this.grpbxListaParkingMesta.Location = new System.Drawing.Point(12, 39);
            this.grpbxListaParkingMesta.Name = "grpbxListaParkingMesta";
            this.grpbxListaParkingMesta.Size = new System.Drawing.Size(285, 399);
            this.grpbxListaParkingMesta.TabIndex = 1;
            this.grpbxListaParkingMesta.TabStop = false;
            this.grpbxListaParkingMesta.Text = "Lista parking mesta";
            // 
            // grpboxPodaciOparkingMestu
            // 
            this.grpboxPodaciOparkingMestu.Controls.Add(this.btnAzurirajParkingMesto);
            this.grpboxPodaciOparkingMestu.Controls.Add(this.btnObrisiParkingMesto);
            this.grpboxPodaciOparkingMestu.Controls.Add(this.btnDodajParkingMesto);
            this.grpboxPodaciOparkingMestu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOparkingMestu.ForeColor = System.Drawing.SystemColors.Control;
            this.grpboxPodaciOparkingMestu.Location = new System.Drawing.Point(312, 12);
            this.grpboxPodaciOparkingMestu.Name = "grpboxPodaciOparkingMestu";
            this.grpboxPodaciOparkingMestu.Size = new System.Drawing.Size(262, 154);
            this.grpboxPodaciOparkingMestu.TabIndex = 2;
            this.grpboxPodaciOparkingMestu.TabStop = false;
            this.grpboxPodaciOparkingMestu.Text = "Podaci o parking mestu";
            // 
            // btnAzurirajParkingMesto
            // 
            this.btnAzurirajParkingMesto.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajParkingMesto.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAzurirajParkingMesto.Location = new System.Drawing.Point(14, 67);
            this.btnAzurirajParkingMesto.Name = "btnAzurirajParkingMesto";
            this.btnAzurirajParkingMesto.Size = new System.Drawing.Size(224, 35);
            this.btnAzurirajParkingMesto.TabIndex = 2;
            this.btnAzurirajParkingMesto.Text = "Azuriraj parking mesto";
            this.btnAzurirajParkingMesto.UseVisualStyleBackColor = false;
            this.btnAzurirajParkingMesto.Click += new System.EventHandler(this.btnAzurirajParkingMesto_Click);
            // 
            // btnObrisiParkingMesto
            // 
            this.btnObrisiParkingMesto.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiParkingMesto.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnObrisiParkingMesto.Location = new System.Drawing.Point(15, 108);
            this.btnObrisiParkingMesto.Name = "btnObrisiParkingMesto";
            this.btnObrisiParkingMesto.Size = new System.Drawing.Size(224, 35);
            this.btnObrisiParkingMesto.TabIndex = 3;
            this.btnObrisiParkingMesto.Text = "Obrisi parking mesto";
            this.btnObrisiParkingMesto.UseVisualStyleBackColor = false;
            this.btnObrisiParkingMesto.Click += new System.EventHandler(this.btnObrisiParkingMesto_Click);
            // 
            // btnDodajParkingMesto
            // 
            this.btnDodajParkingMesto.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajParkingMesto.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDodajParkingMesto.Location = new System.Drawing.Point(14, 26);
            this.btnDodajParkingMesto.Name = "btnDodajParkingMesto";
            this.btnDodajParkingMesto.Size = new System.Drawing.Size(224, 35);
            this.btnDodajParkingMesto.TabIndex = 1;
            this.btnDodajParkingMesto.Text = "Dodaj parking mesto";
            this.btnDodajParkingMesto.UseVisualStyleBackColor = false;
            this.btnDodajParkingMesto.Click += new System.EventHandler(this.btnDodajParkingMesto_Click);
            // 
            // grpboxPodaciOVozilu
            // 
            this.grpboxPodaciOVozilu.Controls.Add(this.btnPrikaziVozilo);
            this.grpboxPodaciOVozilu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOVozilu.ForeColor = System.Drawing.SystemColors.Control;
            this.grpboxPodaciOVozilu.Location = new System.Drawing.Point(312, 172);
            this.grpboxPodaciOVozilu.Name = "grpboxPodaciOVozilu";
            this.grpboxPodaciOVozilu.Size = new System.Drawing.Size(257, 63);
            this.grpboxPodaciOVozilu.TabIndex = 3;
            this.grpboxPodaciOVozilu.TabStop = false;
            this.grpboxPodaciOVozilu.Text = "Podaci o vozilu";
            // 
            // btnPrikaziVozilo
            // 
            this.btnPrikaziVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnPrikaziVozilo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPrikaziVozilo.Location = new System.Drawing.Point(23, 19);
            this.btnPrikaziVozilo.Name = "btnPrikaziVozilo";
            this.btnPrikaziVozilo.Size = new System.Drawing.Size(216, 35);
            this.btnPrikaziVozilo.TabIndex = 4;
            this.btnPrikaziVozilo.Text = "Prikazi vozilo";
            this.btnPrikaziVozilo.UseVisualStyleBackColor = false;
            this.btnPrikaziVozilo.Click += new System.EventHandler(this.btnPrikaziVozilo_Click);
            // 
            // grpboxPodaciOKarti
            // 
            this.grpboxPodaciOKarti.Controls.Add(this.btnPrikazuKartu);
            this.grpboxPodaciOKarti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOKarti.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpboxPodaciOKarti.Location = new System.Drawing.Point(312, 241);
            this.grpboxPodaciOKarti.Name = "grpboxPodaciOKarti";
            this.grpboxPodaciOKarti.Size = new System.Drawing.Size(257, 60);
            this.grpboxPodaciOKarti.TabIndex = 4;
            this.grpboxPodaciOKarti.TabStop = false;
            this.grpboxPodaciOKarti.Text = "Podaci o karti";
            // 
            // btnPrikazuKartu
            // 
            this.btnPrikazuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnPrikazuKartu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPrikazuKartu.Location = new System.Drawing.Point(18, 19);
            this.btnPrikazuKartu.Name = "btnPrikazuKartu";
            this.btnPrikazuKartu.Size = new System.Drawing.Size(217, 35);
            this.btnPrikazuKartu.TabIndex = 5;
            this.btnPrikazuKartu.Text = "Prikazi kartu";
            this.btnPrikazuKartu.UseVisualStyleBackColor = false;
            this.btnPrikazuKartu.Click += new System.EventHandler(this.btnPrikazuKartu_Click);
            // 
            // cbxMestaStatus
            // 
            this.cbxMestaStatus.FormattingEnabled = true;
            this.cbxMestaStatus.Location = new System.Drawing.Point(146, 16);
            this.cbxMestaStatus.Name = "cbxMestaStatus";
            this.cbxMestaStatus.Size = new System.Drawing.Size(121, 21);
            this.cbxMestaStatus.TabIndex = 0;
            this.cbxMestaStatus.SelectedIndexChanged += new System.EventHandler(this.cbxMestaStatus_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(15, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "Prikazi parking mesta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(332, 319);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Ukupan broj slobodnih mesta:";
            // 
            // tbxSlobodnaMesta
            // 
            this.tbxSlobodnaMesta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxSlobodnaMesta.Location = new System.Drawing.Point(382, 338);
            this.tbxSlobodnaMesta.Name = "tbxSlobodnaMesta";
            this.tbxSlobodnaMesta.Size = new System.Drawing.Size(100, 21);
            this.tbxSlobodnaMesta.TabIndex = 6;
            this.tbxSlobodnaMesta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(332, 389);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(201, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Ukupan broj zauzetih mesta:";
            // 
            // tbxZauzetaMesta
            // 
            this.tbxZauzetaMesta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxZauzetaMesta.Location = new System.Drawing.Point(382, 408);
            this.tbxZauzetaMesta.Name = "tbxZauzetaMesta";
            this.tbxZauzetaMesta.Size = new System.Drawing.Size(100, 21);
            this.tbxZauzetaMesta.TabIndex = 7;
            this.tbxZauzetaMesta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // formParkingMesta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(583, 461);
            this.Controls.Add(this.tbxZauzetaMesta);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbxSlobodnaMesta);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxMestaStatus);
            this.Controls.Add(this.grpboxPodaciOKarti);
            this.Controls.Add(this.grpboxPodaciOVozilu);
            this.Controls.Add(this.grpboxPodaciOparkingMestu);
            this.Controls.Add(this.grpbxListaParkingMesta);
            this.Name = "formParkingMesta";
            this.Text = "Parking Mesta";
            this.Load += new System.EventHandler(this.formParkingMesta_Load);
            this.grpbxListaParkingMesta.ResumeLayout(false);
            this.grpboxPodaciOparkingMestu.ResumeLayout(false);
            this.grpboxPodaciOVozilu.ResumeLayout(false);
            this.grpboxPodaciOKarti.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listaParkingMesta;
        private System.Windows.Forms.GroupBox grpbxListaParkingMesta;
        private System.Windows.Forms.GroupBox grpboxPodaciOparkingMestu;
        private System.Windows.Forms.Button btnObrisiParkingMesto;
        private System.Windows.Forms.Button btnDodajParkingMesto;
        private System.Windows.Forms.GroupBox grpboxPodaciOVozilu;
        private System.Windows.Forms.Button btnPrikaziVozilo;
        private System.Windows.Forms.GroupBox grpboxPodaciOKarti;
        private System.Windows.Forms.Button btnPrikazuKartu;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.ColumnHeader Sprat;
        private System.Windows.Forms.ColumnHeader Kategorija;
        private System.Windows.Forms.Button btnAzurirajParkingMesto;
        private System.Windows.Forms.ComboBox cbxMestaStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxSlobodnaMesta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbxZauzetaMesta;
    }
}