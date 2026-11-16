
using System;
using System.Collections.Generic;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Services;

List<Autor> autori;
List<Izdavac> izdavaci;
List<Knjiga> knjige;
List<Posetilac> posetioci;
List<Kupovina> kupovine;



string solutionFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

string folderWpf = Path.Combine(
    solutionFolder,
    "SajamKnjiga",
    "bin",
    "Debug",
    "net10.0-windows");

Directory.SetCurrentDirectory(folderWpf);


PodaciStorage.UcitajSve(
    out autori,
    out izdavaci,
    out knjige,
    out posetioci,
    out kupovine);

var autorService = new AutorService(autori, izdavaci, knjige);
var izdavacService = new IzdavacService(izdavaci, knjige);
var knjigaService = new KnjigaService(knjige, kupovine);
var posetilacService = new PosetilacService(posetioci, kupovine);
var kupovinaService = new KupovinaService(kupovine);

Console.WriteLine("SAJAM KNJIGA");
Console.WriteLine("Podaci su ucitani iz CSV datoteka.");

Console.WriteLine();
Console.WriteLine("Broj autora: " + autorService.PrikaziSve().Count);
Console.WriteLine("Broj izdavaca: " + izdavacService.PrikaziSve().Count);
Console.WriteLine("Broj knjiga: " + knjigaService.PrikaziSve().Count);
Console.WriteLine("Broj posetilaca: " + posetilacService.PrikaziSve().Count);
Console.WriteLine("Broj kupovina: " + kupovinaService.PrikaziSve().Count);



