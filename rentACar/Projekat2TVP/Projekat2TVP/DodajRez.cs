using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;

namespace Projekat2TVP
{
    public partial class DodajRez : Form
    {
        private string connStr;

        private List<Vozilo> vozila;
        List<Rezervacija> rezervacije = new List<Rezervacija>();

        public DodajRez(string connectionString, List<Vozilo> listaVozila)
        {
            InitializeComponent();

            connStr = connectionString;

            vozila = listaVozila;
            PopuniComboVozila();
            UciajRezervacije();
            PrikaziRezervacije();

            // podesavanje numericUpDown kontrola
            // sati
            numSatiPocetak.Minimum = 0;
            numSatiPocetak.Maximum = 23;
            numSatiKraj.Minimum = 0;
            numSatiKraj.Maximum = 23;

            // minuti
            numMinutiPocetak.Minimum = 0;
            numMinutiPocetak.Maximum = 59;
            numMinutiKraj.Minimum = 0;
            numMinutiKraj.Maximum = 59;
        }

        private void PopuniComboVozila()
        {
            cmbVozilo.DataSource = vozila;
            cmbVozilo.DisplayMember = "Naziv";
            cmbVozilo.ValueMember = "ID_vozila";
            cmbVozilo.SelectedIndex = -1;
        }


        private void UciajRezervacije()
        {
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();
                string querry = "SELECT * FROM Rezervacija";
                using (OleDbCommand cmd = new OleDbCommand(querry, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    rezervacije.Clear();
                    while (reader.Read())
                    {
                        rezervacije.Add(new Rezervacija
                        {
                            ID_rezervacije = reader["id_rezervacija"] != DBNull.Value ? Convert.ToInt32(reader["id_rezervacija"]) : 0,
                            ID_vozila = reader["id_vozila"] != DBNull.Value ? Convert.ToInt32(reader["id_vozila"]) : 0,
                            ID_klijenta = reader["id_klijenta"] != DBNull.Value ? Convert.ToInt32(reader["id_klijenta"]) : 0,
                            DatumVreme_pocetka = reader["datumVreme_pocetka"] != DBNull.Value ? Convert.ToDateTime(reader["datumVreme_pocetka"]) : DateTime.MinValue,
                            DatumVreme_kraja = reader["datumVreme_kraja"] != DBNull.Value ? Convert.ToDateTime(reader["datumVreme_kraja"]) : DateTime.MinValue,
                            Cena = reader["cena"] != DBNull.Value ? Convert.ToInt32(reader["cena"]) : 0
                        });
                    }
                }
            }
        }

