using SajamKnjiga.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Autor : ISerializable
    {
        public int Id { get; set; }

        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public DateTime DatumRodjenja { get; set; }
        public int AdresaId { get; set; }
        public Adresa Adresa { get; set; } = null!;
        public string Telefon { get; set; } = "";
        public string Email { get; set; } = "";
        public string BrojLicneKarte { get; set; } = "";
        public int GodineIskustva { get; set; }

        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Ime,
                Prezime,
                DatumRodjenja.ToString("yyyy-MM-dd",
                    CultureInfo.InvariantCulture),
                AdresaId.ToString(),
                Telefon,
                Email,
                BrojLicneKarte,
                GodineIskustva.ToString()
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Ime = values[1];
            Prezime = values[2];

            DatumRodjenja = DateTime.ParseExact(
                values[3], "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            AdresaId = int.Parse(values[4]);
            Telefon = values[5];
            Email = values[6];
            BrojLicneKarte = values[7];
            GodineIskustva = int.Parse(values[8]);
        }
    }
}
