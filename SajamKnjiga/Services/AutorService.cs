using SajamKnjiga.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SajamKnjiga.Services
{
    public class AutorService
    {
        private List<Autor> autori;
        private List<Izdavac> izdavaci;
        private List<Knjiga> knjige;

        public AutorService(List<Autor> autori, List<Izdavac> izdavaci, List<Knjiga> knjige)
        {
            this.autori = autori;
            this.izdavaci = izdavaci;
            this.knjige = knjige;
        }

        public void Dodaj(Autor noviAutor)
        {
            if (noviAutor == null)
            {
                throw new ArgumentNullException(nameof(noviAutor));
            }

            if (autori.Any(a =>
                a.BrojLicneKarte == noviAutor.BrojLicneKarte))
            {
                throw new Exception(
                    "Autor sa tim brojem licne karte vec postoji.");
            }

            autori.Add(noviAutor);
        }


        public void Izmeni(string brojLicneKarte, Autor noviPodaci)
        {
            if (noviPodaci == null)
            {
                throw new ArgumentNullException(nameof(noviPodaci));
            }

            Autor postojeci = autori.FirstOrDefault(a =>
                a.BrojLicneKarte == brojLicneKarte);

            if (postojeci == null)
            {
                throw new Exception("Autor nije pronadjen.");
            }

            postojeci.Ime = noviPodaci.Ime;
            postojeci.Prezime = noviPodaci.Prezime;
            postojeci.DatumRodjenja = noviPodaci.DatumRodjenja;
            postojeci.Adresa = noviPodaci.Adresa;
            postojeci.Telefon = noviPodaci.Telefon;
            postojeci.Email = noviPodaci.Email;
            postojeci.GodineIskustva = noviPodaci.GodineIskustva;
        }



        public void Obrisi(string brojLicneKarte)
        {
            Autor postojeci = autori.FirstOrDefault(a =>
                a.BrojLicneKarte == brojLicneKarte);

            if (postojeci == null)
            {
                throw new Exception("Autor nije pronadjen.");
            }

            if (knjige.Any(k => k.Autori.Any(a =>
    a.BrojLicneKarte == brojLicneKarte)))
            {
                throw new Exception(
                    "Nije moguce obrisati autora koji ima knjige.");
            }

            bool sefIzdavaca = izdavaci.Any(i =>
                i.SefIzdavaca == postojeci);

            if (sefIzdavaca)
            {
                throw new Exception(
                    "Nije moguce obrisati autora koji je sef izdavaca.");
            }

            foreach (Izdavac izdavac in izdavaci)
            {
                izdavac.Autori.Remove(postojeci);
            }

            autori.Remove(postojeci);
        }


        public List<Autor> PrikaziSve()
        {
            return new List<Autor>(autori);
        }


    }
}
