
using System;
using System.Globalization;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class PosetilacCsv
    {
        public static string[] UCsv(Posetilac posetilac)
        {
            return new string[]
            {
                posetilac.Ime,
                posetilac.Prezime,
                posetilac.DatumRodjenja.ToString("yyyy-MM-dd"),
                posetilac.Adresa.Ulica,
                posetilac.Adresa.Broj,
                posetilac.Adresa.Grad,
                posetilac.Adresa.Drzava,
                posetilac.KontaktTelefon,
                posetilac.Email,
                posetilac.BrojClanskeKarte,
                posetilac.TrenutnaGodinaClanstva.ToString(),
                posetilac.Status.ToString(),
                posetilac.ProsecnaOcenaRecenzija.ToString(
                    CultureInfo.InvariantCulture)
            };
        }

        public static Posetilac IzCsv(string[] polja)
        {
            if (polja.Length != 13)
            {
                throw new FormatException(
                    "Neispravan CSV red za posetioca.");
            }

            return new Posetilac
            {
                Ime = polja[0],
                Prezime = polja[1],

                DatumRodjenja = DateTime.ParseExact(
                    polja[2], "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),

                Adresa = new Adresa
                {
                    Ulica = polja[3],
                    Broj = polja[4],
                    Grad = polja[5],
                    Drzava = polja[6]
                },

                KontaktTelefon = polja[7],
                Email = polja[8],
                BrojClanskeKarte = polja[9],

                TrenutnaGodinaClanstva =
                    int.Parse(polja[10]),

                Status = Enum.Parse<StatusPosetioca>(
                    polja[11]),

                ProsecnaOcenaRecenzija =
                    double.Parse(polja[12],
                        CultureInfo.InvariantCulture)
            };
        }
    }
}
