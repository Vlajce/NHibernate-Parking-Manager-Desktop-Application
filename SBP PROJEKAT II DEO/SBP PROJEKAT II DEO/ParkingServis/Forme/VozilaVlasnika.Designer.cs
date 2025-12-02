namespace ParkingServis.Forme
{
    partial class VozilaVlasnika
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
            this.grpbxListaVlasnikovihVozila = new System.Windows.Forms.GroupBox();
            this.listaVozila = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RegBroj = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Marka = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tip = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnIzadji = new System.Windows.Forms.Button();
            this.grpbxListaVlasnikovihVozila.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxListaVlasnikovihVozila
            // 
            this.grpbxListaVlasnikovihVozila.Controls.Add(this.listaVozila);
            this.grpbxListaVlasnikovihVozila.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaVlasnikovihVozila.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpbxListaVlasnikovihVozila.Location = new System.Drawing.Point(10, 11);
            this.grpbxListaVlasnikovihVozila.Name = "grpbxListaVlasnikovihVozila";
            this.grpbxListaVlasnikovihVozila.Size = new System.Drawing.Size(284, 288);
            this.grpbxListaVlasnikovihVozila.TabIndex = 3;
            this.grpbxListaVlasnikovihVozila.TabStop = false;
            this.grpbxListaVlasnikovihVozila.Text = "Vlasnikova Vozila";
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
            this.listaVozila.Size = new System.Drawing.Size(267, 250);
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
            // btnIzadji
            // 
            this.btnIzadji.BackColor = System.Drawing.SystemColors.Info;
            this.btnIzadji.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzadji.Location = new System.Drawing.Point(71, 310);
            this.btnIzadji.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnIzadji.Name = "btnIzadji";
            this.btnIzadji.Size = new System.Drawing.Size(150, 47);
            this.btnIzadji.TabIndex = 4;
            this.btnIzadji.Text = "Izadji";
            this.btnIzadji.UseVisualStyleBackColor = false;
            this.btnIzadji.Click += new System.EventHandler(this.btnIzadji_Click);
            // 
            // VozilaVlasnika
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(309, 367);
            this.Controls.Add(this.btnIzadji);
            this.Controls.Add(this.grpbxListaVlasnikovihVozila);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "VozilaVlasnika";
            this.Text = "Vozila";
            this.grpbxListaVlasnikovihVozila.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxListaVlasnikovihVozila;
        private System.Windows.Forms.ListView listaVozila;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader RegBroj;
        private System.Windows.Forms.ColumnHeader Marka;
        private System.Windows.Forms.ColumnHeader Tip;
        private System.Windows.Forms.Button btnIzadji;
    }
}