using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Knjiga
    {
        public string ISBN { get; set; } = "";
        public string Naziv { get; set; } = "";
        public string Zanr { get; set; } = "";
        public int GodinaIzdanja { get; set; }
        public decimal Cena { get; set; }
        public int BrojStrana { get; set; }

        public List<Autor> Autori { get; set; } = new List<Autor>();

        public Izdavac Izdavac { get; set; }

        public List<Posetilac> Kupili { get; set; } = new List<Posetilac>();

        public List<Posetilac> ListaZelja { get; set; } = new List<Posetilac>();
    }
}
