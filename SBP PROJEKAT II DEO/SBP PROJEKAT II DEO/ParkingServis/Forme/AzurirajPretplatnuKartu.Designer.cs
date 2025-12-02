namespace ParkingServis.Forme
{
    partial class AzurirajPretplatnuKartu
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
            this.dtpDatumOd = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpDatumDo = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbxOperater = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnIzaberiPM = new System.Windows.Forms.Button();
            this.tbxParkingMesto = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAzurirajPretplatnuKartu = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpDatumOd
            // 
            this.dtpDatumOd.Location = new System.Drawing.Point(119, 113);
            this.dtpDatumOd.Name = "dtpDatumOd";
            this.dtpDatumOd.Size = new System.Drawing.Size(243, 22);
            this.dtpDatumOd.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(37, 147);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Datum do:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(37, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Datum od:";
            // 
            // dtpDatumDo
            // 
            this.dtpDatumDo.Location = new System.Drawing.Point(119, 147);
            this.dtpDatumDo.Name = "dtpDatumDo";
            this.dtpDatumDo.Size = new System.Drawing.Size(243, 22);
            this.dtpDatumDo.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbxOperater);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnIzaberiPM);
            this.groupBox1.Controls.Add(this.tbxParkingMesto);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpDatumOd);
            this.groupBox1.Controls.Add(this.dtpDatumDo);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(372, 178);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Osnovni podaci o pretplatnoj karti";
            // 
            // cbxOperater
            // 
            this.cbxOperater.FormattingEnabled = true;
            this.cbxOperater.Location = new System.Drawing.Point(119, 34);
            this.cbxOperater.Name = "cbxOperater";
            this.cbxOperater.Size = new System.Drawing.Size(123, 24);
            this.cbxOperater.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(37, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Operater:";
            // 
            // btnIzaberiPM
            // 
            this.btnIzaberiPM.BackColor = System.Drawing.SystemColors.Info;
            this.btnIzaberiPM.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnIzaberiPM.Location = new System.Drawing.Point(272, 67);
            this.btnIzaberiPM.Name = "btnIzaberiPM";
            this.btnIzaberiPM.Size = new System.Drawing.Size(90, 28);
            this.btnIzaberiPM.TabIndex = 2;
            this.btnIzaberiPM.Text = "Izaberi";
            this.btnIzaberiPM.UseVisualStyleBackColor = false;
            this.btnIzaberiPM.Click += new System.EventHandler(this.btnIzaberiPM_Click);
            // 
            // tbxParkingMesto
            // 
            this.tbxParkingMesto.Location = new System.Drawing.Point(119, 70);
            this.tbxParkingMesto.Name = "tbxParkingMesto";
            this.tbxParkingMesto.Size = new System.Drawing.Size(123, 22);
            this.tbxParkingMesto.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(9, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Parking mesto:";
            // 
            // btnAzurirajPretplatnuKartu
            // 
            this.btnAzurirajPretplatnuKartu.BackColor = System.Drawing.SystemColors.Info;
            this.btnAzurirajPretplatnuKartu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAzurirajPretplatnuKartu.Location = new System.Drawing.Point(251, 201);
            this.btnAzurirajPretplatnuKartu.Name = "btnAzurirajPretplatnuKartu";
            this.btnAzurirajPretplatnuKartu.Size = new System.Drawing.Size(131, 35);
            this.btnAzurirajPretplatnuKartu.TabIndex = 5;
            this.btnAzurirajPretplatnuKartu.Text = "Azuriraj";
            this.btnAzurirajPretplatnuKartu.UseVisualStyleBackColor = false;
            this.btnAzurirajPretplatnuKartu.Click += new System.EventHandler(this.btnAzurirajPretplatnuKartu_Click);
            // 
            // AzurirajPretplatnuKartu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(394, 248);
            this.Controls.Add(this.btnAzurirajPretplatnuKartu);
            this.Controls.Add(this.groupBox1);
            this.Name = "AzurirajPretplatnuKartu";
            this.Text = "Azuriraj Pretplatnu Kartu";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDatumOd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDatumDo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnIzaberiPM;
        private System.Windows.Forms.TextBox tbxParkingMesto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAzurirajPretplatnuKartu;
        private System.Windows.Forms.ComboBox cbxOperater;
        private System.Windows.Forms.Label label4;
    }
}