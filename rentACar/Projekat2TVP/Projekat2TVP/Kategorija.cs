using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat2TVP
{
    public class Kategorija
    {
        int id_kategorije;
        string naziv, opis;

        //konstruktori
        public Kategorija() { }
        public Kategorija(int id_kategorije, string naziv, string opis)
        {
            this.id_kategorije = id_kategorije;
            this.naziv = naziv;
            this.opis = opis;
        }

        // getteri i setteri
        public int ID_kategorije {
            get { return id_kategorije; }
            set { id_kategorije = value; }
        }

        public string Naziv
        {
            get { return naziv; }
            set { naziv = value; }
        }

        public string Opis
        {
            get { return opis; }
            set { opis = value; }
        }
    }
}
