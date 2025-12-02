namespace ParkingServis.Forme
{
    partial class DodajVlasnikuVozilo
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
            this.grpbxListaSlobodnihVozila = new System.Windows.Forms.GroupBox();
            this.listaVozila = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RegBroj = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Marka = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tip = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmdDodajVozilo = new System.Windows.Forms.Button();
            this.grpbxListaSlobodnihVozila.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxListaSlobodnihVozila
            // 
            this.grpbxListaSlobodnihVozila.Controls.Add(this.listaVozila);
            this.grpbxListaSlobodnihVozila.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpbxListaSlobodnihVozila.Location = new System.Drawing.Point(19, 11);
            this.grpbxListaSlobodnihVozila.Name = "grpbxListaSlobodnihVozila";
            this.grpbxListaSlobodnihVozila.Size = new System.Drawing.Size(260, 288);
            this.grpbxListaSlobodnihVozila.TabIndex = 4;
            this.grpbxListaSlobodnihVozila.TabStop = false;
            this.grpbxListaSlobodnihVozila.Text = "Slobodna Vozila";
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
            this.listaVozila.Size = new System.Drawing.Size(245, 250);
            this.listaVozila.TabIndex = 0;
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
            this.RegBroj.Text = "RegBroj";
            this.RegBroj.Width = 100;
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
            // cmdDodajVozilo
            // 
            this.cmdDodajVozilo.BackColor = System.Drawing.SystemColors.Info;
            this.cmdDodajVozilo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdDodajVozilo.Location = new System.Drawing.Point(50, 304);
            this.cmdDodajVozilo.Name = "cmdDodajVozilo";
            this.cmdDodajVozilo.Size = new System.Drawing.Size(190, 38);
            this.cmdDodajVozilo.TabIndex = 1;
            this.cmdDodajVozilo.Text = "Dodaj Vozilo";
            this.cmdDodajVozilo.UseMnemonic = false;
            this.cmdDodajVozilo.UseVisualStyleBackColor = false;
            this.cmdDodajVozilo.Click += new System.EventHandler(this.cmdDodajVozilo_Click);
            // 
            // DodajVlasnikuVozilo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(292, 353);
            this.Controls.Add(this.cmdDodajVozilo);
            this.Controls.Add(this.grpbxListaSlobodnihVozila);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "DodajVlasnikuVozilo";
            this.Text = "Dodaj vlasniku vozilo";
            this.Load += new System.EventHandler(this.DodajVlasnikuVozilo_Load);
            this.grpbxListaSlobodnihVozila.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxListaSlobodnihVozila;
        private System.Windows.Forms.ListView listaVozila;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader RegBroj;
        private System.Windows.Forms.ColumnHeader Marka;
        private System.Windows.Forms.ColumnHeader Tip;
        private System.Windows.Forms.Button cmdDodajVozilo;
    }
}