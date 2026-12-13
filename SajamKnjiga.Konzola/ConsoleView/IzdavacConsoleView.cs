
using System;
using SajamKnjiga.Models;
using SajamKnjiga.DAO;

namespace SajamKnjiga.Konzola.ConsoleView;

public class IzdavacConsoleView
{
    private readonly IzdavacDAO _izdavacDAO;
    private readonly AutorDAO _autorDAO;
    private readonly IzdavacAutorDAO _izdavacAutorDAO;

    public IzdavacConsoleView(
        IzdavacDAO izdavacDAO,
        AutorDAO autorDAO,
        IzdavacAutorDAO izdavacAutorDAO)
    {
        _izdavacDAO = izdavacDAO;
        _autorDAO = autorDAO;
        _izdavacAutorDAO = izdavacAutorDAO;
    }

    public void PrikaziIzdavace()
    {
        foreach (Izdavac izdavac in _izdavacDAO.GetAllIzdavaci())
        {
            Console.WriteLine($"ID: {izdavac.Id}");
            Console.WriteLine($"Sifra: {izdavac.Sifra}");
            Console.WriteLine($"Naziv: {izdavac.Naziv}");

            if (izdavac.SefIzdavaca != null)
            {
                Console.WriteLine(
                    $"Sef: {izdavac.SefIzdavaca.Ime} " +
                    $"{izdavac.SefIzdavaca.Prezime}");
            }
            else
            {
                Console.WriteLine("Sef nije dodeljen.");
            }
            Console.WriteLine("Autori izdavaca:");

            foreach (Autor autor in izdavac.Autori)
            {
                Console.WriteLine(
                    $"{autor.Id} - {autor.Ime} {autor.Prezime}");
            }
            Console.WriteLine("--------------------");
        }
    }

    private Izdavac UnesiIzdavaca(string? postojecaSifra = null)
    {
        string sifra;

        if (postojecaSifra == null)
        {
            Console.Write("Sifra: ");
            sifra = Console.ReadLine() ?? "";
        }
        else
        {
            sifra = postojecaSifra;
        }

        Console.Write("Naziv: ");
        string naziv = Console.ReadLine() ?? "";

        Console.WriteLine("Dostupni autori:");

        foreach (Autor autor in _autorDAO.GetAllAutori())
        {
            Console.WriteLine(
                $"{autor.Id} - {autor.Ime} {autor.Prezime}, " +
                $"iskustvo: {autor.GodineIskustva}");
        }

        Console.Write("ID sefa izdavaca (0 ako nema sefa): ");
        int sefId = int.Parse(Console.ReadLine() ?? "");

        Autor? sef = null;

        if (sefId != 0)
        {
            sef = _autorDAO.GetAutorById(sefId)
                ?? throw new Exception("Autor nije pronadjen.");
        }

        return new Izdavac
        {
            Sifra = sifra,
            Naziv = naziv,
            SefIzdavaca = sef!
        };
    }

    public void DodajIzdavaca()
    {
        try
        {
            Izdavac izdavac = UnesiIzdavaca();

            _izdavacDAO.AddIzdavac(izdavac);

            Console.WriteLine("Izdavac je uspesno dodat.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void IzmeniIzdavaca()
    {
        try
        {
            PrikaziIzdavace();

            Console.Write("Unesite ID izdavaca za izmenu: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Izdavac? stariIzdavac =
                _izdavacDAO.GetIzdavacById(id);

            if (stariIzdavac == null)
            {
                Console.WriteLine("Izdavac nije pronadjen.");
                return;
            }

            Izdavac izdavac =
                UnesiIzdavaca(stariIzdavac.Sifra);

            izdavac.Id = id;

            _izdavacDAO.UpdateIzdavac(izdavac);

            Console.WriteLine("Izdavac je uspesno izmenjen.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void ObrisiIzdavaca()
    {
        try
        {
            PrikaziIzdavace();

            Console.Write("Unesite ID izdavaca za brisanje: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Izdavac? izdavac = _izdavacDAO.RemoveIzdavac(
                id, _izdavacAutorDAO);

            if (izdavac == null)
            {
                Console.WriteLine("Izdavac nije pronadjen.");
                return;
            }

            Console.WriteLine("Izdavac je uspesno obrisan.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void DodajAutoraIzdavacu()
    {
        try
        {
            PrikaziIzdavace();

            Console.Write("Unesite ID izdavaca: ");
            int izdavacId = int.Parse(Console.ReadLine() ?? "");

            Console.WriteLine("Dostupni autori:");

            foreach (Autor autor in _autorDAO.GetAllAutori())
            {
                Console.WriteLine(
                    $"{autor.Id} - {autor.Ime} {autor.Prezime}");
            }

            Console.Write("Unesite ID autora: ");
            int autorId = int.Parse(Console.ReadLine() ?? "");

            _izdavacAutorDAO.AddVeza(izdavacId, autorId);

            Console.WriteLine("Izdavac i autor su uspesno povezani.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void UkloniAutoraIzdavacu()
    {
        try
        {
            PrikaziIzdavace();

            Console.Write("Unesite ID izdavaca: ");
            int izdavacId = int.Parse(Console.ReadLine() ?? "");

            Izdavac izdavac = _izdavacDAO.GetIzdavacById(izdavacId)
                ?? throw new Exception("Izdavac nije pronadjen.");

            Console.WriteLine("Autori izabranog izdavaca:");

            foreach (Autor autor in izdavac.Autori)
            {
                Console.WriteLine(
                    $"{autor.Id} - {autor.Ime} {autor.Prezime}");
            }

            Console.Write("Unesite ID autora: ");
            int autorId = int.Parse(Console.ReadLine() ?? "");

            if (!izdavac.Autori.Exists(a => a.Id == autorId))
            {
                Console.WriteLine("Veza ne postoji.");
                return;
            }

            _izdavacAutorDAO.RemoveVeza(izdavacId, autorId);

            Console.WriteLine("Veza je uspesno uklonjena.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

}
