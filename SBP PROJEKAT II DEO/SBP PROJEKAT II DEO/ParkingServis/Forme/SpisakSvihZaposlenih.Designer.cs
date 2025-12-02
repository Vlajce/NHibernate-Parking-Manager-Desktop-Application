namespace ParkingServis.Forme
{
    partial class SpisakSvihZaposlenih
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
            this.grpbxListaOperatera = new System.Windows.Forms.GroupBox();
            this.listaOperatera = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JMBG = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Prezime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumRodjenja = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumZaposlenja = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpboxPodaciOperateri = new System.Windows.Forms.GroupBox();
            this.btnObrisiOperatera = new System.Windows.Forms.Button();
            this.btnAzurirajOperatera = new System.Windows.Forms.Button();
            this.btnDodajOperatera = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxBrojOperatera = new System.Windows.Forms.TextBox();
            this.btnKontrolori = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSmene = new System.Windows.Forms.Button();
            this.grpbxListaOperatera.SuspendLayout();
            this.grpboxPodaciOperateri.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxListaOperatera
            // 
            this.grpbxListaOperatera.Controls.Add(this.listaOperatera);
            this.grpbxListaOperatera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaOperatera.ForeColor = System.Drawing.SystemColors.Control;
            this.grpbxListaOperatera.Location = new System.Drawing.Point(12, 12);
            this.grpbxListaOperatera.Name = "grpbxListaOperatera";
            this.grpbxListaOperatera.Size = new System.Drawing.Size(708, 399);
            this.grpbxListaOperatera.TabIndex = 3;
            this.grpbxListaOperatera.TabStop = false;
            this.grpbxListaOperatera.Text = "Lista Operatera";
            // 
            // listaOperatera
            // 
            this.listaOperatera.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.JMBG,
            this.Ime,
            this.Prezime,
            this.DatumRodjenja,
            this.DatumZaposlenja});
            this.listaOperatera.FullRowSelect = true;
            this.listaOperatera.GridLines = true;
            this.listaOperatera.HideSelection = false;
            this.listaOperatera.Location = new System.Drawing.Point(6, 20);
            this.listaOperatera.MultiSelect = false;
            this.listaOperatera.Name = "listaOperatera";
            this.listaOperatera.Size = new System.Drawing.Size(695, 374);
            this.listaOperatera.TabIndex = 0;
            this.listaOperatera.UseCompatibleStateImageBehavior = false;
            this.listaOperatera.View = System.Windows.Forms.View.Details;
            this.listaOperatera.DoubleClick += new System.EventHandler(this.listaOperatera_DoubleClick);
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 50;
            // 
            // JMBG
            // 
            this.JMBG.Text = "JMBG";
            this.JMBG.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.JMBG.Width = 120;
            // 
            // Ime
            // 
            this.Ime.Text = "Ime";
            this.Ime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Ime.Width = 75;
            // 
            // Prezime
            // 
            this.Prezime.Text = "Prezime";
            this.Prezime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Prezime.Width = 100;
            // 
            // DatumRodjenja
            // 
            this.DatumRodjenja.Text = "Datum Rodjenja";
            this.DatumRodjenja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DatumRodjenja.Width = 170;
            // 
            // DatumZaposlenja
            // 
            this.DatumZaposlenja.Text = "DatumZaposlenja";
            this.DatumZaposlenja.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DatumZaposlenja.Width = 170;
            // 
            // grpboxPodaciOperateri
            // 
            this.grpboxPodaciOperateri.Controls.Add(this.btnObrisiOperatera);
            this.grpboxPodaciOperateri.Controls.Add(this.btnAzurirajOperatera);
            this.grpboxPodaciOperateri.Controls.Add(this.btnDodajOperatera);
            this.grpboxPodaciOperateri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOperateri.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpboxPodaciOperateri.Location = new System.Drawing.Point(756, 12);
            this.grpboxPodaciOperateri.Name = "grpboxPodaciOperateri";
            this.grpboxPodaciOperateri.Size = new System.Drawing.Size(213, 154);
            this.grpboxPodaciOperateri.TabIndex = 4;
            this.grpboxPodaciOperateri.TabStop = false;
            this.grpboxPodaciOperateri.Text = "Upravljanje operaterima";
            // 
            // btnObrisiOperatera
            // 
            this.btnObrisiOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiOperatera.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnObrisiOperatera.Location = new System.Drawing.Point(17, 108);
            this.btnObrisiOperatera.Name = "btnObrisiOperatera";
            this.btnObrisiOperatera.Size = new System.Drawing.Size(176, 35);
            this.btnObrisiOperatera.TabIndex = 2;
            this.btnObrisiOperatera.Text = "Obrisi";
            this.btnObrisiOperatera.UseVisualStyleBackColor = false;
            this.btnObrisiOperatera.Click += new System.EventHandler(this.btnObrisiOperatera_Click);
            // 
            // btnAzurirajOperatera
            // 
            this.btnAzurirajOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajOperatera.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAzurirajOperatera.Location = new System.Drawing.Point(17, 67);
            this.btnAzurirajOperatera.Name = "btnAzurirajOperatera";
            this.btnAzurirajOperatera.Size = new System.Drawing.Size(176, 35);
            this.btnAzurirajOperatera.TabIndex = 1;
            this.btnAzurirajOperatera.Text = "Azuriraj";
            this.btnAzurirajOperatera.UseVisualStyleBackColor = false;
            this.btnAzurirajOperatera.Click += new System.EventHandler(this.btnAzurirajOperatera_Click);
            // 
            // btnDodajOperatera
            // 
            this.btnDodajOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajOperatera.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDodajOperatera.Location = new System.Drawing.Point(17, 26);
            this.btnDodajOperatera.Name = "btnDodajOperatera";
            this.btnDodajOperatera.Size = new System.Drawing.Size(176, 35);
            this.btnDodajOperatera.TabIndex = 0;
            this.btnDodajOperatera.Text = "Dodaj";
            this.btnDodajOperatera.UseMnemonic = false;
            this.btnDodajOperatera.UseVisualStyleBackColor = false;
            this.btnDodajOperatera.Click += new System.EventHandler(this.btnDodajOperatera_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(782, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Ukupan broj operatera:";
            // 
            // tbxBrojOperatera
            // 
            this.tbxBrojOperatera.Location = new System.Drawing.Point(811, 201);
            this.tbxBrojOperatera.Name = "tbxBrojOperatera";
            this.tbxBrojOperatera.Size = new System.Drawing.Size(100, 20);
            this.tbxBrojOperatera.TabIndex = 3;
            this.tbxBrojOperatera.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnKontrolori
            // 
            this.btnKontrolori.BackColor = System.Drawing.SystemColors.Info;
            this.btnKontrolori.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnKontrolori.Location = new System.Drawing.Point(17, 21);
            this.btnKontrolori.Name = "btnKontrolori";
            this.btnKontrolori.Size = new System.Drawing.Size(176, 35);
            this.btnKontrolori.TabIndex = 4;
            this.btnKontrolori.Text = "Kontrolori";
            this.btnKontrolori.UseVisualStyleBackColor = false;
            this.btnKontrolori.Click += new System.EventHandler(this.btnKontrolori_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnKontrolori);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox1.Location = new System.Drawing.Point(756, 231);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(213, 75);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kontrolori";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSmene);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox2.Location = new System.Drawing.Point(756, 330);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(213, 75);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Smene";
            // 
            // btnSmene
            // 
            this.btnSmene.BackColor = System.Drawing.SystemColors.Info;
            this.btnSmene.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSmene.Location = new System.Drawing.Point(17, 21);
            this.btnSmene.Name = "btnSmene";
            this.btnSmene.Size = new System.Drawing.Size(176, 35);
            this.btnSmene.TabIndex = 5;
            this.btnSmene.Text = "Smene";
            this.btnSmene.UseVisualStyleBackColor = false;
            this.btnSmene.Click += new System.EventHandler(this.btnSmene_Click);
            // 
            // SpisakSvihZaposlenih
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(1022, 421);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbxBrojOperatera);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpboxPodaciOperateri);
            this.Controls.Add(this.grpbxListaOperatera);
            this.Name = "SpisakSvihZaposlenih";
            this.Text = "Spisak Svih Zaposlenih";
            this.Load += new System.EventHandler(this.SpisakSvihZaposlenih_Load);
            this.grpbxListaOperatera.ResumeLayout(false);
            this.grpboxPodaciOperateri.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxListaOperatera;
        private System.Windows.Forms.ListView listaOperatera;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader JMBG;
        private System.Windows.Forms.ColumnHeader Ime;
        private System.Windows.Forms.ColumnHeader Prezime;
        private System.Windows.Forms.ColumnHeader DatumRodjenja;
        private System.Windows.Forms.ColumnHeader DatumZaposlenja;
        private System.Windows.Forms.GroupBox grpboxPodaciOperateri;
        private System.Windows.Forms.Button btnDodajOperatera;
        private System.Windows.Forms.Button btnAzurirajOperatera;
        private System.Windows.Forms.Button btnObrisiOperatera;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxBrojOperatera;
        private System.Windows.Forms.Button btnKontrolori;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSmene;
    }
}