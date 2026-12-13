using SajamKnjiga.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Knjiga : ISerializable
    {
        public int Id { get; set; }

        public string ISBN { get; set; } = "";
        public string Naziv { get; set; } = "";
        public string Zanr { get; set; } = "";
        public int GodinaIzdanja { get; set; }
        public decimal Cena { get; set; }
        public int BrojStrana { get; set; }

        public List<Autor> Autori { get; set; } = new List<Autor>();

        public int IzdavacId { get; set; }
        public Izdavac Izdavac { get; set; } = null!;

        public List<Posetilac> Kupili { get; set; } = new List<Posetilac>();

        public List<Posetilac> ListaZelja { get; set; } = new List<Posetilac>();

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                ISBN,
                Naziv,
                Zanr,
                GodinaIzdanja.ToString(),
                Cena.ToString(CultureInfo.InvariantCulture),
                BrojStrana.ToString(),
                IzdavacId.ToString()
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ISBN = values[1];
            Naziv = values[2];
            Zanr = values[3];
            GodinaIzdanja = int.Parse(values[4]);

            Cena = decimal.Parse(values[5],
                CultureInfo.InvariantCulture);

            BrojStrana = int.Parse(values[6]);
            IzdavacId = int.Parse(values[7]);
        }
    }
}
