
using SajamKnjiga.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SajamKnjiga.Services
{
    public class IzdavacService
    {
        private List<Izdavac> izdavaci;
        private List<Knjiga> knjige;

        public IzdavacService(List<Izdavac> izdavaci, List<Knjiga> knjige)
        {
            this.izdavaci = izdavaci;
            this.knjige = knjige;
        }

        public void Dodaj(Izdavac noviIzdavac)
        {
            if (noviIzdavac == null)
            {
                throw new ArgumentNullException(nameof(noviIzdavac));
            }

            if (izdavaci.Any(i =>
                i.Sifra == noviIzdavac.Sifra))
            {
                throw new Exception(
                    "Izdavac sa tom sifrom vec postoji.");
            }

            izdavaci.Add(noviIzdavac);
        }


        public void Izmeni(string sifra, Izdavac noviPodaci)
        {
            if (noviPodaci == null)
            {
                throw new ArgumentNullException(nameof(noviPodaci));
            }

            Izdavac postojeci = izdavaci.FirstOrDefault(i =>
                i.Sifra == sifra);

            if (postojeci == null)
            {
                throw new Exception("Izdavac nije pronadjen.");
            }

            postojeci.Naziv = noviPodaci.Naziv;
            postojeci.SefIzdavaca = noviPodaci.SefIzdavaca;
        }




        public void Obrisi(string sifra)
        {
            Izdavac postojeci = izdavaci.FirstOrDefault(i =>
                i.Sifra == sifra);

            if (postojeci == null)
            {
                throw new Exception("Izdavac nije pronadjen.");
            }

            if (knjige.Any(k => k.Izdavac != null &&
                                k.Izdavac.Sifra == sifra))
            {
                throw new Exception(
                    "Nije moguce obrisati izdavaca koji ima knjige.");
            }

            postojeci.Autori.Clear();
            postojeci.Knjige.Clear();
            postojeci.SefIzdavaca = null!;

            izdavaci.Remove(postojeci);
        }


        public List<Izdavac> PrikaziSve()
        {
            return new List<Izdavac>(izdavaci);
        }


    }
}
