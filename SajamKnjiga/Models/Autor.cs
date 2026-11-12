using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Autor
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public DateTime DatumRodjenja { get; set; }
        public Adresa Adresa { get; set; }
        public string Telefon { get; set; } = "";
        public string Email { get; set; } = "";
        public string BrojLicneKarte { get; set; } = "";
        public int GodineIskustva { get; set; }

        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();
    }
}
