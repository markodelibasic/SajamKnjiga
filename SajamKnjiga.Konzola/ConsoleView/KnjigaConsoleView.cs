
using System;
using SajamKnjiga.Models;
using SajamKnjiga.DAO;

namespace SajamKnjiga.Konzola.ConsoleView;

public class KnjigaConsoleView
{
    private readonly KnjigaDAO _knjigaDAO;
    private readonly IzdavacDAO _izdavacDAO;
    private readonly AutorKnjigaDAO _autorKnjigaDAO;
    private readonly PosetilacKnjigaDAO _posetilacKnjigaDAO;

    public KnjigaConsoleView(
        KnjigaDAO knjigaDAO,
        IzdavacDAO izdavacDAO,
        AutorKnjigaDAO autorKnjigaDAO,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        _knjigaDAO = knjigaDAO;
        _izdavacDAO = izdavacDAO;
        _autorKnjigaDAO = autorKnjigaDAO;
        _posetilacKnjigaDAO = posetilacKnjigaDAO;
    }

    public void PrikaziKnjige()
    {
        foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
        {
            Console.WriteLine($"ID: {knjiga.Id}");
            Console.WriteLine($"ISBN: {knjiga.ISBN}");
            Console.WriteLine($"Naziv: {knjiga.Naziv}");
            Console.WriteLine($"Zanr: {knjiga.Zanr}");
            Console.WriteLine($"Godina izdanja: {knjiga.GodinaIzdanja}");
            Console.WriteLine($"Cena: {knjiga.Cena}");
            Console.WriteLine($"Broj strana: {knjiga.BrojStrana}");
            Console.WriteLine($"Izdavac: {knjiga.Izdavac.Naziv}");

            Console.WriteLine("Autori:");

            foreach (Autor autor in knjiga.Autori)
            {
                Console.WriteLine(
                    $"{autor.Ime} {autor.Prezime}");
            }

            Console.WriteLine("--------------------");
        }
    }

    private Knjiga UnesiKnjigu(string? postojeciISBN = null)
    {
        string isbn;

        if (postojeciISBN == null)
        {
            Console.Write("ISBN: ");
            isbn = Console.ReadLine() ?? "";
        }
        else
        {
            isbn = postojeciISBN;
        }

        Console.Write("Naziv: ");
        string naziv = Console.ReadLine() ?? "";

        Console.Write("Zanr: ");
        string zanr = Console.ReadLine() ?? "";

        Console.Write("Godina izdanja: ");
        int godinaIzdanja = int.Parse(
            Console.ReadLine() ?? "");

        Console.Write("Cena: ");
        decimal cena = decimal.Parse(
            Console.ReadLine() ?? "");

        Console.Write("Broj strana: ");
        int brojStrana = int.Parse(
            Console.ReadLine() ?? "");

        Console.WriteLine("Dostupni izdavaci:");

        foreach (Izdavac izdavac in _izdavacDAO.GetAllIzdavaci())
        {
            Console.WriteLine(
                $"{izdavac.Id} - {izdavac.Naziv}");
        }

        Console.Write("Unesite ID izdavaca: ");
        int izdavacId = int.Parse(
            Console.ReadLine() ?? "");

        Izdavac izabraniIzdavac =
            _izdavacDAO.GetIzdavacById(izdavacId)
            ?? throw new Exception("Izdavac nije pronadjen.");

        return new Knjiga
        {
            ISBN = isbn,
            Naziv = naziv,
            Zanr = zanr,
            GodinaIzdanja = godinaIzdanja,
            Cena = cena,
            BrojStrana = brojStrana,
            Izdavac = izabraniIzdavac,
            IzdavacId = izdavacId
        };
    }

    public void DodajKnjigu()
    {
        try
        {
            Knjiga knjiga = UnesiKnjigu();

            _knjigaDAO.AddKnjiga(knjiga);

            Console.WriteLine("Knjiga je uspesno dodata.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void IzmeniKnjigu()
    {
        try
        {
            PrikaziKnjige();

            Console.Write("Unesite ID knjige za izmenu: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Knjiga? staraKnjiga =
                _knjigaDAO.GetKnjigaById(id);

            if (staraKnjiga == null)
            {
                Console.WriteLine("Knjiga nije pronadjena.");
                return;
            }

            Knjiga knjiga = UnesiKnjigu(staraKnjiga.ISBN);

            knjiga.Id = id;

            _knjigaDAO.UpdateKnjiga(knjiga);

            Console.WriteLine("Knjiga je uspesno izmenjena.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void ObrisiKnjigu()
    {
        try
        {
            PrikaziKnjige();

            Console.Write("Unesite ID knjige za brisanje: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Knjiga? knjiga = _knjigaDAO.RemoveKnjiga(
                id,
                _autorKnjigaDAO,
                _posetilacKnjigaDAO);

            if (knjiga == null)
            {
                Console.WriteLine("Knjiga nije pronadjena.");
                return;
            }

            Console.WriteLine("Knjiga je uspesno obrisana.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }
}
