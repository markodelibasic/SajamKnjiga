using System.Globalization;
using System;
using SajamKnjiga.Models;
using SajamKnjiga.DAO;

namespace SajamKnjiga.Konzola.ConsoleView;

public class AutorConsoleView
{
    private readonly AutorDAO _autorDAO;
    private readonly IzdavacDAO _izdavacDAO;
    private readonly IzdavacAutorDAO _izdavacAutorDAO;
    private readonly AdresaConsoleView _adresaConsoleView;
    private readonly KnjigaDAO _knjigaDAO;
    private readonly AutorKnjigaDAO _autorKnjigaDAO;
    public AutorConsoleView(
    AutorDAO autorDAO,
    IzdavacDAO izdavacDAO,
    IzdavacAutorDAO izdavacAutorDAO,
    KnjigaDAO knjigaDAO,
    AutorKnjigaDAO autorKnjigaDAO)
    {
        _autorDAO = autorDAO;
        _izdavacDAO = izdavacDAO;
        _izdavacAutorDAO = izdavacAutorDAO;
        _knjigaDAO = knjigaDAO;
        _autorKnjigaDAO = autorKnjigaDAO;
        _adresaConsoleView = new AdresaConsoleView();
    }

    public void PrikaziAutore()
    {
        foreach (Autor autor in _autorDAO.GetAllAutori())
        {
            Console.WriteLine($"ID: {autor.Id}");
            Console.WriteLine($"Ime: {autor.Ime}");
            Console.WriteLine($"Prezime: {autor.Prezime}");
            Console.WriteLine($"Datum rodjenja: {autor.DatumRodjenja:dd.MM.yyyy}");
            Console.WriteLine($"Telefon: {autor.Telefon}");
            Console.WriteLine($"Email: {autor.Email}");
            Console.WriteLine($"Broj licne karte: {autor.BrojLicneKarte}");
            Console.WriteLine($"Godine iskustva: {autor.GodineIskustva}");

            Console.Write("Adresa: ");
            _adresaConsoleView.PrikaziAdresu(autor.Adresa);

            Console.WriteLine("--------------------");
        }
    }


    private Autor UnesiAutora()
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

        Console.Write("Telefon: ");
        string telefon = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Broj licne karte: ");
        string brojLicneKarte = Console.ReadLine() ?? "";

        Console.Write("Godine iskustva: ");
        int godineIskustva = int.Parse(
            Console.ReadLine() ?? "");

        Adresa adresa = _adresaConsoleView.UnesiAdresu();

        return new Autor
        {
            Ime = ime,
            Prezime = prezime,
            DatumRodjenja = datumRodjenja,
            Telefon = telefon,
            Email = email,
            BrojLicneKarte = brojLicneKarte,
            GodineIskustva = godineIskustva,
            Adresa = adresa
        };
    }


    public void DodajAutora()
    {
        try
        {
            Autor autor = UnesiAutora();

            _autorDAO.AddAutor(autor);

            Console.WriteLine("Autor je uspesno dodat.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }


    public void IzmeniAutora()
    {
        try
        {
            PrikaziAutore();

            Console.Write("Unesite ID autora za izmenu: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Autor? stariAutor = _autorDAO.GetAutorById(id);

            if (stariAutor == null)
            {
                Console.WriteLine("Autor nije pronadjen.");
                return;
            }

            Autor autor = UnesiAutora();

            autor.Id = id;
            autor.BrojLicneKarte = stariAutor.BrojLicneKarte;

            _autorDAO.UpdateAutor(autor, _izdavacDAO);

            Console.WriteLine("Autor je uspesno izmenjen.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }


    public void ObrisiAutora()
    {
        try
        {
            PrikaziAutore();

            Console.Write("Unesite ID autora za brisanje: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Autor? autor = _autorDAO.RemoveAutor(
                id, _izdavacDAO, _izdavacAutorDAO);

            if (autor == null)
            {
                Console.WriteLine("Autor nije pronadjen.");
                return;
            }

            Console.WriteLine("Autor je uspesno obrisan.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void DodajKnjiguAutoru()
    {
        try
        {
            PrikaziAutore();

            Console.Write("Unesite ID autora: ");
            int autorId = int.Parse(Console.ReadLine() ?? "");

            Console.WriteLine("Dostupne knjige:");

            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
            {
                Console.WriteLine($"{knjiga.Id} - {knjiga.Naziv}");
            }

            Console.Write("Unesite ID knjige: ");
            int knjigaId = int.Parse(Console.ReadLine() ?? "");

            _autorKnjigaDAO.AddVeza(autorId, knjigaId);

            Console.WriteLine("Autor i knjiga su uspesno povezani.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void UkloniKnjiguAutoru()
    {
        try
        {
            PrikaziAutore();

            Console.Write("Unesite ID autora: ");
            int autorId = int.Parse(Console.ReadLine() ?? "");

            Autor autor = _autorDAO.GetAutorById(autorId)
                ?? throw new Exception("Autor nije pronadjen.");

            Console.WriteLine("Knjige izabranog autora:");

            foreach (Knjiga knjiga in autor.Knjige)
            {
                Console.WriteLine($"{knjiga.Id} - {knjiga.Naziv}");
            }

            Console.Write("Unesite ID knjige: ");
            int knjigaId = int.Parse(Console.ReadLine() ?? "");

            if (!autor.Knjige.Exists(k => k.Id == knjigaId))
            {
                Console.WriteLine("Veza ne postoji.");
                return;
            }

            _autorKnjigaDAO.RemoveVeza(autorId, knjigaId);

            Console.WriteLine("Veza je uspesno uklonjena.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

}
