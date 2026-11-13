
using System;
using System.Globalization;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class AutorCsv
    {
        public static string[] UCsv(Autor autor)
        {
            return new string[]
            {
                autor.Ime,
                autor.Prezime,
                autor.DatumRodjenja.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),

                autor.Adresa.Ulica,
                autor.Adresa.Broj,
                autor.Adresa.Grad,
                autor.Adresa.Drzava,

                autor.Telefon,
                autor.Email,
                autor.BrojLicneKarte,
                autor.GodineIskustva.ToString(
                    CultureInfo.InvariantCulture)
            };
        }

        public static Autor IzCsv(string[] polja)
        {
            if (polja.Length != 11)
            {
                throw new FormatException(
                    "Neispravan CSV red za autora.");
            }

            return new Autor
            {
                Ime = polja[0],
                Prezime = polja[1],

                DatumRodjenja = DateTime.ParseExact(
                    polja[2],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),

                Adresa = new Adresa
                {
                    Ulica = polja[3],
                    Broj = polja[4],
                    Grad = polja[5],
                    Drzava = polja[6]
                },

                Telefon = polja[7],
                Email = polja[8],
                BrojLicneKarte = polja[9],

                GodineIskustva = int.Parse(
                    polja[10],
                    CultureInfo.InvariantCulture)
            };
        }
    }
}
