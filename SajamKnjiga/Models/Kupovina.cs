using SajamKnjiga.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SajamKnjiga.Models
{
    public class Kupovina : ISerializable
    {
        public int Id { get; set; }
        public int PosetilacId { get; set; }
        public Posetilac Posetilac { get; set; } = null!;
        public int KnjigaId { get; set; }
        public Knjiga Knjiga { get; set; } = null!;

        public DateTime DatumKupovine { get; set; }

        public int Ocena { get; set; }

        public string Komentar { get; set; } = "";

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                PosetilacId.ToString(),
                KnjigaId.ToString(),
                DatumKupovine.ToString("yyyy-MM-dd",
                    CultureInfo.InvariantCulture),
                Ocena.ToString(),
                Komentar
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            PosetilacId = int.Parse(values[1]);
            KnjigaId = int.Parse(values[2]);

            DatumKupovine = DateTime.ParseExact(
                values[3], "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            Ocena = int.Parse(values[4]);

            if (Ocena < 1 || Ocena > 5)
            {
                throw new FormatException(
                    "Ocena mora biti od 1 do 5.");
            }

            Komentar = values[5];
        }
    }
}
