
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class KupovinaCsv
    {
        public static string[] UCsv(Kupovina kupovina)
        {
            return new string[]
            {
                kupovina.Posetilac.BrojClanskeKarte,
                kupovina.Knjiga.ISBN,
                kupovina.DatumKupovine.ToString("yyyy-MM-dd"),
                kupovina.Ocena.ToString(),
                kupovina.Komentar
            };
        }

        public static Kupovina IzCsv(
            string[] polja,
            List<Posetilac> posetioci,
            List<Knjiga> knjige)
        {
            if (polja.Length != 5)
            {
                throw new FormatException(
                    "Neispravan CSV red za kupovinu.");
            }

            Posetilac posetilac = posetioci.FirstOrDefault(
                p => p.BrojClanskeKarte == polja[0])
                ?? throw new FormatException(
                    "Posetilac nije pronadjen.");

            Knjiga knjiga = knjige.FirstOrDefault(
                k => k.ISBN == polja[1])
                ?? throw new FormatException(
                    "Knjiga nije pronadjena.");

            int ocena = int.Parse(
                polja[3], CultureInfo.InvariantCulture);

            if (ocena < 1 || ocena > 5)
            {
                throw new FormatException(
                    "Ocena mora biti od 1 do 5.");
            }

            return new Kupovina
            {
                Posetilac = posetilac,
                Knjiga = knjiga,

                DatumKupovine = DateTime.ParseExact(
                    polja[2],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),

                Ocena = ocena,
                Komentar = polja[4]
            };
        }
    }
}