while (true)
{
    Console.WriteLine("\n===== SAJAM KNJIGA =====");
    Console.WriteLine("1. Prikazi autore");
    Console.WriteLine("2. Prikazi izdavace");
    Console.WriteLine("3. Prikazi knjige");
    Console.WriteLine("4. Prikazi posetioce");
    Console.WriteLine("5. Prikazi kupovine");
    Console.WriteLine("6. Dodaj autora");
    Console.WriteLine("7. Izmeni autora");
    Console.WriteLine("8. Obrisi autora");
    Console.WriteLine("9. Dodaj izdavaca");
    Console.WriteLine("10. Izmeni izdavaca");
    Console.WriteLine("11. Obrisi izdavaca");
    Console.WriteLine("12. Dodaj knjigu");
    Console.WriteLine("13. Izmeni knjigu");
    Console.WriteLine("14. Obrisi knjigu");
    Console.WriteLine("15. Dodaj posetioca");
    Console.WriteLine("16. Izmeni posetioca");
    Console.WriteLine("17. Obrisi posetioca");
    Console.WriteLine("18. Dodaj kupovinu");
    Console.WriteLine("19. Izmeni kupovinu");
    Console.WriteLine("20. Obrisi kupovinu");
    Console.WriteLine("0. Izlaz");
    Console.Write("Izaberite opciju: ");

    string? izbor = Console.ReadLine();

    switch (izbor)
    {

        case "1":
            Console.WriteLine("\n===== AUTORI =====");

            foreach (var a in autorService.PrikaziSve())
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Ime: {a.Ime}");
                Console.WriteLine($"Prezime: {a.Prezime}");
                Console.WriteLine($"Datum rodjenja: {a.DatumRodjenja:dd.MM.yyyy}");
                Console.WriteLine($"Adresa: {a.Adresa?.Ulica} {a.Adresa?.Broj}, {a.Adresa?.Grad}, {a.Adresa?.Drzava}");
                Console.WriteLine($"Telefon: {a.Telefon}");
                Console.WriteLine($"Email: {a.Email}");
                Console.WriteLine($"Broj licne karte: {a.BrojLicneKarte}");
                Console.WriteLine($"Godine iskustva: {a.GodineIskustva}");

                Console.WriteLine("Knjige autora:");
                foreach (var knjiga in a.Knjige)
                    Console.WriteLine($"  - {knjiga.Naziv} ({knjiga.ISBN})");
            }
            break;

        case "2":
            Console.WriteLine("\n===== IZDAVACI =====");

            foreach (var i in izdavacService.PrikaziSve())
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Sifra: {i.Sifra}");
                Console.WriteLine($"Naziv: {i.Naziv}");
                Console.WriteLine($"Sef izdavaca: {i.SefIzdavaca?.Ime} {i.SefIzdavaca?.Prezime}");

                Console.WriteLine("Autori izdavaca:");
                foreach (var autor in i.Autori)
                    Console.WriteLine($"  - {autor.Ime} {autor.Prezime}");

                Console.WriteLine("Knjige izdavaca:");
                foreach (var knjiga in i.Knjige)
                    Console.WriteLine($"  - {knjiga.Naziv} ({knjiga.ISBN})");
            }
            break;

        case "3":
            Console.WriteLine("\n===== KNJIGE =====");

            foreach (var k in knjigaService.PrikaziSve())
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"ISBN: {k.ISBN}");
                Console.WriteLine($"Naziv: {k.Naziv}");
                Console.WriteLine($"Zanr: {k.Zanr}");
                Console.WriteLine($"Godina izdanja: {k.GodinaIzdanja}");
                Console.WriteLine($"Cena: {k.Cena} RSD");
                Console.WriteLine($"Broj strana: {k.BrojStrana}");
                Console.WriteLine($"Izdavac: {k.Izdavac?.Naziv}");

                Console.WriteLine("Autori:");
                foreach (var autor in k.Autori)
                    Console.WriteLine($"  - {autor.Ime} {autor.Prezime}");

                Console.WriteLine("Kupili knjigu:");
                foreach (var posetilac in k.Kupili)
                    Console.WriteLine($"  - {posetilac.Ime} {posetilac.Prezime}");

                Console.WriteLine("Lista zelja:");
                foreach (var posetilac in k.ListaZelja)
                    Console.WriteLine($"  - {posetilac.Ime} {posetilac.Prezime}");
            }
            break;

        case "4":
            Console.WriteLine("\n===== POSETIOCI =====");

            foreach (var p in posetilacService.PrikaziSve())
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Ime: {p.Ime}");
                Console.WriteLine($"Prezime: {p.Prezime}");
                Console.WriteLine($"Datum rodjenja: {p.DatumRodjenja:dd.MM.yyyy}");
                Console.WriteLine($"Adresa: {p.Adresa?.Ulica} {p.Adresa?.Broj}, {p.Adresa?.Grad}, {p.Adresa?.Drzava}");
                Console.WriteLine($"Telefon: {p.KontaktTelefon}");
                Console.WriteLine($"Email: {p.Email}");
                Console.WriteLine($"Broj clanske karte: {p.BrojClanskeKarte}");
                Console.WriteLine($"Godina clanstva: {p.TrenutnaGodinaClanstva}");
                Console.WriteLine($"Status: {p.Status}");
                Console.WriteLine($"Prosecna ocena recenzija: {p.ProsecnaOcenaRecenzija}");

                Console.WriteLine("Kupovine:");
                foreach (var kupovina in p.Kupovine)
                    Console.WriteLine($"  - {kupovina.Knjiga.Naziv} | Ocena: {kupovina.Ocena}");

                Console.WriteLine("Lista zelja:");
                foreach (var knjiga in p.ListaZelja)
                    Console.WriteLine($"  - {knjiga.Naziv}");
            }
            break;

        case "5":
            Console.WriteLine("\n===== KUPOVINE =====");

            foreach (var k in kupovinaService.PrikaziSve())
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Posetilac: {k.Posetilac.Ime} {k.Posetilac.Prezime}");
                Console.WriteLine($"Broj clanske karte: {k.Posetilac.BrojClanskeKarte}");
                Console.WriteLine($"Knjiga: {k.Knjiga.Naziv}");
                Console.WriteLine($"ISBN: {k.Knjiga.ISBN}");
                Console.WriteLine($"Datum kupovine: {k.DatumKupovine:dd.MM.yyyy}");
                Console.WriteLine($"Ocena: {k.Ocena}");
                Console.WriteLine($"Komentar: {k.Komentar}");
            }
            break;




        case "6":
            try
            {
                Autor noviAutor = new Autor();

                Console.Write("Ime: ");
                noviAutor.Ime = Console.ReadLine() ?? "";

                Console.Write("Prezime: ");
                noviAutor.Prezime = Console.ReadLine() ?? "";

                Console.Write("Datum rodjenja (dd.MM.yyyy): ");
                noviAutor.DatumRodjenja =
                    DateTime.ParseExact(
                        Console.ReadLine() ?? "",
                        "dd.MM.yyyy",
                        System.Globalization.CultureInfo.InvariantCulture);

                Adresa adresa = new Adresa();

                Console.Write("Ulica: ");
                adresa.Ulica = Console.ReadLine() ?? "";

                Console.Write("Broj: ");
                adresa.Broj = Console.ReadLine() ?? "";

                Console.Write("Grad: ");
                adresa.Grad = Console.ReadLine() ?? "";

                Console.Write("Drzava: ");
                adresa.Drzava = Console.ReadLine() ?? "";

                noviAutor.Adresa = adresa;

                Console.Write("Telefon: ");
                noviAutor.Telefon = Console.ReadLine() ?? "";

                Console.Write("Email: ");
                noviAutor.Email = Console.ReadLine() ?? "";

                Console.Write("Broj licne karte: ");
                noviAutor.BrojLicneKarte = Console.ReadLine() ?? "";

                Console.Write("Godine iskustva: ");
                noviAutor.GodineIskustva =
                    int.Parse(Console.ReadLine() ?? "");

                autorService.Dodaj(noviAutor);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Autor je uspjesno dodat i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }

            break;


        case "7":
            try
            {
                Console.Write("Broj licne karte autora za izmenu: ");
                string trazeniBroj = Console.ReadLine() ?? "";

                Autor? postojeci = autorService.PrikaziSve()
                    .FirstOrDefault(a => a.BrojLicneKarte == trazeniBroj);

                if (postojeci == null)
                {
                    Console.WriteLine("Autor nije pronadjen.");
                    break;
                }

                Autor noviPodaci = new Autor();

                Console.Write("Novo ime: ");
                noviPodaci.Ime = Console.ReadLine() ?? "";

                Console.Write("Novo prezime: ");
                noviPodaci.Prezime = Console.ReadLine() ?? "";

                Console.Write("Datum rodjenja (dd.MM.yyyy): ");
                noviPodaci.DatumRodjenja = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Adresa adresa = new Adresa();

                Console.Write("Ulica: ");
                adresa.Ulica = Console.ReadLine() ?? "";

                Console.Write("Broj: ");
                adresa.Broj = Console.ReadLine() ?? "";

                Console.Write("Grad: ");
                adresa.Grad = Console.ReadLine() ?? "";

                Console.Write("Drzava: ");
                adresa.Drzava = Console.ReadLine() ?? "";

                noviPodaci.Adresa = adresa;

                Console.Write("Telefon: ");
                noviPodaci.Telefon = Console.ReadLine() ?? "";

                Console.Write("Email: ");
                noviPodaci.Email = Console.ReadLine() ?? "";

                Console.Write("Godine iskustva: ");
                noviPodaci.GodineIskustva =
                    int.Parse(Console.ReadLine() ?? "");

                autorService.Izmeni(trazeniBroj, noviPodaci);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Autor je uspjesno izmenjen i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }

            break;


        case "8":
            try
            {
                Console.Write("Broj licne karte autora za brisanje: ");
                string brojZaBrisanje = Console.ReadLine() ?? "";

                Console.Write("Da li ste sigurni? (da/ne): ");
                string potvrda = Console.ReadLine() ?? "";

                if (potvrda.ToLower() != "da")
                {
                    Console.WriteLine("Brisanje je otkazano.");
                    break;
                }

                autorService.Obrisi(brojZaBrisanje);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Autor je uspjesno obrisan i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }

            break;


        case "9":
            try
            {
                Izdavac noviIzdavac = new Izdavac();

                Console.Write("Sifra izdavaca: ");
                noviIzdavac.Sifra = Console.ReadLine() ?? "";

                Console.Write("Naziv izdavaca: ");
                noviIzdavac.Naziv = Console.ReadLine() ?? "";

                Console.Write("Broj licne karte sefa izdavaca: ");
                string sefLK = Console.ReadLine() ?? "";

                Autor? sef = autori.FirstOrDefault(a =>
                    a.BrojLicneKarte == sefLK);

                if (sef == null)
                {
                    Console.WriteLine("Autor koji je sef izdavaca nije pronadjen.");
                    break;
                }

                noviIzdavac.SefIzdavaca = sef;

                izdavacService.Dodaj(noviIzdavac);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Izdavac je uspjesno dodat i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "10":
            try
            {
                Console.Write("Sifra izdavaca za izmenu: ");
                string sifraZaIzmenu = Console.ReadLine() ?? "";

                Izdavac? postojeciIzdavac = izdavaci.FirstOrDefault(i =>
                    i.Sifra == sifraZaIzmenu);

                if (postojeciIzdavac == null)
                {
                    Console.WriteLine("Izdavac nije pronadjen.");
                    break;
                }

                Izdavac noviPodaciIzdavaca = new Izdavac();

                Console.Write("Novi naziv izdavaca: ");
                noviPodaciIzdavaca.Naziv = Console.ReadLine() ?? "";

                Console.Write("Broj licne karte novog sefa: ");
                string noviSefLK = Console.ReadLine() ?? "";

                Autor? noviSef = autori.FirstOrDefault(a =>
                    a.BrojLicneKarte == noviSefLK);

                if (noviSef == null)
                {
                    Console.WriteLine("Autor koji je sef izdavaca nije pronadjen.");
                    break;
                }

                noviPodaciIzdavaca.SefIzdavaca = noviSef;

                izdavacService.Izmeni(sifraZaIzmenu, noviPodaciIzdavaca);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Izdavac je uspjesno izmenjen i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "11":
            try
            {
                Console.Write("Sifra izdavaca za brisanje: ");
                string sifraZaBrisanje = Console.ReadLine() ?? "";

                Console.Write("Da li ste sigurni? (da/ne): ");
                string potvrdaBrisanja = Console.ReadLine() ?? "";

                if (potvrdaBrisanja.ToLower() != "da")
                {
                    Console.WriteLine("Brisanje je otkazano.");
                    break;
                }

                izdavacService.Obrisi(sifraZaBrisanje);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Izdavac je uspjesno obrisan i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;



        case "12":
            try
            {
                Knjiga novaKnjiga = new Knjiga();

                Console.Write("ISBN: ");
                novaKnjiga.ISBN = Console.ReadLine() ?? "";

                Console.Write("Naziv knjige: ");
                novaKnjiga.Naziv = Console.ReadLine() ?? "";

                Console.Write("Zanr: ");
                novaKnjiga.Zanr = Console.ReadLine() ?? "";

                Console.Write("Godina izdanja: ");
                novaKnjiga.GodinaIzdanja =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Cena: ");
                novaKnjiga.Cena =
                    decimal.Parse(Console.ReadLine() ?? "");

                Console.Write("Broj strana: ");
                novaKnjiga.BrojStrana =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Sifra izdavaca: ");
                string sifraIzdavaca = Console.ReadLine() ?? "";

                Izdavac? izdavacKnjige = izdavaci.FirstOrDefault(i =>
                    i.Sifra == sifraIzdavaca);

                if (izdavacKnjige == null)
                {
                    Console.WriteLine("Izdavac nije pronadjen.");
                    break;
                }

                novaKnjiga.Izdavac = izdavacKnjige;


                Console.Write("Brojevi licnih karata autora (odvojeni zarezom): ");
                string unosAutora = Console.ReadLine() ?? "";

                List<Autor> izabraniAutori = new List<Autor>();

                foreach (string broj in unosAutora.Split(',',
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    string brojLicneKarte = broj.Trim();

                    Autor? autor = autori.FirstOrDefault(a =>
                        a.BrojLicneKarte == brojLicneKarte);

                    if (autor == null)
                        throw new Exception(
                            $"Autor sa brojem licne karte {brojLicneKarte} nije pronadjen.");

                    if (!izabraniAutori.Contains(autor))
                        izabraniAutori.Add(autor);
                }

                if (izabraniAutori.Count == 0)
                    throw new Exception("Morate uneti bar jednog autora.");

                novaKnjiga.Autori = izabraniAutori;


                knjigaService.Dodaj(novaKnjiga);

                foreach (Autor autor in novaKnjiga.Autori)
                {
                    if (!autor.Knjige.Contains(novaKnjiga))
                        autor.Knjige.Add(novaKnjiga);
                }

                if (!izdavacKnjige.Knjige.Contains(novaKnjiga))
                    izdavacKnjige.Knjige.Add(novaKnjiga);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Knjiga je uspjesno dodata i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "13":
            try
            {
                Console.Write("ISBN knjige za izmenu: ");
                string isbnZaIzmenu = Console.ReadLine() ?? "";

                Knjiga? postojecaKnjiga = knjige.FirstOrDefault(k =>
                    k.ISBN == isbnZaIzmenu);

                if (postojecaKnjiga == null)
                {
                    Console.WriteLine("Knjiga nije pronadjena.");
                    break;
                }

                Knjiga noviPodaciKnjige = new Knjiga();

                Console.Write("Novi naziv: ");
                noviPodaciKnjige.Naziv = Console.ReadLine() ?? "";

                Console.Write("Novi zanr: ");
                noviPodaciKnjige.Zanr = Console.ReadLine() ?? "";

                Console.Write("Nova godina izdanja: ");
                noviPodaciKnjige.GodinaIzdanja =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Nova cena: ");
                noviPodaciKnjige.Cena =
                    decimal.Parse(Console.ReadLine() ?? "");

                Console.Write("Novi broj strana: ");
                noviPodaciKnjige.BrojStrana =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Sifra novog izdavaca: ");
                string novaSifraIzdavaca = Console.ReadLine() ?? "";

                Izdavac? noviIzdavacKnjige = izdavaci.FirstOrDefault(i =>
                    i.Sifra == novaSifraIzdavaca);

                if (noviIzdavacKnjige == null)
                {
                    Console.WriteLine("Izdavac nije pronadjen.");
                    break;
                }

                Izdavac? stariIzdavacKnjige = postojecaKnjiga.Izdavac;

                noviPodaciKnjige.Izdavac = noviIzdavacKnjige;


                Console.Write("Novi autori - brojevi licnih karata (odvojeni zarezom): ");
                string unosNovihAutora = Console.ReadLine() ?? "";

                List<Autor> noviAutori = new List<Autor>();

                foreach (string broj in unosNovihAutora.Split(',',
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    string brojLicneKarte = broj.Trim();

                    Autor? autor = autori.FirstOrDefault(a =>
                        a.BrojLicneKarte == brojLicneKarte);

                    if (autor == null)
                        throw new Exception(
                            $"Autor sa brojem licne karte {brojLicneKarte} nije pronadjen.");

                    if (!noviAutori.Contains(autor))
                        noviAutori.Add(autor);
                }

                if (noviAutori.Count == 0)
                    throw new Exception("Morate uneti bar jednog autora.");


                knjigaService.Izmeni(isbnZaIzmenu, noviPodaciKnjige);

                foreach (Autor autor in postojecaKnjiga.Autori.ToList())
                {
                    autor.Knjige.Remove(postojecaKnjiga);
                }

                postojecaKnjiga.Autori = noviAutori;

                foreach (Autor autor in noviAutori)
                {
                    if (!autor.Knjige.Contains(postojecaKnjiga))
                        autor.Knjige.Add(postojecaKnjiga);
                }

                if (stariIzdavacKnjige != null &&
                    stariIzdavacKnjige != noviIzdavacKnjige)
                {
                    stariIzdavacKnjige.Knjige.Remove(postojecaKnjiga);
                }

                if (!noviIzdavacKnjige.Knjige.Contains(postojecaKnjiga))
                {
                    noviIzdavacKnjige.Knjige.Add(postojecaKnjiga);
                }

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Knjiga je uspjesno izmenjena i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "14":
            try
            {
                Console.Write("ISBN knjige za brisanje: ");
                string isbnZaBrisanje = Console.ReadLine() ?? "";

                Console.Write("Da li ste sigurni? (da/ne): ");
                string potvrdaKnjige = Console.ReadLine() ?? "";

                if (potvrdaKnjige.ToLower() != "da")
                {
                    Console.WriteLine("Brisanje je otkazano.");
                    break;
                }

                knjigaService.Obrisi(isbnZaBrisanje);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Knjiga je uspjesno obrisana i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;


        case "15":
            try
            {
                Posetilac noviPosetilac = new Posetilac();

                Console.Write("Ime: ");
                noviPosetilac.Ime = Console.ReadLine() ?? "";

                Console.Write("Prezime: ");
                noviPosetilac.Prezime = Console.ReadLine() ?? "";

                Console.Write("Datum rodjenja (dd.MM.yyyy): ");
                noviPosetilac.DatumRodjenja = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Adresa adresaPosetioca = new Adresa();

                Console.Write("Ulica: ");
                adresaPosetioca.Ulica = Console.ReadLine() ?? "";

                Console.Write("Broj: ");
                adresaPosetioca.Broj = Console.ReadLine() ?? "";

                Console.Write("Grad: ");
                adresaPosetioca.Grad = Console.ReadLine() ?? "";

                Console.Write("Drzava: ");
                adresaPosetioca.Drzava = Console.ReadLine() ?? "";

                noviPosetilac.Adresa = adresaPosetioca;

                Console.Write("Kontakt telefon: ");
                noviPosetilac.KontaktTelefon = Console.ReadLine() ?? "";

                Console.Write("Email: ");
                noviPosetilac.Email = Console.ReadLine() ?? "";

                Console.Write("Broj clanske karte: ");
                noviPosetilac.BrojClanskeKarte = Console.ReadLine() ?? "";

                Console.Write("Trenutna godina clanstva: ");
                noviPosetilac.TrenutnaGodinaClanstva =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Status (R/V): ");
                noviPosetilac.Status = Enum.Parse<StatusPosetioca>(
                Console.ReadLine() ?? "", true);

                Console.Write("Prosecna ocena recenzija: ");
                noviPosetilac.ProsecnaOcenaRecenzija =
                    double.Parse(Console.ReadLine() ?? "",
                        System.Globalization.CultureInfo.CurrentCulture);

                posetilacService.Dodaj(noviPosetilac);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Posetilac je uspjesno dodat i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "16":
            try
            {
                Console.Write("Broj clanske karte za izmenu: ");
                string kartaZaIzmenu = Console.ReadLine() ?? "";

                Posetilac? postojeciPosetilac =
                    posetioci.FirstOrDefault(p =>
                        p.BrojClanskeKarte == kartaZaIzmenu);

                if (postojeciPosetilac == null)
                {
                    Console.WriteLine("Posetilac nije pronadjen.");
                    break;
                }

                Posetilac noviPodaciPosetioca = new Posetilac();

                Console.Write("Novo ime: ");
                noviPodaciPosetioca.Ime = Console.ReadLine() ?? "";

                Console.Write("Novo prezime: ");
                noviPodaciPosetioca.Prezime = Console.ReadLine() ?? "";

                Console.Write("Datum rodjenja (dd.MM.yyyy): ");
                noviPodaciPosetioca.DatumRodjenja = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Adresa novaAdresaPosetioca = new Adresa();

                Console.Write("Ulica: ");
                novaAdresaPosetioca.Ulica = Console.ReadLine() ?? "";

                Console.Write("Broj: ");
                novaAdresaPosetioca.Broj = Console.ReadLine() ?? "";

                Console.Write("Grad: ");
                novaAdresaPosetioca.Grad = Console.ReadLine() ?? "";

                Console.Write("Drzava: ");
                novaAdresaPosetioca.Drzava = Console.ReadLine() ?? "";

                noviPodaciPosetioca.Adresa = novaAdresaPosetioca;

                Console.Write("Kontakt telefon: ");
                noviPodaciPosetioca.KontaktTelefon = Console.ReadLine() ?? "";

                Console.Write("Email: ");
                noviPodaciPosetioca.Email = Console.ReadLine() ?? "";

                Console.Write("Trenutna godina clanstva: ");
                noviPodaciPosetioca.TrenutnaGodinaClanstva =
                    int.Parse(Console.ReadLine() ?? "");

                Console.Write("Status (R/V): ");
                noviPodaciPosetioca.Status = Enum.Parse<StatusPosetioca>(
                Console.ReadLine() ?? "", true);

                Console.Write("Prosecna ocena recenzija: ");
                noviPodaciPosetioca.ProsecnaOcenaRecenzija =
                    double.Parse(Console.ReadLine() ?? "",
                        System.Globalization.CultureInfo.CurrentCulture);

                posetilacService.Izmeni(
                    kartaZaIzmenu, noviPodaciPosetioca);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Posetilac je uspjesno izmenjen i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "17":
            try
            {
                Console.Write("Broj clanske karte za brisanje: ");
                string kartaZaBrisanje = Console.ReadLine() ?? "";

                Console.Write("Da li ste sigurni? (da/ne): ");
                string potvrdaPosetioca = Console.ReadLine() ?? "";

                if (potvrdaPosetioca.ToLower() != "da")
                {
                    Console.WriteLine("Brisanje je otkazano.");
                    break;
                }

                posetilacService.Obrisi(kartaZaBrisanje);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Posetilac je uspjesno obrisan i sacuvan.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;


        case "18":
            try
            {
                Console.Write("Broj clanske karte posetioca: ");
                string kartaKupca = Console.ReadLine() ?? "";

                Posetilac? kupac = posetioci.FirstOrDefault(p =>
                    p.BrojClanskeKarte == kartaKupca);

                if (kupac == null)
                {
                    Console.WriteLine("Posetilac nije pronadjen.");
                    break;
                }

                Console.Write("ISBN knjige: ");
                string isbnKupljeneKnjige = Console.ReadLine() ?? "";

                Knjiga? kupljenaKnjiga = knjige.FirstOrDefault(k =>
                    k.ISBN == isbnKupljeneKnjige);

                if (kupljenaKnjiga == null)
                {
                    Console.WriteLine("Knjiga nije pronadjena.");
                    break;
                }

                Console.Write("Datum kupovine (dd.MM.yyyy): ");
                DateTime datumNoveKupovine = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Console.Write("Ocena (1-5): ");
                int ocenaKupovine = int.Parse(Console.ReadLine() ?? "");

                Console.Write("Komentar: ");
                string komentarKupovine = Console.ReadLine() ?? "";

                Kupovina novaKupovina = new Kupovina
                {
                    Posetilac = kupac,
                    Knjiga = kupljenaKnjiga,
                    DatumKupovine = datumNoveKupovine,
                    Ocena = ocenaKupovine,
                    Komentar = komentarKupovine
                };

                kupovinaService.Dodaj(novaKupovina);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Kupovina je uspjesno dodata i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "19":
            try
            {
                Console.Write("Broj clanske karte posetioca: ");
                string kartaZaIzmenuKupovine = Console.ReadLine() ?? "";

                Console.Write("ISBN knjige: ");
                string isbnZaIzmenuKupovine = Console.ReadLine() ?? "";

                Console.Write("Datum kupovine (dd.MM.yyyy): ");
                DateTime datumZaIzmenuKupovine = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Console.Write("Nova ocena (1-5): ");
                int novaOcenaKupovine = int.Parse(Console.ReadLine() ?? "");

                Console.Write("Novi komentar: ");
                string noviKomentarKupovine = Console.ReadLine() ?? "";

                kupovinaService.Izmeni(
                    kartaZaIzmenuKupovine,
                    isbnZaIzmenuKupovine,
                    datumZaIzmenuKupovine,
                    novaOcenaKupovine,
                    noviKomentarKupovine);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Kupovina je uspjesno izmenjena i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;

        case "20":
            try
            {
                Console.Write("Broj clanske karte posetioca: ");
                string kartaZaBrisanjeKupovine = Console.ReadLine() ?? "";

                Console.Write("ISBN knjige: ");
                string isbnZaBrisanjeKupovine = Console.ReadLine() ?? "";

                Console.Write("Datum kupovine (dd.MM.yyyy): ");
                DateTime datumZaBrisanjeKupovine = DateTime.ParseExact(
                    Console.ReadLine() ?? "",
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);

                Console.Write("Da li ste sigurni? (da/ne): ");
                string potvrdaKupovine = Console.ReadLine() ?? "";

                if (potvrdaKupovine.ToLower() != "da")
                {
                    Console.WriteLine("Brisanje je otkazano.");
                    break;
                }

                kupovinaService.Obrisi(
                    kartaZaBrisanjeKupovine,
                    isbnZaBrisanjeKupovine,
                    datumZaBrisanjeKupovine);

                PodaciStorage.SacuvajSve(
                    autori, izdavaci, knjige, posetioci, kupovine);

                Console.WriteLine("Kupovina je uspjesno obrisana i sacuvana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
            break;









        case "0":
            return;

        default:
            Console.WriteLine("Nepostojeca opcija.");
            break;
    }
}

