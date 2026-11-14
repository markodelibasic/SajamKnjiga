
using SajamKnjiga.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SajamKnjiga.Services
{
    public class PosetilacService
    {
        private List<Posetilac> posetioci;
        private List<Kupovina> kupovine;

        public PosetilacService(List<Posetilac> posetioci, List<Kupovina> kupovine)
        {
            this.posetioci = posetioci;
            this.kupovine = kupovine;
        }

        public void Dodaj(Posetilac noviPosetilac)
        {
            if (noviPosetilac == null)
            {
                throw new ArgumentNullException(nameof(noviPosetilac));
            }

            if (posetioci.Any(p =>
                p.BrojClanskeKarte == noviPosetilac.BrojClanskeKarte))
            {
                throw new Exception("Posetilac sa tim brojem clanske karte vec postoji.");
            }

            posetioci.Add(noviPosetilac);
        }

        public void Izmeni(string brojClanskeKarte, Posetilac noviPodaci)
        {
            if (noviPodaci == null)
            {
                throw new ArgumentNullException(nameof(noviPodaci));
            }

            Posetilac postojeci = posetioci.FirstOrDefault(p =>
                p.BrojClanskeKarte == brojClanskeKarte);

            if (postojeci == null)
            {
                throw new Exception("Posetilac nije pronadjen.");
            }

            postojeci.Ime = noviPodaci.Ime;
            postojeci.Prezime = noviPodaci.Prezime;
            postojeci.DatumRodjenja = noviPodaci.DatumRodjenja;
            postojeci.Adresa = noviPodaci.Adresa;
            postojeci.KontaktTelefon = noviPodaci.KontaktTelefon;
            postojeci.Email = noviPodaci.Email;
            postojeci.TrenutnaGodinaClanstva = noviPodaci.TrenutnaGodinaClanstva;
            postojeci.Status = noviPodaci.Status;
            postojeci.ProsecnaOcenaRecenzija = noviPodaci.ProsecnaOcenaRecenzija;
        }



        public void Obrisi(string brojClanskeKarte)
        {
            Posetilac postojeci = posetioci.FirstOrDefault(p =>
                p.BrojClanskeKarte == brojClanskeKarte);

            if (postojeci == null)
            {
                throw new Exception("Posetilac nije pronadjen.");
            }

            if (kupovine.Any(k =>
    k.Posetilac.BrojClanskeKarte == brojClanskeKarte))
            {
                throw new Exception(
                    "Nije moguce obrisati posetioca koji ima kupovine.");
            }

            foreach (Knjiga knjiga in postojeci.ListaZelja)
            {
                knjiga.ListaZelja.Remove(postojeci);
            }

            posetioci.Remove(postojeci);
        }


        public List<Posetilac> PrikaziSve()
        {
            return new List<Posetilac>(posetioci);
        }


    }
}
