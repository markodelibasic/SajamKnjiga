using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Izdavac
    {
        public string Sifra { get; set; } = "";
        public string Naziv { get; set; } = "";

        public Autor SefIzdavaca { get; set; }

        public List<Autor> Autori { get; set; } = new List<Autor>();

        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();
    }
}
