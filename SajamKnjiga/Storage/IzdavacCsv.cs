
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class IzdavacCsv
    {
        public static string[] UCsv(Izdavac izdavac)
        {
            return new string[]
            {
                izdavac.Sifra,
                izdavac.Naziv,
                izdavac.SefIzdavaca?.BrojLicneKarte ?? ""
            };
        }

        public static Izdavac IzCsv(
            string[] polja,
            List<Autor> autori)
        {
            if (polja.Length != 3)
            {
                throw new FormatException(
                    "Neispravan CSV red za izdavaca.");
            }

            Autor? sef = null;

            if (!string.IsNullOrWhiteSpace(polja[2]))
            {
                sef = autori.FirstOrDefault(
                    a => a.BrojLicneKarte == polja[2]);

                if (sef == null)
                {
                    throw new FormatException(
                        "Sef izdavaca nije pronadjen.");
                }
            }

            return new Izdavac
            {
                Sifra = polja[0],
                Naziv = polja[1],
                SefIzdavaca = sef!
            };
        }
    }
}
