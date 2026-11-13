using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;

namespace SajamKnjiga.Storage
{
    public static class PodaciStorage
    {
        public static void PoveziKupovine(
            List<Kupovina> kupovine)
        {
            foreach (Kupovina kupovina in kupovine)
            {
                Posetilac posetilac = kupovina.Posetilac;
                Knjiga knjiga = kupovina.Knjiga;

                if (!posetilac.Kupovine.Contains(kupovina))
                {
                    posetilac.Kupovine.Add(kupovina);
                }

                if (!knjiga.Kupili.Contains(posetilac))
                {
                    knjiga.Kupili.Add(posetilac);
                }
            }
        }


        public static void PoveziKnjigeIIzdavace(
            List<Knjiga> knjige)
        {
            foreach (Knjiga knjiga in knjige)
            {
                Izdavac izdavac = knjiga.Izdavac;

                if (izdavac != null &&
                    !izdavac.Knjige.Contains(knjiga))
                {
                    izdavac.Knjige.Add(knjiga);
                }
            }
        }


        public static void SacuvajAutoreKnjiga(List<Knjiga> knjige)
        {
            List<string[]> redovi = new List<string[]>();

            foreach (Knjiga knjiga in knjige)
            {
                foreach (Autor autor in knjiga.Autori)
                {
                    redovi.Add(new string[]
                    {
                autor.BrojLicneKarte,
                knjiga.ISBN
                    });
                }
            }

            CsvStorage.Sacuvaj("autor_knjige.csv", redovi);
        }


        public static void UcitajAutoreKnjiga(
            List<Autor> autori,
            List<Knjiga> knjige)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("autor_knjige.csv");

            foreach (string[] red in redovi)
            {
                if (red.Length != 2)
                {
                    throw new FormatException(
                        "Neispravan red u autor_knjige.csv.");
                }

                Autor autor = autori.FirstOrDefault(
                    a => a.BrojLicneKarte == red[0])
                    ?? throw new FormatException(
                        "Autor nije pronadjen.");

                Knjiga knjiga = knjige.FirstOrDefault(
                    k => k.ISBN == red[1])
                    ?? throw new FormatException(
                        "Knjiga nije pronadjena.");

                if (!autor.Knjige.Contains(knjiga))
                {
                    autor.Knjige.Add(knjiga);
                }

                if (!knjiga.Autori.Contains(autor))
                {
                    knjiga.Autori.Add(autor);
                }
            }
        }


        public static void SacuvajIzdavacAutore(
            List<Izdavac> izdavaci)
        {
            List<string[]> redovi = new List<string[]>();

            foreach (Izdavac izdavac in izdavaci)
            {
                foreach (Autor autor in izdavac.Autori)
                {
                    redovi.Add(new string[]
                    {
                izdavac.Sifra,
                autor.BrojLicneKarte
                    });
                }
            }

            CsvStorage.Sacuvaj("izdavac_autori.csv", redovi);
        }


        public static void UcitajIzdavacAutore(
            List<Izdavac> izdavaci,
            List<Autor> autori)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("izdavac_autori.csv");

            foreach (string[] red in redovi)
            {
                if (red.Length != 2)
                {
                    throw new FormatException(
                        "Neispravan red u izdavac_autori.csv.");
                }

                Izdavac izdavac = izdavaci.FirstOrDefault(
                    i => i.Sifra == red[0])
                    ?? throw new FormatException(
                        "Izdavac nije pronadjen.");

                Autor autor = autori.FirstOrDefault(
                    a => a.BrojLicneKarte == red[1])
                    ?? throw new FormatException(
                        "Autor nije pronadjen.");

                if (!izdavac.Autori.Contains(autor))
                {
                    izdavac.Autori.Add(autor);
                }
            }
        }


        public static void SacuvajListuZelja(
            List<Posetilac> posetioci)
        {
            List<string[]> redovi = new List<string[]>();

            foreach (Posetilac posetilac in posetioci)
            {
                foreach (Knjiga knjiga in posetilac.ListaZelja)
                {
                    redovi.Add(new string[]
                    {
                posetilac.BrojClanskeKarte,
                knjiga.ISBN
                    });
                }
            }

            CsvStorage.Sacuvaj("lista_zelja.csv", redovi);
        }


        public static void UcitajListuZelja(
            List<Posetilac> posetioci,
            List<Knjiga> knjige)
        {
            List<string[]> redovi =
                CsvStorage.Ucitaj("lista_zelja.csv");

            foreach (string[] red in redovi)
            {
                if (red.Length != 2)
                {
                    throw new FormatException(
                        "Neispravan red u lista_zelja.csv.");
                }

                Posetilac posetilac = posetioci.FirstOrDefault(
                    p => p.BrojClanskeKarte == red[0])
                    ?? throw new FormatException(
                        "Posetilac nije pronadjen.");

                Knjiga knjiga = knjige.FirstOrDefault(
                    k => k.ISBN == red[1])
                    ?? throw new FormatException(
                        "Knjiga nije pronadjena.");

                if (!posetilac.ListaZelja.Contains(knjiga))
                {
                    posetilac.ListaZelja.Add(knjiga);
                }

                if (!knjiga.ListaZelja.Contains(posetilac))
                {
                    knjiga.ListaZelja.Add(posetilac);
                }
            }
        }


        public static void SacuvajSve(
            List<Autor> autori,
            List<Izdavac> izdavaci,
            List<Knjiga> knjige,
            List<Posetilac> posetioci,
            List<Kupovina> kupovine)
        {
            AutorStorage.SacuvajAutore(autori);
            IzdavacStorage.SacuvajIzdavace(izdavaci);
            KnjigaStorage.SacuvajKnjige(knjige);
            PosetilacStorage.SacuvajPosetioce(posetioci);
            KupovinaStorage.SacuvajKupovine(kupovine);

            SacuvajAutoreKnjiga(knjige);
            SacuvajIzdavacAutore(izdavaci);
            SacuvajListuZelja(posetioci);
        }


        public static void UcitajSve(
            out List<Autor> autori,
            out List<Izdavac> izdavaci,
            out List<Knjiga> knjige,
            out List<Posetilac> posetioci,
            out List<Kupovina> kupovine)
        {
            autori = AutorStorage.UcitajAutore();

            izdavaci = IzdavacStorage.UcitajIzdavace(autori);

            knjige = KnjigaStorage.UcitajKnjige(izdavaci);

            posetioci = PosetilacStorage.UcitajPosetioce();

            kupovine = KupovinaStorage.UcitajKupovine(
                posetioci, knjige);

            PoveziKnjigeIIzdavace(knjige);
            PoveziKupovine(kupovine);

            UcitajAutoreKnjiga(autori, knjige);
            UcitajIzdavacAutore(izdavaci, autori);
            UcitajListuZelja(posetioci, knjige);
        }



    }
}
