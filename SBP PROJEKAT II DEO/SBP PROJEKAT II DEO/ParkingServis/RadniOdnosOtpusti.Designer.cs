namespace ParkingServis
{
    partial class RadniOdnosOtpusti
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
            this.btnOtpustiOperatera = new System.Windows.Forms.Button();
            this.grpbxListaOperatera = new System.Windows.Forms.GroupBox();
            this.listaOperatera = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JMBG = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Prezime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumRodjenja = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DatumZaposlenja = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpbxListaOperatera.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOtpustiOperatera
            // 
            this.btnOtpustiOperatera.BackColor = System.Drawing.SystemColors.Info;
            this.btnOtpustiOperatera.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOtpustiOperatera.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnOtpustiOperatera.Location = new System.Drawing.Point(191, 546);
            this.btnOtpustiOperatera.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOtpustiOperatera.Name = "btnOtpustiOperatera";
            this.btnOtpustiOperatera.Size = new System.Drawing.Size(353, 54);
            this.btnOtpustiOperatera.TabIndex = 9;
            this.btnOtpustiOperatera.Text = "Otpusti operatera";
            this.btnOtpustiOperatera.UseMnemonic = false;
            this.btnOtpustiOperatera.UseVisualStyleBackColor = false;
            this.btnOtpustiOperatera.Click += new System.EventHandler(this.btnOtpustiOperatera_Click);
            // 
            // grpbxListaOperatera
            // 
            this.grpbxListaOperatera.Controls.Add(this.listaOperatera);
            this.grpbxListaOperatera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxListaOperatera.ForeColor = System.Drawing.SystemColors.Control;
            this.grpbxListaOperatera.Location = new System.Drawing.Point(13, 14);
            this.grpbxListaOperatera.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpbxListaOperatera.Name = "grpbxListaOperatera";
            this.grpbxListaOperatera.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpbxListaOperatera.Size = new System.Drawing.Size(710, 523);
            this.grpbxListaOperatera.TabIndex = 8;
            this.grpbxListaOperatera.TabStop = false;
            this.grpbxListaOperatera.Text = "Lista zaposlenih operatera";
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
            this.listaOperatera.Location = new System.Drawing.Point(8, 31);
            this.listaOperatera.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listaOperatera.MultiSelect = false;
            this.listaOperatera.Name = "listaOperatera";
            this.listaOperatera.Size = new System.Drawing.Size(693, 469);
            this.listaOperatera.TabIndex = 0;
            this.listaOperatera.UseCompatibleStateImageBehavior = false;
            this.listaOperatera.View = System.Windows.Forms.View.Details;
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
            // RadniOdnosOtpusti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(734, 610);
            this.Controls.Add(this.btnOtpustiOperatera);
            this.Controls.Add(this.grpbxListaOperatera);
            this.Name = "RadniOdnosOtpusti";
            this.Text = "RadniOdnosOtpusti";
            this.Load += new System.EventHandler(this.RadniOdnosOtpusti_Load);
            this.grpbxListaOperatera.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOtpustiOperatera;
        private System.Windows.Forms.GroupBox grpbxListaOperatera;
        private System.Windows.Forms.ListView listaOperatera;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader JMBG;
        private System.Windows.Forms.ColumnHeader Ime;
        private System.Windows.Forms.ColumnHeader Prezime;
        private System.Windows.Forms.ColumnHeader DatumRodjenja;
        private System.Windows.Forms.ColumnHeader DatumZaposlenja;
    }
}