namespace ParkingServis.Forme
{
    partial class AzurirajParkingMesto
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbxKategorija = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxSprat = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbxStatus = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAzurirajParkingMesto = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbxKategorija);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.tbxSprat);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbxStatus);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(280, 146);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Osnovni podaci o parking mestu";
            // 
            // cbxKategorija
            // 
            this.cbxKategorija.FormattingEnabled = true;
            this.cbxKategorija.Location = new System.Drawing.Point(119, 108);
            this.cbxKategorija.Name = "cbxKategorija";
            this.cbxKategorija.Size = new System.Drawing.Size(123, 24);
            this.cbxKategorija.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(32, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Kategorija:";
            // 
            // tbxSprat
            // 
            this.tbxSprat.Location = new System.Drawing.Point(119, 34);
            this.tbxSprat.Name = "tbxSprat";
            this.tbxSprat.Size = new System.Drawing.Size(123, 22);
            this.tbxSprat.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(32, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Sprat:";
            // 
            // tbxStatus
            // 
            this.tbxStatus.Location = new System.Drawing.Point(119, 70);
            this.tbxStatus.Name = "tbxStatus";
            this.tbxStatus.Size = new System.Drawing.Size(123, 22);
            this.tbxStatus.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(32, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Status:";
            // 
            // btnAzurirajParkingMesto
            // 
            this.btnAzurirajParkingMesto.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajParkingMesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAzurirajParkingMesto.Location = new System.Drawing.Point(161, 168);
            this.btnAzurirajParkingMesto.Name = "btnAzurirajParkingMesto";
            this.btnAzurirajParkingMesto.Size = new System.Drawing.Size(131, 35);
            this.btnAzurirajParkingMesto.TabIndex = 3;
            this.btnAzurirajParkingMesto.Text = "Azuriraj";
            this.btnAzurirajParkingMesto.UseVisualStyleBackColor = false;
            this.btnAzurirajParkingMesto.Click += new System.EventHandler(this.btnAzurirajParkingMesto_Click);
            // 
            // AzurirajParkingMesto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(306, 215);
            this.Controls.Add(this.btnAzurirajParkingMesto);
            this.Controls.Add(this.groupBox1);
            this.Name = "AzurirajParkingMesto";
            this.Text = "Azuriraj Parking Mesto";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbxStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAzurirajParkingMesto;
        private System.Windows.Forms.TextBox tbxSprat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxKategorija;
    }
}