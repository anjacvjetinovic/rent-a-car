using System;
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
    public partial class Izvestaj : Form
    {
        public Izvestaj()
        {
            InitializeComponent();
        }

        string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\Desktop\II_projekat_NRT_14723\RentACarDB.accdb";

        private void btnGenerisi_Click(object sender, EventArgs e)
        {
            DateTime od = dtpOd.Value.Date;
            DateTime Do = dtpDo.Value.Date;

            string querry = @"SELECT k.naziv AS Kategorija, COUNT(r.id_rezervacija) AS BrojRezervacija
                 FROM (Kategorija k 
                       INNER JOIN Vozilo v ON k.id_kategorije = v.id_kategorije)
                       INNER JOIN Rezervacija r ON v.id_vozila = r.id_vozila
                 WHERE r.datumVreme_pocetka >= @od AND r.datumVreme_kraja <= @do
                 GROUP BY k.naziv";

            using (OleDbConnection conn = new OleDbConnection(connStr))
            using (OleDbCommand cmd = new OleDbCommand(querry, conn)) {
                cmd.Parameters.AddWithValue("@od", od);
                cmd.Parameters.AddWithValue("@do", Do);

                DataTable table = new DataTable();
                OleDbDataAdapter dataAdapter = new OleDbDataAdapter(cmd);
                dataAdapter.Fill(table);

                dgvIzvestaj.DataSource = table;

                chart1.Series.Clear();
                chart1.Series.Add("Rezervacije");
                chart1.Series["Rezervacije"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;

                foreach (DataRow r in table.Rows) { 
                    string kateg = r["kategorija"].ToString();
                    int br = Convert.ToInt32(r["BrojRezervacija"]);

                    chart1.Series["Rezervacije"].Points.AddXY(kateg, br);
                }
                chart1.Series["Rezervacije"].IsValueShownAsLabel = true;
                chart1.Series["Rezervacije"].Label = "#VALX (#PERCENT{P0})";
            } 

        }
    }
}
