namespace ParkingServis
{
    partial class Form1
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
            this.cmdUcitavanjeOsobe = new System.Windows.Forms.Button();
            this.Dodaj_Osobu = new System.Windows.Forms.Button();
            this.cmdUcitavanjeSmene = new System.Windows.Forms.Button();
            this.cmdUcitavanjeSmena = new System.Windows.Forms.Button();
            this.cmdUcitavanjeVozila = new System.Windows.Forms.Button();
            this.cmdUcitavanjeListeVozila = new System.Windows.Forms.Button();
            this.cmdUcitavanjeKarte = new System.Windows.Forms.Button();
            this.cmdUcitavanjeKarata = new System.Windows.Forms.Button();
            this.cmdUcitavanjeKarteZaParking = new System.Windows.Forms.Button();
            this.cmdUcitavanjeParkingaZaKartu = new System.Windows.Forms.Button();
            this.cmdUcitavanjeVozilaZaParking = new System.Windows.Forms.Button();
            this.cmdUcitavanjeParkingaZaVozilo = new System.Windows.Forms.Button();
            this.cmdUcitavanjeVozilaZaKartu = new System.Windows.Forms.Button();
            this.cmdUcitavanjeKarteZaVozilo = new System.Windows.Forms.Button();
            this.cmdUcitavanjeVlasnikaPretplatneKarte = new System.Windows.Forms.Button();
            this.cmdUcitavanjePretplatnihKarataVlansika = new System.Windows.Forms.Button();
            this.cmdKreiranjeManyToMany = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmdUcitavanjeOsobe
            // 
            this.cmdUcitavanjeOsobe.Location = new System.Drawing.Point(9, 10);
            this.cmdUcitavanjeOsobe.Margin = new System.Windows.Forms.Padding(2);
            this.cmdUcitavanjeOsobe.Name = "cmdUcitavanjeOsobe";
            this.cmdUcitavanjeOsobe.Size = new System.Drawing.Size(181, 26);
            this.cmdUcitavanjeOsobe.TabIndex = 0;
            this.cmdUcitavanjeOsobe.Text = "Ucitavanje Osobe";
            this.cmdUcitavanjeOsobe.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeOsobe.Click += new System.EventHandler(this.cmdUcitavanjeOsobe_Click_1);
            // 
            // Dodaj_Osobu
            // 
            this.Dodaj_Osobu.Location = new System.Drawing.Point(9, 40);
            this.Dodaj_Osobu.Margin = new System.Windows.Forms.Padding(2);
            this.Dodaj_Osobu.Name = "Dodaj_Osobu";
            this.Dodaj_Osobu.Size = new System.Drawing.Size(181, 24);
            this.Dodaj_Osobu.TabIndex = 1;
            this.Dodaj_Osobu.Text = "Dodaj Osobu";
            this.Dodaj_Osobu.UseVisualStyleBackColor = true;
            this.Dodaj_Osobu.Click += new System.EventHandler(this.Dodaj_Osobu_Click);
            // 
            // cmdUcitavanjeSmene
            // 
            this.cmdUcitavanjeSmene.Location = new System.Drawing.Point(9, 69);
            this.cmdUcitavanjeSmene.Name = "cmdUcitavanjeSmene";
            this.cmdUcitavanjeSmene.Size = new System.Drawing.Size(181, 28);
            this.cmdUcitavanjeSmene.TabIndex = 2;
            this.cmdUcitavanjeSmene.Text = "Ucitavanje Smene(N:1)";
            this.cmdUcitavanjeSmene.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeSmene.Click += new System.EventHandler(this.cmdUcitavanjeSmene_Click);
            // 
            // cmdUcitavanjeSmena
            // 
            this.cmdUcitavanjeSmena.Location = new System.Drawing.Point(9, 103);
            this.cmdUcitavanjeSmena.Name = "cmdUcitavanjeSmena";
            this.cmdUcitavanjeSmena.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeSmena.TabIndex = 3;
            this.cmdUcitavanjeSmena.Text = "Ucitavanje Smena(1:N)";
            this.cmdUcitavanjeSmena.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeSmena.Click += new System.EventHandler(this.cmdUcitavanjeSmena_Click);
            // 
            // cmdUcitavanjeVozila
            // 
            this.cmdUcitavanjeVozila.Location = new System.Drawing.Point(9, 140);
            this.cmdUcitavanjeVozila.Name = "cmdUcitavanjeVozila";
            this.cmdUcitavanjeVozila.Size = new System.Drawing.Size(181, 29);
            this.cmdUcitavanjeVozila.TabIndex = 4;
            this.cmdUcitavanjeVozila.Text = "Ucitavanje Vozila(N:1)";
            this.cmdUcitavanjeVozila.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeVozila.Click += new System.EventHandler(this.cmdUcitavanjeVozila_Click);
            // 
            // cmdUcitavanjeListeVozila
            // 
            this.cmdUcitavanjeListeVozila.Location = new System.Drawing.Point(9, 175);
            this.cmdUcitavanjeListeVozila.Name = "cmdUcitavanjeListeVozila";
            this.cmdUcitavanjeListeVozila.Size = new System.Drawing.Size(181, 30);
            this.cmdUcitavanjeListeVozila.TabIndex = 5;
            this.cmdUcitavanjeListeVozila.Text = "Ucitavanje Liste Vozila(1:N)";
            this.cmdUcitavanjeListeVozila.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeListeVozila.Click += new System.EventHandler(this.cmdUcitavanjeListeVozila_Click);
            // 
            // cmdUcitavanjeKarte
            // 
            this.cmdUcitavanjeKarte.Location = new System.Drawing.Point(9, 211);
            this.cmdUcitavanjeKarte.Name = "cmdUcitavanjeKarte";
            this.cmdUcitavanjeKarte.Size = new System.Drawing.Size(181, 27);
            this.cmdUcitavanjeKarte.TabIndex = 6;
            this.cmdUcitavanjeKarte.Text = "Ucitavanje Prodajne Karte(N:1)";
            this.cmdUcitavanjeKarte.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeKarte.Click += new System.EventHandler(this.cmdUcitavanjeKarte_Click);
            // 
            // cmdUcitavanjeKarata
            // 
            this.cmdUcitavanjeKarata.Location = new System.Drawing.Point(9, 244);
            this.cmdUcitavanjeKarata.Name = "cmdUcitavanjeKarata";
            this.cmdUcitavanjeKarata.Size = new System.Drawing.Size(181, 29);
            this.cmdUcitavanjeKarata.TabIndex = 7;
            this.cmdUcitavanjeKarata.Text = "Ucitavanje Prodajnih Karata(1:N)";
            this.cmdUcitavanjeKarata.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeKarata.Click += new System.EventHandler(this.cmdUcitavanjeKarata_Click);
            // 
            // cmdUcitavanjeKarteZaParking
            // 
            this.cmdUcitavanjeKarteZaParking.Location = new System.Drawing.Point(9, 279);
            this.cmdUcitavanjeKarteZaParking.Name = "cmdUcitavanjeKarteZaParking";
            this.cmdUcitavanjeKarteZaParking.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeKarteZaParking.TabIndex = 8;
            this.cmdUcitavanjeKarteZaParking.Text = "Ucitavanje Karte za Parking(1:1)";
            this.cmdUcitavanjeKarteZaParking.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeKarteZaParking.Click += new System.EventHandler(this.cmdUcitavanjeKarteZaParking_Click);
            // 
            // cmdUcitavanjeParkingaZaKartu
            // 
            this.cmdUcitavanjeParkingaZaKartu.Location = new System.Drawing.Point(9, 316);
            this.cmdUcitavanjeParkingaZaKartu.Name = "cmdUcitavanjeParkingaZaKartu";
            this.cmdUcitavanjeParkingaZaKartu.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeParkingaZaKartu.TabIndex = 9;
            this.cmdUcitavanjeParkingaZaKartu.Text = "Ucitavanje Parkinga za Kartu(1:1)";
            this.cmdUcitavanjeParkingaZaKartu.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeParkingaZaKartu.Click += new System.EventHandler(this.cmdUcitavanjeParkingaZaKartu_Click);
            // 
            // cmdUcitavanjeVozilaZaParking
            // 
            this.cmdUcitavanjeVozilaZaParking.Location = new System.Drawing.Point(9, 353);
            this.cmdUcitavanjeVozilaZaParking.Name = "cmdUcitavanjeVozilaZaParking";
            this.cmdUcitavanjeVozilaZaParking.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeVozilaZaParking.TabIndex = 11;
            this.cmdUcitavanjeVozilaZaParking.Text = "Ucitavanje Vozila Za Parking(1:1)";
            this.cmdUcitavanjeVozilaZaParking.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeVozilaZaParking.Click += new System.EventHandler(this.cmdUcitavanjeVozilaZaParking_Click);
            // 
            // cmdUcitavanjeParkingaZaVozilo
            // 
            this.cmdUcitavanjeParkingaZaVozilo.Location = new System.Drawing.Point(9, 390);
            this.cmdUcitavanjeParkingaZaVozilo.Name = "cmdUcitavanjeParkingaZaVozilo";
            this.cmdUcitavanjeParkingaZaVozilo.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeParkingaZaVozilo.TabIndex = 12;
            this.cmdUcitavanjeParkingaZaVozilo.Text = "Ucitavanje Parkinga za Vozilo(1:1)";
            this.cmdUcitavanjeParkingaZaVozilo.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeParkingaZaVozilo.Click += new System.EventHandler(this.cmdUcitavanjeParkingaZaVozilo_Click);
            // 
            // cmdUcitavanjeVozilaZaKartu
            // 
            this.cmdUcitavanjeVozilaZaKartu.Location = new System.Drawing.Point(9, 427);
            this.cmdUcitavanjeVozilaZaKartu.Name = "cmdUcitavanjeVozilaZaKartu";
            this.cmdUcitavanjeVozilaZaKartu.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeVozilaZaKartu.TabIndex = 13;
            this.cmdUcitavanjeVozilaZaKartu.Text = "Ucitavanje Vozila Za Kartu(1:1)";
            this.cmdUcitavanjeVozilaZaKartu.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeVozilaZaKartu.Click += new System.EventHandler(this.cmdUcitavanjeVozilaZaKartu_Click);
            // 
            // cmdUcitavanjeKarteZaVozilo
            // 
            this.cmdUcitavanjeKarteZaVozilo.Location = new System.Drawing.Point(9, 464);
            this.cmdUcitavanjeKarteZaVozilo.Name = "cmdUcitavanjeKarteZaVozilo";
            this.cmdUcitavanjeKarteZaVozilo.Size = new System.Drawing.Size(181, 31);
            this.cmdUcitavanjeKarteZaVozilo.TabIndex = 14;
            this.cmdUcitavanjeKarteZaVozilo.Text = "Ucitavanje Karte za Vozilo(1:1)";
            this.cmdUcitavanjeKarteZaVozilo.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeKarteZaVozilo.Click += new System.EventHandler(this.cmdUcitavanjeKarteZaVozilo_Click);
            // 
            // cmdUcitavanjeVlasnikaPretplatneKarte
            // 
            this.cmdUcitavanjeVlasnikaPretplatneKarte.Location = new System.Drawing.Point(195, 9);
            this.cmdUcitavanjeVlasnikaPretplatneKarte.Name = "cmdUcitavanjeVlasnikaPretplatneKarte";
            this.cmdUcitavanjeVlasnikaPretplatneKarte.Size = new System.Drawing.Size(198, 27);
            this.cmdUcitavanjeVlasnikaPretplatneKarte.TabIndex = 15;
            this.cmdUcitavanjeVlasnikaPretplatneKarte.Text = "Ucitavanje Vlasnika Pretplatne Karte";
            this.cmdUcitavanjeVlasnikaPretplatneKarte.UseVisualStyleBackColor = true;
            this.cmdUcitavanjeVlasnikaPretplatneKarte.Click += new System.EventHandler(this.cmdUcitavanjeVlasnikaPretplatneKarte_Click);
            // 
            // cmdUcitavanjePretplatnihKarataVlansika
            // 
            this.cmdUcitavanjePretplatnihKarataVlansika.Location = new System.Drawing.Point(195, 39);
            this.cmdUcitavanjePretplatnihKarataVlansika.Name = "cmdUcitavanjePretplatnihKarataVlansika";
            this.cmdUcitavanjePretplatnihKarataVlansika.Size = new System.Drawing.Size(198, 27);
            this.cmdUcitavanjePretplatnihKarataVlansika.TabIndex = 16;
            this.cmdUcitavanjePretplatnihKarataVlansika.Text = "Ucitavanje Pretplatnih Karata Vlasnika";
            this.cmdUcitavanjePretplatnihKarataVlansika.UseVisualStyleBackColor = true;
            this.cmdUcitavanjePretplatnihKarataVlansika.Click += new System.EventHandler(this.cmdUcitavanjePretplatnihKarataVlansika_Click);
            // 
            // cmdKreiranjeManyToMany
            // 
            this.cmdKreiranjeManyToMany.Location = new System.Drawing.Point(195, 72);
            this.cmdKreiranjeManyToMany.Name = "cmdKreiranjeManyToMany";
            this.cmdKreiranjeManyToMany.Size = new System.Drawing.Size(197, 28);
            this.cmdKreiranjeManyToMany.TabIndex = 19;
            this.cmdKreiranjeManyToMany.Text = "Kreiranje ManyToMany";
            this.cmdKreiranjeManyToMany.UseVisualStyleBackColor = true;
            this.cmdKreiranjeManyToMany.Click += new System.EventHandler(this.cmdKreiranjeManyToMany_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 526);
            this.Controls.Add(this.cmdKreiranjeManyToMany);
            this.Controls.Add(this.cmdUcitavanjePretplatnihKarataVlansika);
            this.Controls.Add(this.cmdUcitavanjeVlasnikaPretplatneKarte);
            this.Controls.Add(this.cmdUcitavanjeKarteZaVozilo);
            this.Controls.Add(this.cmdUcitavanjeVozilaZaKartu);
            this.Controls.Add(this.cmdUcitavanjeParkingaZaVozilo);
            this.Controls.Add(this.cmdUcitavanjeVozilaZaParking);
            this.Controls.Add(this.cmdUcitavanjeParkingaZaKartu);
            this.Controls.Add(this.cmdUcitavanjeKarteZaParking);
            this.Controls.Add(this.cmdUcitavanjeKarata);
            this.Controls.Add(this.cmdUcitavanjeKarte);
            this.Controls.Add(this.cmdUcitavanjeListeVozila);
            this.Controls.Add(this.cmdUcitavanjeVozila);
            this.Controls.Add(this.cmdUcitavanjeSmena);
            this.Controls.Add(this.cmdUcitavanjeSmene);
            this.Controls.Add(this.Dodaj_Osobu);
            this.Controls.Add(this.cmdUcitavanjeOsobe);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdUcitavanjeOsobe;
        private System.Windows.Forms.Button Dodaj_Osobu;
        private System.Windows.Forms.Button cmdUcitavanjeSmene;
        private System.Windows.Forms.Button cmdUcitavanjeSmena;
        private System.Windows.Forms.Button cmdUcitavanjeVozila;
        private System.Windows.Forms.Button cmdUcitavanjeListeVozila;
        private System.Windows.Forms.Button cmdUcitavanjeKarte;
        private System.Windows.Forms.Button cmdUcitavanjeKarata;
        private System.Windows.Forms.Button cmdUcitavanjeKarteZaParking;
        private System.Windows.Forms.Button cmdUcitavanjeParkingaZaKartu;
        private System.Windows.Forms.Button cmdUcitavanjeVozilaZaParking;
        private System.Windows.Forms.Button cmdUcitavanjeParkingaZaVozilo;
        private System.Windows.Forms.Button cmdUcitavanjeVozilaZaKartu;
        private System.Windows.Forms.Button cmdUcitavanjeKarteZaVozilo;
        private System.Windows.Forms.Button cmdUcitavanjeVlasnikaPretplatneKarte;
        private System.Windows.Forms.Button cmdUcitavanjePretplatnihKarataVlansika;
        private System.Windows.Forms.Button cmdKreiranjeManyToMany;
    }
}

