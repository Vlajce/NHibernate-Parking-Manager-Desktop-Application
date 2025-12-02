namespace ParkingServis.Forme
{
    partial class IzaberiPM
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
            this.listaSlobodnihPM = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnZauzmi = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listaSlobodnihPM
            // 
            this.listaSlobodnihPM.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listaSlobodnihPM.FullRowSelect = true;
            this.listaSlobodnihPM.GridLines = true;
            this.listaSlobodnihPM.HideSelection = false;
            this.listaSlobodnihPM.Location = new System.Drawing.Point(14, 20);
            this.listaSlobodnihPM.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.listaSlobodnihPM.MultiSelect = false;
            this.listaSlobodnihPM.Name = "listaSlobodnihPM";
            this.listaSlobodnihPM.Size = new System.Drawing.Size(457, 253);
            this.listaSlobodnihPM.TabIndex = 0;
            this.listaSlobodnihPM.UseCompatibleStateImageBehavior = false;
            this.listaSlobodnihPM.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Sprat";
            this.columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Kategorija";
            this.columnHeader3.Width = 200;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.groupBox1.Controls.Add(this.listaSlobodnihPM);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(16, 21);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(485, 288);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Lista Svih Slobodnih Parking Mesta";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnZauzmi
            // 
            this.btnZauzmi.BackColor = System.Drawing.SystemColors.Info;
            this.btnZauzmi.Location = new System.Drawing.Point(164, 313);
            this.btnZauzmi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnZauzmi.Name = "btnZauzmi";
            this.btnZauzmi.Size = new System.Drawing.Size(161, 42);
            this.btnZauzmi.TabIndex = 2;
            this.btnZauzmi.Text = "Zauzmi Parking Mesto";
            this.btnZauzmi.UseVisualStyleBackColor = false;
            this.btnZauzmi.Click += new System.EventHandler(this.btnZauzmi_Click);
            // 
            // IzaberiPM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(519, 366);
            this.Controls.Add(this.btnZauzmi);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "IzaberiPM";
            this.Text = "Izaberi parking mesto";
            this.Load += new System.EventHandler(this.IzaberiPM_Load_1);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listaSlobodnihPM;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnZauzmi;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
    }
}