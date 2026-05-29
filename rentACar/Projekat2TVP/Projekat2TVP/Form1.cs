using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projekat2TVP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Vozilo> vozila = new List<Vozilo>();
        List<Rezervacija> rezervacije = new List<Rezervacija>();
        List<Kategorija> kategorije = new List<Kategorija>();

        string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\Desktop\II_projekat_NRT_14723\RentACarDB.accdb";

        private void dgVozila_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UcitajKategorije();
            UcitajVozila();
            UcitajRezervacije();
            PrikaziVozila(vozila);
            PokreniAnimaciju();
        }
       
        private void UcitajVozila()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();

            string querry = "SELECT * FROM Vozilo";
            OleDbCommand cmd = new OleDbCommand(querry, conn);
            OleDbDataReader reader = cmd.ExecuteReader();

            while (reader.Read()){
                vozila.Add(new Vozilo{    
                     ID_vozila = (int)reader["id_vozila"],
                     ID_kategorije = (int)reader["id_kategorije"],
                     Naziv = reader["naziv"].ToString(),
                     Marka = reader["marka"].ToString(),
                     Model = reader["model"].ToString(),
                     God_proizv = (int)reader["godina_proizvodnje"],
                     Cena_po_satu = Convert.ToDecimal(reader["cena_po_satu"])
                });
            }
            reader.Close();
            conn.Close();
        }

        private void PrikaziVozila(List<Vozilo> lista)
        {
            dgVozila.DataSource = null; // resetujemo
            dgVozila.DataSource = lista;
        }

        public void UcitajRezervacije() {
            using (OleDbConnection conn = new OleDbConnection(connStr)){
                conn.Open();
                string querry = "SELECT * FROM Rezervacija";
                using (OleDbCommand cmd = new OleDbCommand(querry, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader()) {
                    rezervacije.Clear();
                    while (reader.Read()) {
                        rezervacije.Add(new Rezervacija{
                            ID_rezervacije = reader["id_rezervacija"] != DBNull.Value ? Convert.ToInt32(reader["id_rezervacija"]) : 0,
                            ID_vozila = reader["id_vozila"] != DBNull.Value ? Convert.ToInt32(reader["id_vozila"]) : 0,
                            ID_klijenta = reader["id_klijenta"] != DBNull.Value ? Convert.ToInt32(reader["id_klijenta"]) : 0,
                            DatumVreme_pocetka = reader["datumVreme_pocetka"] != DBNull.Value ? Convert.ToDateTime(reader["datumVreme_pocetka"]) : DateTime.MinValue,
                            DatumVreme_kraja = reader["datumVreme_kraja"] != DBNull.Value ? Convert.ToDateTime(reader["datumVreme_kraja"]) : DateTime.MinValue,
                            Cena = reader["cena"] != DBNull.Value ? Convert.ToDecimal(reader["cena"]) : 0
                        });
                    }
                }
            }
        }

        public void UcitajKategorije() {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();

            string querry = "SELECT * FROM Kategorija";
            OleDbCommand cmd = new OleDbCommand(querry, conn);
            OleDbDataReader reader = cmd.ExecuteReader();

            while (reader.Read()) {
                kategorije.Add(new Kategorija{
                    ID_kategorije = (int)reader["id_kategorije"],
                    Naziv = reader["naziv"].ToString(),
                    Opis = reader["opis"].ToString()
                });
            }
            reader.Close();
            conn.Close();

            cmbKategorija.DataSource = null;
            cmbKategorija.DataSource = kategorije;
            cmbKategorija.DisplayMember = "Naziv";
            cmbKategorija.ValueMember = "ID_kategorije";
            cmbKategorija.SelectedIndex = -1;
        }

        private void btnFilter_Click(object sender, EventArgs e)
         {
            List<Vozilo> filtriranaV = new List<Vozilo>();

            DateTime datumOd = dtpOd.Value.Date;
            DateTime datumDo = dtpDo.Value.Date;

            foreach (var v in vozila) {
                 if (cmbKategorija.SelectedIndex != -1 && v.ID_kategorije != (int)cmbKategorija.SelectedValue)
                     continue;

                 decimal cenaOd, cenaDo;
                 if (!decimal.TryParse(txtOd.Text, out cenaOd))
                     cenaOd = 0;
                 if (!decimal.TryParse(txtDo.Text, out cenaDo))
                     cenaDo = decimal.MaxValue;

                 if (v.Cena_po_satu < cenaOd || v.Cena_po_satu > cenaDo)
                     continue;

                var rezZaVozilo = rezervacije.Where(r => r.ID_vozila == v.ID_vozila);
                bool zauzeto = rezZaVozilo.Any(r => (datumOd < r.DatumVreme_kraja && datumDo > r.DatumVreme_pocetka));

                if (!zauzeto)
                    filtriranaV.Add(v);
             }
             PrikaziVozila(filtriranaV);
         }

        private void btnDodajRez_Click(object sender, EventArgs e)
        {
          DodajRez forma = new DodajRez(connStr, vozila);
          forma.ShowDialog();
        }

        private void btnDodajV_Click(object sender, EventArgs e)
        {
            DodajVozilo forma = new DodajVozilo(connStr);
            if (forma.ShowDialog() == DialogResult.OK) {
                // da azurira dodata vozila i kategorije u pocetnoj formi!
                kategorije.Clear();
                vozila.Clear();
                UcitajKategorije();
                UcitajVozila();
                PrikaziVozila(vozila);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            vozila.Clear();
            kategorije.Clear();

            UcitajVozila();
            UcitajKategorije();
            PrikaziVozila(vozila);
        }

        private void btnIzvestaj_Click(object sender, EventArgs e)
        {
            Izvestaj izvestaj = new Izvestaj();
            izvestaj.ShowDialog();
        }

        
        private Vozilo NajpopularnijeVozilo()
        {
            if (rezervacije.Count == 0)
                return null;

            var grupisano = rezervacije
                .GroupBy(r => r.ID_vozila)
                .Select(g => new { VoziloID = g.Key, BrojRezervacija = g.Count() })
                .OrderByDescending(x => x.BrojRezervacija)
                .FirstOrDefault();

            if (grupisano == null)
                return null;

           return vozila.FirstOrDefault(v => v.ID_vozila == grupisano.VoziloID);   
        }

        // animacija
        private CancellationTokenSource ctsAnimacija;
        private async void PokreniAnimaciju()
        {
            Vozilo voz = NajpopularnijeVozilo();
            if (voz == null){
                lblPopularno.Text = "Nema rezervacija!";
                return;
            }

            lblPopularno.Text = voz.Naziv;

            Color[] boje = new Color[]{
                Color.Red,
                Color.Blue,
                Color.Green,
                Color.Orange,
                Color.Gold,
                Color.Purple,
                Color.Cyan
            };

            int indexBoje = 0;

            ctsAnimacija = new CancellationTokenSource();
            var token = ctsAnimacija.Token;

            try{
                while (!token.IsCancellationRequested){
                    lblPopularno.ForeColor = boje[indexBoje];
                    indexBoje = (indexBoje + 1) % boje.Length;

                    await Task.Delay(300, token); // svaka 0.3s menja boju
                }
            }
            catch (TaskCanceledException){
                // animacija zaustavljena
            }
        }

        private void ZaustaviAnimaciju()
        {
            if (ctsAnimacija != null){
                ctsAnimacija.Cancel();
                ctsAnimacija.Dispose();
                ctsAnimacija = null;
            }
        }


    }
}