        private void PrikaziRezervacije()
        {
            dgRez.DataSource = null;
            dgRez.DataSource = rezervacije;
            dgRez.Columns["ID_vozila"].HeaderText = "ID vozila";
            dgRez.Columns["ID_klijenta"].HeaderText = "ID kllijenta";
            dgRez.Columns["DatumVreme_pocetka"].HeaderText = "Pocetak";
            dgRez.Columns["DatumVreme_kraja"].HeaderText = "Kraj";
            dgRez.Columns["Cena"].HeaderText = "Cena";
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            DateTime pocetak = dtpPocetak.Value.Date
                .AddHours((double)numSatiPocetak.Value)
                .AddMinutes((double)numMinutiPocetak.Value);
            DateTime kraj = dtpKraj.Value.Date
                .AddHours((double)numSatiKraj.Value)
                .AddMinutes((double)numMinutiKraj.Value);

            // polja klijenta
            if (string.IsNullOrWhiteSpace(txtIme.Text) ||
                string.IsNullOrWhiteSpace(txtPrezime.Text) ||
                string.IsNullOrWhiteSpace(txtAdresa.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtVozacka.Text))
            {
                MessageBox.Show("Popunite sve podatke o klijentu!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // telefon
            string tel = txtTelefon.Text.Trim();
            if (!tel.All(char.IsDigit))
            {
                MessageBox.Show("Telefon mora da sadrzi SAMO cifre!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (tel.Length < 9 || tel.Length > 10)
            {
                MessageBox.Show("Telefon mora da ima 9 ili 10 cifara!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbVozilo.SelectedIndex == -1)
            {
                MessageBox.Show("Morate da izaberete vozilo!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (kraj <= pocetak)
            {
                MessageBox.Show("Krajnji datum mora biti posle pocetnog!!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idVozila = (int)cmbVozilo.SelectedValue;
            foreach (var r in rezervacije){
                if (r.ID_vozila == idVozila){
                    if (!(r.DatumVreme_kraja <= pocetak || r.DatumVreme_pocetka >= kraj)){
                        MessageBox.Show("Zao nam je, vozilo je vec rezervisano u ovom periodu!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }

            // KLIJENT - dodavanje u bazu
            int idKlijenta;
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();
                string querryK = "INSERT INTO Klijent (ime, prezime, adresa, telefon, vozacka_kategorija)" +
                                "VALUES (@ime, @prezime, @adresa, @telefon, @vk)";

                using (OleDbCommand cmd = new OleDbCommand(querryK, conn))
                {
                    cmd.Parameters.AddWithValue("@ime", txtIme.Text);
                    cmd.Parameters.AddWithValue("@prezime", txtPrezime.Text);
                    cmd.Parameters.AddWithValue("@adresa", txtAdresa.Text);
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@vl", txtVozacka.Text);
                    cmd.ExecuteNonQuery();
                }

                string getIdQuerry = "SELECT @@IDENTITY";
                using (OleDbCommand cmd = new OleDbCommand(getIdQuerry, conn))
                {
                    idKlijenta = Convert.ToInt32(cmd.ExecuteScalar());
                }

                Vozilo vozilo = null;
                foreach (var v in vozila){
                    if (v.ID_vozila == idVozila){
                        vozilo = v;
                        break;
                    }
                }

                TimeSpan trajanje = kraj - pocetak;
                int ukupnoMin = (int)trajanje.TotalMinutes;
                decimal cenaPoMin = (decimal)vozilo.Cena_po_satu / 60m;
                int cena = (int)Math.Ceiling(ukupnoMin * cenaPoMin);

                string querryR = "INSERT INTO Rezervacija (id_vozila, id_klijenta, datumVreme_pocetka, datumVreme_kraja, cena) " +
                                  "VALUES (@vozilo, @klijent, @pocetak, @kraj, @cena)";
                using (OleDbCommand cmd = new OleDbCommand(querryR, conn))
                {
                    cmd.Parameters.AddWithValue("@vozilo", idVozila);
                    cmd.Parameters.AddWithValue("@klijent", idKlijenta);
                    cmd.Parameters.AddWithValue("@pocetak", pocetak);
                    cmd.Parameters.AddWithValue("@kraj", kraj);
                    cmd.Parameters.AddWithValue("@cena", cena);
                    cmd.ExecuteNonQuery();
                }
            }

            rezervacije.Clear();
            UciajRezervacije();
            PrikaziRezervacije();

            MessageBox.Show("Klijent i rezervacija uspesno dodati!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();

        }

        private void btnObrisiRez_Click(object sender, EventArgs e) 
        { 
            if (dgRez.CurrentRow == null){
                MessageBox.Show("Izaberite rezervaciju za brisanje!");
                return;
            }

            int idRezervacije = Convert.ToInt32(dgRez.CurrentRow.Cells["ID_rezervacije"].Value);
            
            var potvrda = MessageBox.Show("Da li ste sigurni da zelite da obrisete ovu rezervaciju?", "Potvrda", MessageBoxButtons.YesNo);
            if (potvrda == DialogResult.No){
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connStr)){
                conn.Open();
                string querry = "DELETE FROM Rezervacija WHERE id_rezervacija = @id";
                using (OleDbCommand cmd = new OleDbCommand(querry, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idRezervacije);
                    cmd.ExecuteNonQuery();  // izvrsava upit, 1 ako je sve ok, inace 0
                }
            }
            MessageBox.Show("Rezervacija je uspesno obrisana!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            rezervacije.Clear();
            UciajRezervacije();
            PrikaziRezervacije();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (dgRez.CurrentRow == null){
                MessageBox.Show("Morate da izaberete rezervaciju za izmenu!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idRez = Convert.ToInt32(dgRez.CurrentRow.Cells["ID_rezervacije"].Value);
            DateTime pocetak = dtpPocetak.Value.Date
                .AddHours((double)numSatiPocetak.Value)
                .AddMinutes((double)numMinutiPocetak.Value);
            DateTime kraj = dtpKraj.Value.Date
                .AddHours((double)numSatiKraj.Value)
                .AddMinutes((double)numMinutiKraj.Value);
            int idV = (int)cmbVozilo.SelectedValue;

            if (kraj <= pocetak){
                MessageBox.Show("Kraj mora biti posle pocetka rezervacije!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var r in rezervacije){
                if (r.ID_rezervacije != idRez && r.ID_vozila == idV){
                    if (!(r.DatumVreme_kraja <= pocetak || r.DatumVreme_pocetka >= kraj)){
                        MessageBox.Show("Izabrano vozilo je već rezervisano u ovom periodu!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            Vozilo vozilo = null;
            foreach (var v in vozila){
                if (v.ID_vozila == idV){
                    vozilo = v;
                    break;
                }
            }

            TimeSpan trajanje = kraj - pocetak;
            int ukupnoMinuta = (int)trajanje.TotalMinutes;
            decimal cenaPoMinutu = (decimal)vozilo.Cena_po_satu / 60m;
            int cena = (int)Math.Ceiling(ukupnoMinuta * cenaPoMinutu);

            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE Rezervacija SET id_vozila=@vozilo, datumVreme_pocetka=@pocetak, datumVreme_kraja=@kraj, cena=@cena WHERE id_rezervacija=@id";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@vozilo", idV);
                    cmd.Parameters.AddWithValue("@pocetak", pocetak);
                    cmd.Parameters.AddWithValue("@kraj", kraj);
                    cmd.Parameters.AddWithValue("@cena", cena);
                    cmd.Parameters.AddWithValue("@id", idRez);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Rezervacija izmenjena!" ,"Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
            rezervacije.Clear();
            UciajRezervacije();
            PrikaziRezervacije();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
