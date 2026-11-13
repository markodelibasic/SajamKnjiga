
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class AdresaCsv
    {
        public static string[] UCsv(Adresa adresa)
        {
            return new string[]
            {
                adresa.Ulica,
                adresa.Broj,
                adresa.Grad,
                adresa.Drzava
            };
        }

        public static Adresa IzCsv(string[] polja)
        {
            return new Adresa
            {
                Ulica = polja[0],
                Broj = polja[1],
                Grad = polja[2],
                Drzava = polja[3]
            };
        }
    }
}
