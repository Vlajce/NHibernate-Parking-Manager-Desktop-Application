namespace ParkingServis.Forme
{
    partial class formSpisakSmena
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
            this.listaSmena = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.VremeOd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.VremeDo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grpboxPodaciOperateri = new System.Windows.Forms.GroupBox();
            this.btnObrisiSmenu = new System.Windows.Forms.Button();
            this.btnAzurirajSmenu = new System.Windows.Forms.Button();
            this.btnDodajSmenu = new System.Windows.Forms.Button();
            this.btnPrikaziKontrolora = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnOtpustiOperatera = new System.Windows.Forms.Button();
            this.btnZaposliOperatera = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.grpboxPodaciOperateri.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaSmena
            // 
            this.listaSmena.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.VremeOd,
            this.VremeDo});
            this.listaSmena.FullRowSelect = true;
            this.listaSmena.GridLines = true;
            this.listaSmena.HideSelection = false;
            this.listaSmena.Location = new System.Drawing.Point(4, 16);
            this.listaSmena.Margin = new System.Windows.Forms.Padding(2);
            this.listaSmena.Name = "listaSmena";
            this.listaSmena.Size = new System.Drawing.Size(389, 333);
            this.listaSmena.TabIndex = 0;
            this.listaSmena.UseCompatibleStateImageBehavior = false;
            this.listaSmena.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // VremeOd
            // 
            this.VremeOd.Text = "VremeOd";
            this.VremeOd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.VremeOd.Width = 160;
            // 
            // VremeDo
            // 
            this.VremeDo.Text = "Vreme Do";
            this.VremeDo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.VremeDo.Width = 160;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listaSmena);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Location = new System.Drawing.Point(8, 8);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(398, 360);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Spisak smena";
            // 
            // grpboxPodaciOperateri
            // 
            this.grpboxPodaciOperateri.Controls.Add(this.btnObrisiSmenu);
            this.grpboxPodaciOperateri.Controls.Add(this.btnAzurirajSmenu);
            this.grpboxPodaciOperateri.Controls.Add(this.btnDodajSmenu);
            this.grpboxPodaciOperateri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOperateri.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpboxPodaciOperateri.Location = new System.Drawing.Point(422, 8);
            this.grpboxPodaciOperateri.Name = "grpboxPodaciOperateri";
            this.grpboxPodaciOperateri.Size = new System.Drawing.Size(213, 154);
            this.grpboxPodaciOperateri.TabIndex = 5;
            this.grpboxPodaciOperateri.TabStop = false;
            this.grpboxPodaciOperateri.Text = "Upravljanje smenama";
            // 
            // btnObrisiSmenu
            // 
            this.btnObrisiSmenu.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiSmenu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnObrisiSmenu.Location = new System.Drawing.Point(17, 108);
            this.btnObrisiSmenu.Name = "btnObrisiSmenu";
            this.btnObrisiSmenu.Size = new System.Drawing.Size(176, 35);
            this.btnObrisiSmenu.TabIndex = 2;
            this.btnObrisiSmenu.Text = "Obrisi";
            this.btnObrisiSmenu.UseVisualStyleBackColor = false;
            this.btnObrisiSmenu.Click += new System.EventHandler(this.btnObrisiSmenu_Click);
            // 
            // btnAzurirajSmenu
            // 
            this.btnAzurirajSmenu.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajSmenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAzurirajSmenu.Location = new System.Drawing.Point(17, 67);
            this.btnAzurirajSmenu.Name = "btnAzurirajSmenu";
            this.btnAzurirajSmenu.Size = new System.Drawing.Size(176, 35);
            this.btnAzurirajSmenu.TabIndex = 1;
            this.btnAzurirajSmenu.Text = "Azuriraj";
            this.btnAzurirajSmenu.UseVisualStyleBackColor = false;
            this.btnAzurirajSmenu.Click += new System.EventHandler(this.btnAzurirajSmenu_Click);
            // 
            // btnDodajSmenu
            // 
            this.btnDodajSmenu.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajSmenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDodajSmenu.Location = new System.Drawing.Point(17, 26);
            this.btnDodajSmenu.Name = "btnDodajSmenu";
            this.btnDodajSmenu.Size = new System.Drawing.Size(176, 35);
            this.btnDodajSmenu.TabIndex = 0;
            this.btnDodajSmenu.Text = "Dodaj";
            this.btnDodajSmenu.UseMnemonic = false;
            this.btnDodajSmenu.UseVisualStyleBackColor = false;
            this.btnDodajSmenu.Click += new System.EventHandler(this.btnDodajSmenu_Click);
            // 
            // btnPrikaziKontrolora
            // 
            this.btnPrikaziKontrolora.BackColor = System.Drawing.SystemColors.Info;
            this.btnPrikaziKontrolora.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPrikaziKontrolora.Location = new System.Drawing.Point(17, 18);
            this.btnPrikaziKontrolora.Name = "btnPrikaziKontrolora";
            this.btnPrikaziKontrolora.Size = new System.Drawing.Size(176, 35);
            this.btnPrikaziKontrolora.TabIndex = 3;
            this.btnPrikaziKontrolora.Text = "Prikazi kontrolora";
            this.btnPrikaziKontrolora.UseMnemonic = false;
            this.btnPrikaziKontrolora.UseVisualStyleBackColor = false;
            this.btnPrikaziKontrolora.Click += new System.EventHandler(this.btnPrikaziKontrolora_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnPrikaziKontrolora);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox2.Location = new System.Drawing.Point(422, 174);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(213, 65);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kontrolor";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnOtpustiOperatera);
            this.groupBox3.Controls.Add(this.btnZaposliOperatera);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox3.Location = new System.Drawing.Point(423, 254);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(213, 114);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Radni odnos";
            // 
            // btnOtpustiOperatera
            // 
            this.btnOtpustiOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnOtpustiOperatera.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnOtpustiOperatera.Location = new System.Drawing.Point(17, 68);
            this.btnOtpustiOperatera.Name = "btnOtpustiOperatera";
            this.btnOtpustiOperatera.Size = new System.Drawing.Size(176, 35);
            this.btnOtpustiOperatera.TabIndex = 5;
            this.btnOtpustiOperatera.Text = "Otpusti operatera";
            this.btnOtpustiOperatera.UseMnemonic = false;
            this.btnOtpustiOperatera.UseVisualStyleBackColor = false;
            this.btnOtpustiOperatera.Click += new System.EventHandler(this.btnOtpustiOperatera_Click);
            // 
            // btnZaposliOperatera
            // 
            this.btnZaposliOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnZaposliOperatera.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnZaposliOperatera.Location = new System.Drawing.Point(17, 20);
            this.btnZaposliOperatera.Name = "btnZaposliOperatera";
            this.btnZaposliOperatera.Size = new System.Drawing.Size(176, 35);
            this.btnZaposliOperatera.TabIndex = 4;
            this.btnZaposliOperatera.Text = "Zaposli operatera";
            this.btnZaposliOperatera.UseMnemonic = false;
            this.btnZaposliOperatera.UseVisualStyleBackColor = false;
            this.btnZaposliOperatera.Click += new System.EventHandler(this.btnZaposliOperatera_Click);
            // 
            // formSpisakSmena
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(654, 378);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.grpboxPodaciOperateri);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "formSpisakSmena";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "Spisak Smena";
            this.Load += new System.EventHandler(this.formSpisakSmena_Load);
            this.groupBox1.ResumeLayout(false);
            this.grpboxPodaciOperateri.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listaSmena;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader VremeOd;
        private System.Windows.Forms.ColumnHeader VremeDo;
        private System.Windows.Forms.GroupBox grpboxPodaciOperateri;
        private System.Windows.Forms.Button btnObrisiSmenu;
        private System.Windows.Forms.Button btnAzurirajSmenu;
        private System.Windows.Forms.Button btnDodajSmenu;
        private System.Windows.Forms.Button btnPrikaziKontrolora;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnOtpustiOperatera;
        private System.Windows.Forms.Button btnZaposliOperatera;
    }
}