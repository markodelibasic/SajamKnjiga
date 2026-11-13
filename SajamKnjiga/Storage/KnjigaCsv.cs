
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class KnjigaCsv
    {
        public static string[] UCsv(Knjiga knjiga)
        {
            return new string[]
            {
                knjiga.ISBN,
                knjiga.Naziv,
                knjiga.Zanr,
                knjiga.GodinaIzdanja.ToString(
                    CultureInfo.InvariantCulture),
                knjiga.Cena.ToString(
                    CultureInfo.InvariantCulture),
                knjiga.BrojStrana.ToString(
                    CultureInfo.InvariantCulture),
                knjiga.Izdavac?.Sifra ?? ""
            };
        }

        public static Knjiga IzCsv(
            string[] polja,
            List<Izdavac> izdavaci)
        {
            if (polja.Length != 7)
            {
                throw new FormatException(
                    "Neispravan CSV red za knjigu.");
            }

            Izdavac? izdavac = null;

            if (!string.IsNullOrWhiteSpace(polja[6]))
            {
                izdavac = izdavaci.FirstOrDefault(
                    i => i.Sifra == polja[6]);

                if (izdavac == null)
                {
                    throw new FormatException(
                        "Izdavac knjige nije pronadjen.");
                }
            }

            return new Knjiga
            {
                ISBN = polja[0],
                Naziv = polja[1],
                Zanr = polja[2],

                GodinaIzdanja = int.Parse(
                    polja[3],
                    CultureInfo.InvariantCulture),

                Cena = decimal.Parse(
                    polja[4],
                    CultureInfo.InvariantCulture),

                BrojStrana = int.Parse(
                    polja[5],
                    CultureInfo.InvariantCulture),

                Izdavac = izdavac!
            };
        }
    }
}
