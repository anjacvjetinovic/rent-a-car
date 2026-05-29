namespace Projekat2TVP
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
            this.dgVozila = new System.Windows.Forms.DataGridView();
            this.cmbKategorija = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOd = new System.Windows.Forms.TextBox();
            this.txtDo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnDodajRez = new System.Windows.Forms.Button();
            this.btnDodajV = new System.Windows.Forms.Button();
            this.btnIzvestaj = new System.Windows.Forms.Button();
            this.lblPopularno = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgVozila)).BeginInit();
            this.SuspendLayout();
            // 
            // dgVozila
            // 
            this.dgVozila.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgVozila.Location = new System.Drawing.Point(12, 12);
            this.dgVozila.Name = "dgVozila";
            this.dgVozila.RowHeadersWidth = 51;
            this.dgVozila.RowTemplate.Height = 24;
            this.dgVozila.Size = new System.Drawing.Size(966, 252);
            this.dgVozila.TabIndex = 1;
            this.dgVozila.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVozila_CellContentClick);
            // 
            // cmbKategorija
            // 
            this.cmbKategorija.FormattingEnabled = true;
            this.cmbKategorija.Location = new System.Drawing.Point(12, 375);
            this.cmbKategorija.Name = "cmbKategorija";
            this.cmbKategorija.Size = new System.Drawing.Size(179, 24);
            this.cmbKategorija.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 344);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Kategorije vozila:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(245, 287);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Filtriranje po ceni:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(239, 321);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "OD:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(239, 350);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "DO:";
            // 
            // txtOd
            // 
            this.txtOd.Location = new System.Drawing.Point(275, 315);
            this.txtOd.Name = "txtOd";
            this.txtOd.Size = new System.Drawing.Size(100, 22);
            this.txtOd.TabIndex = 10;
            // 
            // txtDo
            // 
            this.txtDo.Location = new System.Drawing.Point(275, 344);
            this.txtDo.Name = "txtDo";
            this.txtDo.Size = new System.Drawing.Size(100, 22);
            this.txtDo.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(245, 392);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "Filtriranje po datumu:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(230, 436);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(30, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "OD:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(230, 470);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "DO:";
            // 
            // dtpOd
            // 
            this.dtpOd.Location = new System.Drawing.Point(275, 430);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(200, 22);
            this.dtpOd.TabIndex = 15;
            // 
            // dtpDo
            // 
            this.dtpDo.Location = new System.Drawing.Point(274, 465);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(200, 22);
            this.dtpDo.TabIndex = 16;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(520, 440);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(131, 47);
            this.btnFilter.TabIndex = 17;
            this.btnFilter.Text = "Filtriraj";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnDodajRez
            // 
            this.btnDodajRez.Location = new System.Drawing.Point(747, 270);
            this.btnDodajRez.Name = "btnDodajRez";
            this.btnDodajRez.Size = new System.Drawing.Size(132, 50);
            this.btnDodajRez.TabIndex = 18;
            this.btnDodajRez.Text = "Dodaj rezervaciju";
            this.btnDodajRez.UseVisualStyleBackColor = true;
            this.btnDodajRez.Click += new System.EventHandler(this.btnDodajRez_Click);
            // 
            // btnDodajV
            // 
            this.btnDodajV.Location = new System.Drawing.Point(747, 333);
            this.btnDodajV.Name = "btnDodajV";
            this.btnDodajV.Size = new System.Drawing.Size(132, 50);
            this.btnDodajV.TabIndex = 19;
            this.btnDodajV.Text = "Dodaj vozilo";
            this.btnDodajV.UseVisualStyleBackColor = true;
            this.btnDodajV.Click += new System.EventHandler(this.btnDodajV_Click);
            // 
            // btnIzvestaj
            // 
            this.btnIzvestaj.Location = new System.Drawing.Point(747, 402);
            this.btnIzvestaj.Name = "btnIzvestaj";
            this.btnIzvestaj.Size = new System.Drawing.Size(132, 50);
            this.btnIzvestaj.TabIndex = 20;
            this.btnIzvestaj.Text = "Izvestaj";
            this.btnIzvestaj.UseVisualStyleBackColor = true;
            this.btnIzvestaj.Click += new System.EventHandler(this.btnIzvestaj_Click);
            // 
            // lblPopularno
            // 
            this.lblPopularno.AutoSize = true;
            this.lblPopularno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPopularno.Location = new System.Drawing.Point(744, 520);
            this.lblPopularno.Name = "lblPopularno";
            this.lblPopularno.Size = new System.Drawing.Size(23, 25);
            this.lblPopularno.TabIndex = 21;
            this.lblPopularno.Text = "L";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(743, 486);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 20);
            this.label8.TabIndex = 22;
            this.label8.Text = "Animacija";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 583);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblPopularno);
            this.Controls.Add(this.btnIzvestaj);
            this.Controls.Add(this.btnDodajV);
            this.Controls.Add(this.btnDodajRez);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dtpDo);
            this.Controls.Add(this.dtpOd);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtDo);
            this.Controls.Add(this.txtOd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbKategorija);
            this.Controls.Add(this.dgVozila);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgVozila)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgVozila;
        private System.Windows.Forms.ComboBox cmbKategorija;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtOd;
        private System.Windows.Forms.TextBox txtDo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnDodajRez;
        private System.Windows.Forms.Button btnDodajV;
        private System.Windows.Forms.Button btnIzvestaj;
        private System.Windows.Forms.Label lblPopularno;
        private System.Windows.Forms.Label label8;
    }
}

