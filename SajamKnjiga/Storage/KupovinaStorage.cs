
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class KupovinaStorage
    {
        public static void SacuvajKupovine(
            List<Kupovina> kupovine)
        {
            List<string[]> redovi = kupovine
                .Select(k => KupovinaCsv.UCsv(k))
                .ToList();

            CsvStorage.Sacuvaj(
                "kupovine.csv", redovi);
        }

        public static List<Kupovina> UcitajKupovine(
            List<Posetilac> posetioci,
            List<Knjiga> knjige)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("kupovine.csv");

            List<Kupovina> kupovine = redovi
                .Select(red => KupovinaCsv.IzCsv(
                    red, posetioci, knjige))
                .ToList();

            return kupovine;
        }
    }
}
