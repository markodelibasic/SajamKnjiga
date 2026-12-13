using System;
using System.Collections.Generic;
using System.Text;
using SajamKnjiga.Serialization;

namespace SajamKnjiga.Models
{
    public class Izdavac : ISerializable
    {
        public int Id { get; set; }

        public string Sifra { get; set; } = "";
        public string Naziv { get; set; } = "";

        public int? SefIzdavacaId { get; set; }
        public Autor? SefIzdavaca { get; set; }

        public List<Autor> Autori { get; set; } = new List<Autor>();

        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Sifra,
                Naziv,
                SefIzdavacaId?.ToString() ?? ""
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Sifra = values[1];
            Naziv = values[2];

            SefIzdavacaId = string.IsNullOrWhiteSpace(values[3])
                ? null
                : int.Parse(values[3]);
        }
    }
}
