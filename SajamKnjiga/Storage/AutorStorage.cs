
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class AutorStorage
    {
        public static void SacuvajAutore(
            List<Autor> autori)
        {
            List<string[]> redovi = autori
                .Select(a => AutorCsv.UCsv(a))
                .ToList();

            CsvStorage.Sacuvaj(
                "autori.csv", redovi);
        }

        public static List<Autor> UcitajAutore()
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("autori.csv");

            List<Autor> autori = redovi
                .Select(red => AutorCsv.IzCsv(red))
                .ToList();

            return autori;
        }
    }
}
