using System.Globalization;
using System;
using SajamKnjiga.Models;
using SajamKnjiga.DAO;

namespace SajamKnjiga.Konzola.ConsoleView;

public class PosetilacConsoleView
{
    private readonly PosetilacDAO _posetilacDAO;
    private readonly PosetilacKnjigaDAO _posetilacKnjigaDAO;
    private readonly AdresaConsoleView _adresaConsoleView;
    private readonly KnjigaDAO _knjigaDAO;

    public PosetilacConsoleView(
    PosetilacDAO posetilacDAO,
    PosetilacKnjigaDAO posetilacKnjigaDAO,
    KnjigaDAO knjigaDAO)
    {
        _posetilacDAO = posetilacDAO;
        _posetilacKnjigaDAO = posetilacKnjigaDAO;
        _knjigaDAO = knjigaDAO;
        _adresaConsoleView = new AdresaConsoleView();
    }

    public void PrikaziPosetioce()
    {
        foreach (Posetilac posetilac in
                 _posetilacDAO.GetAllPosetioci())
        {
            Console.WriteLine($"ID: {posetilac.Id}");
            Console.WriteLine($"Ime: {posetilac.Ime}");
            Console.WriteLine($"Prezime: {posetilac.Prezime}");
            Console.WriteLine($"Datum rodjenja: {posetilac.DatumRodjenja:dd.MM.yyyy}");
            Console.WriteLine($"Telefon: {posetilac.KontaktTelefon}");
            Console.WriteLine($"Email: {posetilac.Email}");
            Console.WriteLine($"Broj clanske karte: {posetilac.BrojClanskeKarte}");
            Console.WriteLine($"Godina clanstva: {posetilac.TrenutnaGodinaClanstva}");
            Console.WriteLine($"Status: {posetilac.Status}");
            Console.WriteLine($"Prosecna ocena: {posetilac.ProsecnaOcenaRecenzija}");

            Console.Write("Adresa: ");
            _adresaConsoleView.PrikaziAdresu(posetilac.Adresa);

            Console.WriteLine("Kupljene knjige:");

            foreach (Kupovina kupovina in posetilac.Kupovine)
            {
                Console.WriteLine(kupovina.Knjiga.Naziv);
            }

            Console.WriteLine("Lista zelja:");

            foreach (Knjiga knjiga in posetilac.ListaZelja)
            {
                Console.WriteLine(knjiga.Naziv);
            }

            Console.WriteLine("--------------------");
        }
    }

    private Posetilac UnesiPosetioca(
        string? postojecaClanskaKarta = null)
    {
        Console.Write("Ime: ");
        string ime = Console.ReadLine() ?? "";

        Console.Write("Prezime: ");
        string prezime = Console.ReadLine() ?? "";

        Console.Write("Datum rodjenja (dd.MM.yyyy): ");
        DateTime datumRodjenja = DateTime.ParseExact(
            Console.ReadLine() ?? "",
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture);

        Console.Write("Kontakt telefon: ");
        string telefon = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        string brojClanskeKarte;

        if (postojecaClanskaKarta == null)
        {
            Console.Write("Broj clanske karte: ");
            brojClanskeKarte = Console.ReadLine() ?? "";
        }
        else
        {
            brojClanskeKarte = postojecaClanskaKarta;
        }

        Console.Write("Trenutna godina clanstva: ");
        int godinaClanstva = int.Parse(
            Console.ReadLine() ?? "");

        Console.Write("Status (R/V): ");
        string unosStatusa =
            (Console.ReadLine() ?? "").Trim().ToUpper();

        if (unosStatusa != "R" && unosStatusa != "V")
        {
            throw new Exception("Status mora biti R ili V.");
        }

        StatusPosetioca status =
            Enum.Parse<StatusPosetioca>(unosStatusa);

        Console.Write("Prosecna ocena recenzija: ");
        double prosecnaOcena = double.Parse(
            Console.ReadLine() ?? "");

        Adresa adresa = _adresaConsoleView.UnesiAdresu();

        return new Posetilac
        {
            Ime = ime,
            Prezime = prezime,
            DatumRodjenja = datumRodjenja,
            KontaktTelefon = telefon,
            Email = email,
            BrojClanskeKarte = brojClanskeKarte,
            TrenutnaGodinaClanstva = godinaClanstva,
            Status = status,
            ProsecnaOcenaRecenzija = prosecnaOcena,
            Adresa = adresa
        };
    }

    public void DodajPosetioca()
    {
        try
        {
            Posetilac posetilac = UnesiPosetioca();

            _posetilacDAO.AddPosetilac(posetilac);

            Console.WriteLine("Posetilac je uspesno dodat.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void IzmeniPosetioca()
    {
        try
        {
            PrikaziPosetioce();

            Console.Write("Unesite ID posetioca za izmenu: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Posetilac? stariPosetilac =
                _posetilacDAO.GetPosetilacById(id);

            if (stariPosetilac == null)
            {
                Console.WriteLine("Posetilac nije pronadjen.");
                return;
            }

            Posetilac posetilac = UnesiPosetioca(
                stariPosetilac.BrojClanskeKarte);

            posetilac.Id = id;

            _posetilacDAO.UpdatePosetilac(posetilac);

            Console.WriteLine("Posetilac je uspesno izmenjen.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void ObrisiPosetioca()
    {
        try
        {
            PrikaziPosetioce();

            Console.Write("Unesite ID posetioca za brisanje: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Posetilac? posetilac =
                _posetilacDAO.RemovePosetilac(
                    id, _posetilacKnjigaDAO);

            if (posetilac == null)
            {
                Console.WriteLine("Posetilac nije pronadjen.");
                return;
            }

            Console.WriteLine("Posetilac je uspesno obrisan.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void DodajKnjiguNaListuZelja()
    {
        try
        {
            PrikaziPosetioce();

            Console.Write("Unesite ID posetioca: ");
            int posetilacId = int.Parse(Console.ReadLine() ?? "");

            Console.WriteLine("Dostupne knjige:");

            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
            {
                Console.WriteLine(
                    $"{knjiga.Id} - {knjiga.Naziv}");
            }

            Console.Write("Unesite ID knjige: ");
            int knjigaId = int.Parse(Console.ReadLine() ?? "");

            _posetilacKnjigaDAO.AddVeza(posetilacId, knjigaId);

            Console.WriteLine("Knjiga je dodata na listu zelja.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void UkloniKnjiguSaListeZelja()
    {
        try
        {
            PrikaziPosetioce();

            Console.Write("Unesite ID posetioca: ");
            int posetilacId = int.Parse(Console.ReadLine() ?? "");

            Posetilac posetilac =
                _posetilacDAO.GetPosetilacById(posetilacId)
                ?? throw new Exception("Posetilac nije pronadjen.");

            Console.WriteLine("Knjige na listi zelja:");

            foreach (Knjiga knjiga in posetilac.ListaZelja)
            {
                Console.WriteLine(
                    $"{knjiga.Id} - {knjiga.Naziv}");
            }

            Console.Write("Unesite ID knjige: ");
            int knjigaId = int.Parse(Console.ReadLine() ?? "");

            if (!posetilac.ListaZelja.Exists(k => k.Id == knjigaId))
            {
                Console.WriteLine("Knjiga nije na listi zelja.");
                return;
            }

            _posetilacKnjigaDAO.RemoveVeza(posetilacId, knjigaId);

            Console.WriteLine("Knjiga je uklonjena sa liste zelja.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

}
