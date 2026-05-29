using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projekat2TVP
{
    public partial class DodajVozilo : Form
    {
        private string connStr;
        List<Vozilo> vozila = new List<Vozilo>();

        public DodajVozilo(string connectionString)
        {
            InitializeComponent();

            connStr = connectionString;
            UcitajKategorije();
        }

        private void UcitajKategorije()
        {
            List<Kategorija> kategorije = new List<Kategorija>();

            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Kategorija";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        kategorije.Add(new Kategorija
                        {
                            ID_kategorije = Convert.ToInt32(reader["id_kategorije"]),
                            Naziv = reader["naziv"].ToString(),
                            Opis = reader["opis"].ToString()
                        });
                    }
                }
            }
            cbKategorija.DataSource = kategorije;
            cbKategorija.DisplayMember = "Naziv";
            cbKategorija.ValueMember = "ID_kategorije";
            cbKategorija.SelectedIndex = -1;
        }    
        
        private void btnDodajKat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazivKategorije.Text) || string.IsNullOrWhiteSpace(txtOpis.Text)) {
                MessageBox.Show("Popunite sva polja!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connStr)) {
                conn.Open();
                string querry = "INSERT INTO Kategorija (naziv, opis) VALUES (@naziv, @opis)";
                using (OleDbCommand cmd = new OleDbCommand(querry, conn)) {
                    cmd.Parameters.AddWithValue("@naziv", txtNazivKategorije.Text);
                    cmd.Parameters.AddWithValue("@opis", txtOpis.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kategorija je usesno dodata!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNazivKategorije.Clear();
            txtOpis.Clear();

            UcitajKategorije();
            this.DialogResult = DialogResult.OK;
        }

        private void btnDodajVozilo_Click(object sender, EventArgs e)
        {
            if (cbKategorija.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtNazivVozila.Text) ||
                string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtGodProizv.Text) ||
                string.IsNullOrWhiteSpace(txtCenaPoSatu.Text)) {
                    MessageBox.Show("Morate da popunite sva polja!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            int idKategorije = (int)cbKategorija.SelectedValue;
            string naziv = txtNazivVozila.Text;
            string marka = txtMarka.Text;
            string model = txtModel.Text;
            int godProizvodnje = int.Parse(txtGodProizv.Text);
            decimal cena = decimal.Parse(txtCenaPoSatu.Text);

            using (OleDbConnection conn = new OleDbConnection(connStr)) {
                conn.Open();
                string querry = "INSERT INTO Vozilo (id_kategorije, naziv, marka, model, godina_proizvodnje, cena_po_satu)" +
                                "VALUES (@kategorija, @naziv, @marka, @model, @godina, @cena)";
                using (OleDbCommand cmd = new OleDbCommand(querry, conn)) {
                    cmd.Parameters.AddWithValue("@kategorija", idKategorije);
                    cmd.Parameters.AddWithValue("@naziv", naziv);
                    cmd.Parameters.AddWithValue("@marka", marka);
                    cmd.Parameters.AddWithValue("@model", model);
                    cmd.Parameters.AddWithValue("@godina", godProizvodnje);
                    cmd.Parameters.AddWithValue("@cena", cena);
                    cmd.ExecuteNonQuery();
                }

                string getIdQuerry = "SELECT @@IDENTITY";
                int voziloId = Convert.ToInt32(new OleDbCommand(getIdQuerry, conn).ExecuteScalar());

                Vozilo novoVozilo = new Vozilo
                {
                    ID_vozila = voziloId,
                    ID_kategorije = idKategorije,
                    Naziv = naziv,
                    Marka = marka,
                    Model = model,
                    God_proizv = godProizvodnje,
                    Cena_po_satu = cena
                };
                vozila.Add(novoVozilo);
            }

            MessageBox.Show("Uspesno ste dodali vozilo!", "Obavestenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;    // !!!!!!!!!!
            this.Close();
        }
    }
}
