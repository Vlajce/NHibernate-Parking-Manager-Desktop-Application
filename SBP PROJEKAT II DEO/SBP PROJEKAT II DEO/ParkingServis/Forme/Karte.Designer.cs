namespace ParkingServis.Forme
{
    partial class Karte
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
            this.grpboxTipKarte = new System.Windows.Forms.GroupBox();
            this.btnPojedinacneKarte = new System.Windows.Forms.Button();
            this.btnPretplatneKarte = new System.Windows.Forms.Button();
            this.grpboxTipKarte.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpboxTipKarte
            // 
            this.grpboxTipKarte.Controls.Add(this.btnPojedinacneKarte);
            this.grpboxTipKarte.Controls.Add(this.btnPretplatneKarte);
            this.grpboxTipKarte.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxTipKarte.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.grpboxTipKarte.Location = new System.Drawing.Point(33, 12);
            this.grpboxTipKarte.Name = "grpboxTipKarte";
            this.grpboxTipKarte.Size = new System.Drawing.Size(217, 174);
            this.grpboxTipKarte.TabIndex = 0;
            this.grpboxTipKarte.TabStop = false;
            this.grpboxTipKarte.Text = "Odaberite tip karte";
            // 
            // btnPojedinacneKarte
            // 
            this.btnPojedinacneKarte.BackColor = System.Drawing.SystemColors.Info;
            this.btnPojedinacneKarte.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPojedinacneKarte.Location = new System.Drawing.Point(31, 92);
            this.btnPojedinacneKarte.Name = "btnPojedinacneKarte";
            this.btnPojedinacneKarte.Size = new System.Drawing.Size(154, 45);
            this.btnPojedinacneKarte.TabIndex = 1;
            this.btnPojedinacneKarte.Text = "Pojedinacne";
            this.btnPojedinacneKarte.UseVisualStyleBackColor = false;
            this.btnPojedinacneKarte.Click += new System.EventHandler(this.btnPojedinacneKarte_Click);
            // 
            // btnPretplatneKarte
            // 
            this.btnPretplatneKarte.BackColor = System.Drawing.SystemColors.Info;
            this.btnPretplatneKarte.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPretplatneKarte.Location = new System.Drawing.Point(31, 31);
            this.btnPretplatneKarte.Name = "btnPretplatneKarte";
            this.btnPretplatneKarte.Size = new System.Drawing.Size(154, 45);
            this.btnPretplatneKarte.TabIndex = 0;
            this.btnPretplatneKarte.Text = "Pretplatne";
            this.btnPretplatneKarte.UseVisualStyleBackColor = false;
            this.btnPretplatneKarte.Click += new System.EventHandler(this.btnPretplatneKarte_Click);
            // 
            // Karte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(290, 219);
            this.Controls.Add(this.grpboxTipKarte);
            this.Name = "Karte";
            this.Text = "Karte";
            this.grpboxTipKarte.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpboxTipKarte;
        private System.Windows.Forms.Button btnPojedinacneKarte;
        private System.Windows.Forms.Button btnPretplatneKarte;
    }
}