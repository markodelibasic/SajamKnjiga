using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Kupovina
    {
        public Posetilac Posetilac { get; set; } = null!;
        public Knjiga Knjiga { get; set; } = null!;

        public DateTime DatumKupovine { get; set; }

        public int Ocena { get; set; }

        public string Komentar { get; set; } = "";
    }
}
