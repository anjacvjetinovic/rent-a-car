namespace Projekat2TVP
{
    partial class DodajRez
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
            this.dgRez = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbVozilo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numSatiPocetak = new System.Windows.Forms.NumericUpDown();
            this.numMinutiPocetak = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numSatiKraj = new System.Windows.Forms.NumericUpDown();
            this.numMinutiKraj = new System.Windows.Forms.NumericUpDown();
            this.dtpKraj = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.txtPrezime = new System.Windows.Forms.TextBox();
            this.txtAdresa = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtVozacka = new System.Windows.Forms.TextBox();
            this.btnSacuvaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisiRez = new System.Windows.Forms.Button();
            this.dtpPocetak = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgRez)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatiPocetak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutiPocetak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatiKraj)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutiKraj)).BeginInit();
            this.SuspendLayout();
            // 
            // dgRez
            // 
            this.dgRez.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgRez.Location = new System.Drawing.Point(12, 39);
            this.dgRez.Name = "dgRez";
            this.dgRez.RowHeadersWidth = 51;
            this.dgRez.RowTemplate.Height = 24;
            this.dgRez.Size = new System.Drawing.Size(871, 185);
            this.dgRez.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(354, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "Rezervacija vozila";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 263);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Izaberi vozilo:";
            // 
            // cmbVozilo
            // 
            this.cmbVozilo.FormattingEnabled = true;
            this.cmbVozilo.Location = new System.Drawing.Point(176, 259);
            this.cmbVozilo.Name = "cmbVozilo";
            this.cmbVozilo.Size = new System.Drawing.Size(194, 24);
            this.cmbVozilo.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 308);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "OD:";
            // 
            // numSatiPocetak
            // 
            this.numSatiPocetak.Location = new System.Drawing.Point(61, 302);
            this.numSatiPocetak.Name = "numSatiPocetak";
            this.numSatiPocetak.Size = new System.Drawing.Size(48, 22);
            this.numSatiPocetak.TabIndex = 14;
            // 
            // numMinutiPocetak
            // 
            this.numMinutiPocetak.Location = new System.Drawing.Point(115, 302);
            this.numMinutiPocetak.Name = "numMinutiPocetak";
            this.numMinutiPocetak.Size = new System.Drawing.Size(48, 22);
            this.numMinutiPocetak.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 342);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "DO:";
            // 
            // numSatiKraj
            // 
            this.numSatiKraj.Location = new System.Drawing.Point(61, 336);
            this.numSatiKraj.Name = "numSatiKraj";
            this.numSatiKraj.Size = new System.Drawing.Size(48, 22);
            this.numSatiKraj.TabIndex = 18;
            // 
            // numMinutiKraj
            // 
            this.numMinutiKraj.Location = new System.Drawing.Point(115, 336);
            this.numMinutiKraj.Name = "numMinutiKraj";
            this.numMinutiKraj.Size = new System.Drawing.Size(48, 22);
            this.numMinutiKraj.TabIndex = 19;
            // 
            // dtpKraj
            // 
            this.dtpKraj.CustomFormat = "MMMM dd \"at\" t:mm tt";
            this.dtpKraj.Location = new System.Drawing.Point(185, 337);
            this.dtpKraj.Name = "dtpKraj";
            this.dtpKraj.Size = new System.Drawing.Size(222, 22);
            this.dtpKraj.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(539, 262);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 16);
            this.label9.TabIndex = 21;
            this.label9.Text = "KLIJENT";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(579, 307);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 16);
            this.label5.TabIndex = 22;
            this.label5.Text = "Ime";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(555, 351);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 16);
            this.label6.TabIndex = 23;
            this.label6.Text = "Prezime";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(555, 394);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 16);
            this.label7.TabIndex = 24;
            this.label7.Text = "Adresa";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(553, 431);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 16);
            this.label8.TabIndex = 25;
            this.label8.Text = "Telefon";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(485, 475);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 16);
            this.label10.TabIndex = 26;
            this.label10.Text = "Vozacka kategorija";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(641, 301);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(100, 22);
            this.txtIme.TabIndex = 27;
            // 
            // txtPrezime
            // 
            this.txtPrezime.Location = new System.Drawing.Point(641, 342);
            this.txtPrezime.Name = "txtPrezime";
            this.txtPrezime.Size = new System.Drawing.Size(100, 22);
            this.txtPrezime.TabIndex = 28;
            // 
            // txtAdresa
            // 
            this.txtAdresa.Location = new System.Drawing.Point(641, 388);
            this.txtAdresa.Name = "txtAdresa";
            this.txtAdresa.Size = new System.Drawing.Size(100, 22);
            this.txtAdresa.TabIndex = 29;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(641, 425);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(100, 22);
            this.txtTelefon.TabIndex = 30;
            // 
            // txtVozacka
            // 
            this.txtVozacka.Location = new System.Drawing.Point(641, 469);
            this.txtVozacka.Name = "txtVozacka";
            this.txtVozacka.Size = new System.Drawing.Size(100, 22);
            this.txtVozacka.TabIndex = 31;
            // 
            // btnSacuvaj
            // 
            this.btnSacuvaj.Location = new System.Drawing.Point(797, 263);
            this.btnSacuvaj.Name = "btnSacuvaj";
            this.btnSacuvaj.Size = new System.Drawing.Size(126, 45);
            this.btnSacuvaj.TabIndex = 32;
            this.btnSacuvaj.Text = "Sacuvaj";
            this.btnSacuvaj.UseVisualStyleBackColor = true;
            this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
            // 
            // btnIzmeni
            // 
            this.btnIzmeni.Location = new System.Drawing.Point(797, 337);
            this.btnIzmeni.Name = "btnIzmeni";
            this.btnIzmeni.Size = new System.Drawing.Size(126, 45);
            this.btnIzmeni.TabIndex = 33;
            this.btnIzmeni.Text = "Izmeni";
            this.btnIzmeni.UseVisualStyleBackColor = true;
            this.btnIzmeni.Click += new System.EventHandler(this.btnIzmeni_Click);
            // 
            // btnObrisiRez
            // 
            this.btnObrisiRez.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnObrisiRez.Location = new System.Drawing.Point(797, 414);
            this.btnObrisiRez.Name = "btnObrisiRez";
            this.btnObrisiRez.Size = new System.Drawing.Size(126, 45);
            this.btnObrisiRez.TabIndex = 34;
            this.btnObrisiRez.Text = "Obriši";
            this.btnObrisiRez.UseVisualStyleBackColor = true;
            this.btnObrisiRez.Click += new System.EventHandler(this.btnObrisiRez_Click);
            // 
            // dtpPocetak
            // 
            this.dtpPocetak.CustomFormat = "MMMM dd \"at\" t:mm tt";
            this.dtpPocetak.Location = new System.Drawing.Point(176, 303);
            this.dtpPocetak.Name = "dtpPocetak";
            this.dtpPocetak.Size = new System.Drawing.Size(222, 22);
            this.dtpPocetak.TabIndex = 35;
            // 
            // DodajRez
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 560);
            this.Controls.Add(this.dtpPocetak);
            this.Controls.Add(this.btnObrisiRez);
            this.Controls.Add(this.btnIzmeni);
            this.Controls.Add(this.btnSacuvaj);
            this.Controls.Add(this.txtVozacka);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtAdresa);
            this.Controls.Add(this.txtPrezime);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dtpKraj);
            this.Controls.Add(this.numMinutiKraj);
            this.Controls.Add(this.numSatiKraj);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numMinutiPocetak);
            this.Controls.Add(this.numSatiPocetak);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbVozilo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgRez);
            this.Name = "DodajRez";
            this.Text = "DodajRez";
            ((System.ComponentModel.ISupportInitialize)(this.dgRez)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatiPocetak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutiPocetak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatiKraj)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinutiKraj)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgRez;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbVozilo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numSatiPocetak;
        private System.Windows.Forms.NumericUpDown numMinutiPocetak;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numSatiKraj;
        private System.Windows.Forms.NumericUpDown numMinutiKraj;
        private System.Windows.Forms.DateTimePicker dtpKraj;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.TextBox txtPrezime;
        private System.Windows.Forms.TextBox txtAdresa;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtVozacka;
        private System.Windows.Forms.Button btnSacuvaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisiRez;
        private System.Windows.Forms.DateTimePicker dtpPocetak;
    }
}