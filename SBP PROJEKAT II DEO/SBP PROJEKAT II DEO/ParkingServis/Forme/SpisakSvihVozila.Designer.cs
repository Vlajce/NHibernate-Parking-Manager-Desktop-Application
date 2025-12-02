namespace ParkingServis.Forme
{
    partial class SpisakSvihVozila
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
            this.grpbxListaVozila = new System.Windows.Forms.GroupBox();
            this.listaVozila = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RegBroj = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Marka = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tip = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpboxPodaciOVozilu = new System.Windows.Forms.GroupBox();
            this.btnObrisiVozilo = new System.Windows.Forms.Button();
            this.btnaAzurirajVozilo = new System.Windows.Forms.Button();
            this.btnDodajVozilo = new System.Windows.Forms.Button();
            this.btnVlasnikVozila = new System.Windows.Forms.Button();
            this.grpbxListaVozila.SuspendLayout();
            this.grpboxPodaciOVozilu.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxListaVozila
            // 
            this.grpbxListaVozila.Controls.Add(this.listaVozila);
            this.grpbxListaVozila.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaVozila.ForeColor = System.Drawing.SystemColors.Control;
            this.grpbxListaVozila.Location = new System.Drawing.Point(10, 11);
            this.grpbxListaVozila.Name = "grpbxListaVozila";
            this.grpbxListaVozila.Size = new System.Drawing.Size(319, 334);
            this.grpbxListaVozila.TabIndex = 3;
            this.grpbxListaVozila.TabStop = false;
            this.grpbxListaVozila.Text = "Lista Vozila";
            // 
            // listaVozila
            // 
            this.listaVozila.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.RegBroj,
            this.Marka,
            this.Tip});
            this.listaVozila.FullRowSelect = true;
            this.listaVozila.GridLines = true;
            this.listaVozila.HideSelection = false;
            this.listaVozila.Location = new System.Drawing.Point(6, 19);
            this.listaVozila.MultiSelect = false;
            this.listaVozila.Name = "listaVozila";
            this.listaVozila.Size = new System.Drawing.Size(307, 305);
            this.listaVozila.TabIndex = 1;
            this.listaVozila.UseCompatibleStateImageBehavior = false;
            this.listaVozila.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 50;
            // 
            // RegBroj
            // 
            this.RegBroj.Text = "Registarski Broj";
            this.RegBroj.Width = 130;
            // 
            // Marka
            // 
            this.Marka.Text = "Marka";
            this.Marka.Width = 75;
            // 
            // Tip
            // 
            this.Tip.Text = "Tip";
            this.Tip.Width = 40;
            // 
            // grpboxPodaciOVozilu
            // 
            this.grpboxPodaciOVozilu.Controls.Add(this.btnObrisiVozilo);
            this.grpboxPodaciOVozilu.Controls.Add(this.btnaAzurirajVozilo);
            this.grpboxPodaciOVozilu.Controls.Add(this.btnDodajVozilo);
            this.grpboxPodaciOVozilu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPodaciOVozilu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpboxPodaciOVozilu.Location = new System.Drawing.Point(335, 11);
            this.grpboxPodaciOVozilu.Name = "grpboxPodaciOVozilu";
            this.grpboxPodaciOVozilu.Size = new System.Drawing.Size(206, 154);
            this.grpboxPodaciOVozilu.TabIndex = 4;
            this.grpboxPodaciOVozilu.TabStop = false;
            this.grpboxPodaciOVozilu.Text = "Podaci o vozilu";
            // 
            // btnObrisiVozilo
            // 
            this.btnObrisiVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnObrisiVozilo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnObrisiVozilo.Location = new System.Drawing.Point(14, 108);
            this.btnObrisiVozilo.Name = "btnObrisiVozilo";
            this.btnObrisiVozilo.Size = new System.Drawing.Size(176, 35);
            this.btnObrisiVozilo.TabIndex = 2;
            this.btnObrisiVozilo.Text = "Obrisi vozilo";
            this.btnObrisiVozilo.UseVisualStyleBackColor = false;
            this.btnObrisiVozilo.Click += new System.EventHandler(this.btnObrisiVozilo_Click);
            // 
            // btnaAzurirajVozilo
            // 
            this.btnaAzurirajVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnaAzurirajVozilo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnaAzurirajVozilo.Location = new System.Drawing.Point(15, 67);
            this.btnaAzurirajVozilo.Name = "btnaAzurirajVozilo";
            this.btnaAzurirajVozilo.Size = new System.Drawing.Size(176, 35);
            this.btnaAzurirajVozilo.TabIndex = 1;
            this.btnaAzurirajVozilo.Text = "Azuriraj vozilo";
            this.btnaAzurirajVozilo.UseVisualStyleBackColor = false;
            this.btnaAzurirajVozilo.Click += new System.EventHandler(this.btnaAzurirajVozilo_Click);
            // 
            // btnDodajVozilo
            // 
            this.btnDodajVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.btnDodajVozilo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDodajVozilo.Location = new System.Drawing.Point(14, 26);
            this.btnDodajVozilo.Name = "btnDodajVozilo";
            this.btnDodajVozilo.Size = new System.Drawing.Size(176, 35);
            this.btnDodajVozilo.TabIndex = 0;
            this.btnDodajVozilo.Text = "Dodaj vozilo";
            this.btnDodajVozilo.UseMnemonic = false;
            this.btnDodajVozilo.UseVisualStyleBackColor = false;
            this.btnDodajVozilo.Click += new System.EventHandler(this.btnDodajVozilo_Click);
            // 
            // btnVlasnikVozila
            // 
            this.btnVlasnikVozila.BackColor = System.Drawing.SystemColors.Info;
            this.btnVlasnikVozila.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVlasnikVozila.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnVlasnikVozila.Location = new System.Drawing.Point(349, 280);
            this.btnVlasnikVozila.Name = "btnVlasnikVozila";
            this.btnVlasnikVozila.Size = new System.Drawing.Size(176, 54);
            this.btnVlasnikVozila.TabIndex = 3;
            this.btnVlasnikVozila.Text = "Prikazi vlasnika vozila";
            this.btnVlasnikVozila.UseVisualStyleBackColor = false;
            this.btnVlasnikVozila.Click += new System.EventHandler(this.btnVlasnikVozila_Click);
            // 
            // SpisakSvihVozila
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(550, 352);
            this.Controls.Add(this.btnVlasnikVozila);
            this.Controls.Add(this.grpboxPodaciOVozilu);
            this.Controls.Add(this.grpbxListaVozila);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SpisakSvihVozila";
            this.Text = "Spisak Svih Vozila ";
            this.Load += new System.EventHandler(this.SpisakSvihVozilaForma_Load);
            this.grpbxListaVozila.ResumeLayout(false);
            this.grpboxPodaciOVozilu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxListaVozila;
        private System.Windows.Forms.GroupBox grpboxPodaciOVozilu;
        private System.Windows.Forms.Button btnObrisiVozilo;
        private System.Windows.Forms.Button btnaAzurirajVozilo;
        private System.Windows.Forms.Button btnDodajVozilo;
        private System.Windows.Forms.Button btnVlasnikVozila;
        private System.Windows.Forms.ListView listaVozila;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader RegBroj;
        private System.Windows.Forms.ColumnHeader Marka;
        private System.Windows.Forms.ColumnHeader Tip;
    }
}