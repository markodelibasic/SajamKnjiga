using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Models
{
    public enum StatusPosetioca
    {
        R,V
    }
    public class Posetilac
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";

        public DateTime DatumRodjenja { get; set; }

        public Adresa Adresa { get; set; } = null!;

        public string KontaktTelefon { get; set; } = "";
        public string Email { get; set; } = "";

        public string BrojClanskeKarte { get; set; } = "";

        public int TrenutnaGodinaClanstva { get; set; }

        public StatusPosetioca Status { get; set; }

        public double ProsecnaOcenaRecenzija { get; set; }

        public List<Kupovina> Kupovine { get; set; }
            = new List<Kupovina>();

        public List<Knjiga> ListaZelja { get; set; }
            = new List<Knjiga>();
    }
}
