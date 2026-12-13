using SajamKnjiga.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SajamKnjiga.Models
{
    public enum StatusPosetioca
    {
        R,V
    }
    public class Posetilac : ISerializable
    {
        public int Id { get; set; }

        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";

        public DateTime DatumRodjenja { get; set; }

        public int AdresaId { get; set; }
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
                KontaktTelefon,
                Email,
                BrojClanskeKarte,
                TrenutnaGodinaClanstva.ToString(),
                Status.ToString(),
                ProsecnaOcenaRecenzija.ToString(
                    CultureInfo.InvariantCulture)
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
            KontaktTelefon = values[5];
            Email = values[6];
            BrojClanskeKarte = values[7];

            TrenutnaGodinaClanstva = int.Parse(values[8]);

            Status = Enum.Parse<StatusPosetioca>(values[9]);

            ProsecnaOcenaRecenzija = double.Parse(
                values[10], CultureInfo.InvariantCulture);
        }
    }
}
