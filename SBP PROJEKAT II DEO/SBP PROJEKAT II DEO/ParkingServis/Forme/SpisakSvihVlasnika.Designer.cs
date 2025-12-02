namespace ParkingServis.Forme
{
    partial class SpisakSvihVlasnika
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
            this.listaVlasnika = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JMBG = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Prezime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumRodjenja = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpbxListaVlasnika = new System.Windows.Forms.GroupBox();
            this.grpboxPodaciVlasnik = new System.Windows.Forms.GroupBox();
            this.cmdObrisiVlasnika = new System.Windows.Forms.Button();
            this.cmdAzurirajVlasnika = new System.Windows.Forms.Button();
            this.cmdDodajVlasnika = new System.Windows.Forms.Button();
            this.btnVlasnikovaVozila = new System.Windows.Forms.Button();
            this.btnDodajVlasnikuVozilo = new System.Windows.Forms.Button();
            this.grpbxListaVlasnika.SuspendLayout();
            this.grpboxPodaciVlasnik.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaVlasnika
            // 
            this.listaVlasnika.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.JMBG,
            this.Ime,
            this.Prezime,
            this.DatumRodjenja});
            this.listaVlasnika.FullRowSelect = true;
            this.listaVlasnika.GridLines = true;
            this.listaVlasnika.HideSelection = false;
            this.listaVlasnika.Location = new System.Drawing.Point(6, 19);
            this.listaVlasnika.MultiSelect = false;
            this.listaVlasnika.Name = "listaVlasnika";
            this.listaVlasnika.Size = new System.Drawing.Size(482, 305);
            this.listaVlasnika.TabIndex = 0;
            this.listaVlasnika.UseCompatibleStateImageBehavior = false;
            this.listaVlasnika.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 50;
            // 
            // JMBG
            // 
            this.JMBG.Text = "JMBG";
            this.JMBG.Width = 120;
            // 
            // Ime
            // 
            this.Ime.Text = "Ime";
            this.Ime.Width = 75;
            // 
            // Prezime
            // 
            this.Prezime.Text = "Prezime";
            this.Prezime.Width = 100;
            // 
            // DatumRodjenja
            // 
            this.DatumRodjenja.Text = "Datum Rodjenja";
            this.DatumRodjenja.Width = 160;
            // 
            // grpbxListaVlasnika
            // 
            this.grpbxListaVlasnika.Controls.Add(this.listaVlasnika);
            this.grpbxListaVlasnika.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaVlasnika.ForeColor = System.Drawing.SystemColors.Control;
            this.grpbxListaVlasnika.Location = new System.Drawing.Point(10, 11);
            this.grpbxListaVlasnika.Name = "grpbxListaVlasnika";
            this.grpbxListaVlasnika.Size = new System.Drawing.Size(494, 335);
            this.grpbxListaVlasnika.TabIndex = 2;
            this.grpbxListaVlasnika.TabStop = false;
            this.grpbxListaVlasnika.Text = "Lista Vlasnika";
            // 
            // grpboxPodaciVlasnik
            // 
            this.grpboxPodaciVlasnik.Controls.Add(this.cmdObrisiVlasnika);
            this.grpboxPodaciVlasnik.Controls.Add(this.cmdAzurirajVlasnika);
            this.grpboxPodaciVlasnik.Controls.Add(this.cmdDodajVlasnika);
            this.grpboxPodaciVlasnik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciVlasnik.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpboxPodaciVlasnik.Location = new System.Drawing.Point(510, 12);
            this.grpboxPodaciVlasnik.Name = "grpboxPodaciVlasnik";
            this.grpboxPodaciVlasnik.Size = new System.Drawing.Size(213, 154);
            this.grpboxPodaciVlasnik.TabIndex = 3;
            this.grpboxPodaciVlasnik.TabStop = false;
            this.grpboxPodaciVlasnik.Text = "Podaci o vlasniku";
            // 
            // cmdObrisiVlasnika
            // 
            this.cmdObrisiVlasnika.BackColor = System.Drawing.SystemColors.Info;
            this.cmdObrisiVlasnika.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdObrisiVlasnika.Location = new System.Drawing.Point(17, 108);
            this.cmdObrisiVlasnika.Name = "cmdObrisiVlasnika";
            this.cmdObrisiVlasnika.Size = new System.Drawing.Size(176, 35);
            this.cmdObrisiVlasnika.TabIndex = 2;
            this.cmdObrisiVlasnika.Text = "Obrisi";
            this.cmdObrisiVlasnika.UseVisualStyleBackColor = false;
            this.cmdObrisiVlasnika.Click += new System.EventHandler(this.cmdObrisiVlasnika_Click);
            // 
            // cmdAzurirajVlasnika
            // 
            this.cmdAzurirajVlasnika.BackColor = System.Drawing.SystemColors.Info;
            this.cmdAzurirajVlasnika.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdAzurirajVlasnika.Location = new System.Drawing.Point(17, 67);
            this.cmdAzurirajVlasnika.Name = "cmdAzurirajVlasnika";
            this.cmdAzurirajVlasnika.Size = new System.Drawing.Size(176, 35);
            this.cmdAzurirajVlasnika.TabIndex = 1;
            this.cmdAzurirajVlasnika.Text = "Azuriraj";
            this.cmdAzurirajVlasnika.UseVisualStyleBackColor = false;
            this.cmdAzurirajVlasnika.Click += new System.EventHandler(this.cmdIzmeniVlasnika_Click);
            // 
            // cmdDodajVlasnika
            // 
            this.cmdDodajVlasnika.BackColor = System.Drawing.SystemColors.Info;
            this.cmdDodajVlasnika.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdDodajVlasnika.Location = new System.Drawing.Point(17, 26);
            this.cmdDodajVlasnika.Name = "cmdDodajVlasnika";
            this.cmdDodajVlasnika.Size = new System.Drawing.Size(176, 35);
            this.cmdDodajVlasnika.TabIndex = 0;
            this.cmdDodajVlasnika.Text = "Dodaj";
            this.cmdDodajVlasnika.UseMnemonic = false;
            this.cmdDodajVlasnika.UseVisualStyleBackColor = false;
            this.cmdDodajVlasnika.Click += new System.EventHandler(this.cmdDodajVlasnika_Click);
            // 
            // btnVlasnikovaVozila
            // 
            this.btnVlasnikovaVozila.BackColor = System.Drawing.SystemColors.Info;
            this.btnVlasnikovaVozila.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVlasnikovaVozila.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnVlasnikovaVozila.Location = new System.Drawing.Point(527, 281);
            this.btnVlasnikovaVozila.Name = "btnVlasnikovaVozila";
            this.btnVlasnikovaVozila.Size = new System.Drawing.Size(176, 54);
            this.btnVlasnikovaVozila.TabIndex = 4;
            this.btnVlasnikovaVozila.Text = "Prikazi vlasnikova vozila";
            this.btnVlasnikovaVozila.UseVisualStyleBackColor = false;
            this.btnVlasnikovaVozila.Click += new System.EventHandler(this.btnVlasnikovaVozila_Click);
            // 
            // btnDodajVlasnikuVozilo
            // 
            this.btnDodajVlasnikuVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajVlasnikuVozilo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDodajVlasnikuVozilo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDodajVlasnikuVozilo.Location = new System.Drawing.Point(527, 196);
            this.btnDodajVlasnikuVozilo.Name = "btnDodajVlasnikuVozilo";
            this.btnDodajVlasnikuVozilo.Size = new System.Drawing.Size(176, 54);
            this.btnDodajVlasnikuVozilo.TabIndex = 3;
            this.btnDodajVlasnikuVozilo.Text = "Dodaj vlasniku novo vozilo";
            this.btnDodajVlasnikuVozilo.UseVisualStyleBackColor = false;
            this.btnDodajVlasnikuVozilo.Click += new System.EventHandler(this.btnDodajVlasnikuVozilo_Click);
            // 
            // SpisakSvihVlasnika
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(735, 366);
            this.Controls.Add(this.btnDodajVlasnikuVozilo);
            this.Controls.Add(this.btnVlasnikovaVozila);
            this.Controls.Add(this.grpboxPodaciVlasnik);
            this.Controls.Add(this.grpbxListaVlasnika);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "SpisakSvihVlasnika";
            this.Text = "Spisak Svih Vlasnika";
            this.Load += new System.EventHandler(this.SpisakSvihVlasnikaForma_Load);
            this.grpbxListaVlasnika.ResumeLayout(false);
            this.grpboxPodaciVlasnik.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listaVlasnika;
        private System.Windows.Forms.GroupBox grpbxListaVlasnika;
        private System.Windows.Forms.GroupBox grpboxPodaciVlasnik;
        private System.Windows.Forms.Button cmdObrisiVlasnika;
        private System.Windows.Forms.Button cmdAzurirajVlasnika;
        private System.Windows.Forms.Button cmdDodajVlasnika;
        private System.Windows.Forms.Button btnVlasnikovaVozila;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader JMBG;
        private System.Windows.Forms.ColumnHeader Ime;
        private System.Windows.Forms.ColumnHeader Prezime;
        private System.Windows.Forms.ColumnHeader DatumRodjenja;
        private System.Windows.Forms.Button btnDodajVlasnikuVozilo;
    }
}