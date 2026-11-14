
using SajamKnjiga.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SajamKnjiga.Services
{
    public class KnjigaService
    {
        private List<Knjiga> knjige;
        private List<Kupovina> kupovine;

        public KnjigaService(List<Knjiga> knjige, List<Kupovina> kupovine)
        {
            this.knjige = knjige;
            this.kupovine = kupovine;
        }

        public void Dodaj(Knjiga novaKnjiga)
        {
            if (novaKnjiga == null)
            {
                throw new ArgumentNullException(nameof(novaKnjiga));
            }

            if (knjige.Any(k => k.ISBN == novaKnjiga.ISBN))
            {
                throw new Exception(
                    "Knjiga sa tim ISBN brojem vec postoji.");
            }

            knjige.Add(novaKnjiga);
        }


        public void Izmeni(string isbn, Knjiga noviPodaci)
        {
            if (noviPodaci == null)
            {
                throw new ArgumentNullException(nameof(noviPodaci));
            }

            Knjiga postojeca = knjige.FirstOrDefault(k =>
                k.ISBN == isbn);

            if (postojeca == null)
            {
                throw new Exception("Knjiga nije pronadjena.");
            }

            postojeca.Naziv = noviPodaci.Naziv;
            postojeca.Zanr = noviPodaci.Zanr;
            postojeca.GodinaIzdanja = noviPodaci.GodinaIzdanja;
            postojeca.Cena = noviPodaci.Cena;
            postojeca.BrojStrana = noviPodaci.BrojStrana;
            postojeca.Izdavac = noviPodaci.Izdavac;
        }




        public void Obrisi(string isbn)
        {
            Knjiga postojeca = knjige.FirstOrDefault(k =>
                k.ISBN == isbn);

            if (postojeca == null)
            {
                throw new Exception("Knjiga nije pronadjena.");
            }

            if (kupovine.Any(k => k.Knjiga.ISBN == isbn))
            {
                throw new Exception(
                    "Nije moguce obrisati knjigu koja ima kupovine.");
            }

            foreach (Autor autor in postojeca.Autori)
            {
                autor.Knjige.Remove(postojeca);
            }

            if (postojeca.Izdavac != null)
            {
                postojeca.Izdavac.Knjige.Remove(postojeca);
            }

            foreach (Posetilac posetilac in postojeca.ListaZelja)
            {
                posetilac.ListaZelja.Remove(postojeca);
            }

            knjige.Remove(postojeca);
        }


        public List<Knjiga> PrikaziSve()
        {
            return new List<Knjiga>(knjige);
        }

    }
}
