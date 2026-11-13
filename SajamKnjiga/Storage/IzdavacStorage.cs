
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class IzdavacStorage
    {
        public static void SacuvajIzdavace(
            List<Izdavac> izdavaci)
        {
            List<string[]> redovi = izdavaci
                .Select(i => IzdavacCsv.UCsv(i))
                .ToList();

            CsvStorage.Sacuvaj(
                "izdavaci.csv", redovi);
        }

        public static List<Izdavac> UcitajIzdavace(
            List<Autor> autori)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("izdavaci.csv");

            List<Izdavac> izdavaci = redovi
                .Select(red => IzdavacCsv.IzCsv(
                    red, autori))
                .ToList();

            return izdavaci;
        }
    }
}
