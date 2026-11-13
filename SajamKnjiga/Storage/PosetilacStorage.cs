
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class PosetilacStorage
    {
        public static void SacuvajPosetioce(
            List<Posetilac> posetioci)
        {
            List<string[]> redovi = posetioci
                .Select(p => PosetilacCsv.UCsv(p))
                .ToList();

            CsvStorage.Sacuvaj(
                "posetioci.csv", redovi);
        }

        public static List<Posetilac> UcitajPosetioce()
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("posetioci.csv");

            List<Posetilac> posetioci = redovi
                .Select(red => PosetilacCsv.IzCsv(red))
                .ToList();

            return posetioci;
        }
    }
}
