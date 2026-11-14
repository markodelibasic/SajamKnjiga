
using SajamKnjiga.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SajamKnjiga.Services
{
    public class KupovinaService
    {
        private List<Kupovina> kupovine;

        public KupovinaService(List<Kupovina> kupovine)
        {
            this.kupovine = kupovine;
        }

        public void Dodaj(Kupovina novaKupovina)
        {
            if (novaKupovina == null)
            {
                throw new ArgumentNullException(nameof(novaKupovina));
            }

            if (novaKupovina.Posetilac == null ||
                novaKupovina.Knjiga == null)
            {
                throw new Exception(
                    "Kupovina mora imati posetioca i knjigu.");
            }

            if (novaKupovina.Ocena < 1 ||
                novaKupovina.Ocena > 5)
            {
                throw new Exception(
                    "Ocena mora biti od 1 do 5.");
            }

            kupovine.Add(novaKupovina);

            // Povezivanje kupovine sa posetiocem
            novaKupovina.Posetilac.Kupovine.Add(novaKupovina);

            // Povezivanje knjige sa posetiocem
            if (!novaKupovina.Knjiga.Kupili.Contains(
                novaKupovina.Posetilac))
            {
                novaKupovina.Knjiga.Kupili.Add(
                    novaKupovina.Posetilac);
            }
        }


        public void Izmeni(
            string brojClanskeKarte,
            string isbn,
            DateTime datumKupovine,
            int novaOcena,
            string noviKomentar)
        {
            Kupovina postojeca = kupovine.FirstOrDefault(k =>
                k.Posetilac.BrojClanskeKarte == brojClanskeKarte &&
                k.Knjiga.ISBN == isbn &&
                k.DatumKupovine == datumKupovine);

            if (postojeca == null)
            {
                throw new Exception("Kupovina nije pronadjena.");
            }

            if (novaOcena < 1 || novaOcena > 5)
            {
                throw new Exception("Ocena mora biti od 1 do 5.");
            }

            postojeca.Ocena = novaOcena;
            postojeca.Komentar = noviKomentar;
        }


        public void Obrisi(
            string brojClanskeKarte,
            string isbn,
            DateTime datumKupovine)
        {
            Kupovina postojeca = kupovine.FirstOrDefault(k =>
                k.Posetilac.BrojClanskeKarte == brojClanskeKarte &&
                k.Knjiga.ISBN == isbn &&
                k.DatumKupovine == datumKupovine);

            if (postojeca == null)
            {
                throw new Exception("Kupovina nije pronadjena.");
            }

            kupovine.Remove(postojeca);

            postojeca.Posetilac.Kupovine.Remove(postojeca);

            bool imaDrugihKupovina = kupovine.Any(k =>
                k.Posetilac == postojeca.Posetilac &&
                k.Knjiga == postojeca.Knjiga);

            if (!imaDrugihKupovina)
            {
                postojeca.Knjiga.Kupili.Remove(postojeca.Posetilac);
            }
        }


        public List<Kupovina> PrikaziSve()
        {
            return new List<Kupovina>(kupovine);
        }

    }
}
