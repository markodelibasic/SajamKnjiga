
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class KnjigaStorage
    {
        public static void SacuvajKnjige(
            List<Knjiga> knjige)
        {
            List<string[]> redovi = knjige
                .Select(k => KnjigaCsv.UCsv(k))
                .ToList();

            CsvStorage.Sacuvaj(
                "knjige.csv", redovi);
        }

        public static List<Knjiga> UcitajKnjige(
            List<Izdavac> izdavaci)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("knjige.csv");

            List<Knjiga> knjige = redovi
                .Select(red => KnjigaCsv.IzCsv(
                    red, izdavaci))
                .ToList();

            return knjige;
        }
    }
}
