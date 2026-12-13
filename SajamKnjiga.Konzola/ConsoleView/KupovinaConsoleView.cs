using System.Globalization;
using System;
using SajamKnjiga.Models;
using SajamKnjiga.DAO;

namespace SajamKnjiga.Konzola.ConsoleView;

public class KupovinaConsoleView
{
    private readonly KupovinaDAO _kupovinaDAO;
    private readonly PosetilacDAO _posetilacDAO;
    private readonly KnjigaDAO _knjigaDAO;

    public KupovinaConsoleView(
        KupovinaDAO kupovinaDAO,
        PosetilacDAO posetilacDAO,
        KnjigaDAO knjigaDAO)
    {
        _kupovinaDAO = kupovinaDAO;
        _posetilacDAO = posetilacDAO;
        _knjigaDAO = knjigaDAO;
    }

    public void PrikaziKupovine()
    {
        foreach (Kupovina kupovina in
                 _kupovinaDAO.GetAllKupovine())
        {
            Console.WriteLine($"ID: {kupovina.Id}");

            Console.WriteLine(
                $"Posetilac: {kupovina.Posetilac.Ime} " +
                $"{kupovina.Posetilac.Prezime}");

            Console.WriteLine(
                $"Knjiga: {kupovina.Knjiga.Naziv}");

            Console.WriteLine(
                $"Datum kupovine: {kupovina.DatumKupovine:dd.MM.yyyy}");

            Console.WriteLine($"Ocena: {kupovina.Ocena}");
            Console.WriteLine($"Komentar: {kupovina.Komentar}");

            Console.WriteLine("--------------------");
        }
    }

    private Kupovina UnesiKupovinu()
    {
        Console.WriteLine("Dostupni posetioci:");

        foreach (Posetilac posetilac in
                 _posetilacDAO.GetAllPosetioci())
        {
            Console.WriteLine(
                $"{posetilac.Id} - {posetilac.Ime} " +
                $"{posetilac.Prezime}");
        }

        Console.Write("Unesite ID posetioca: ");
        int posetilacId = int.Parse(
            Console.ReadLine() ?? "");

        Posetilac izabraniPosetilac =
            _posetilacDAO.GetPosetilacById(posetilacId)
            ?? throw new Exception("Posetilac nije pronadjen.");

        Console.WriteLine("Dostupne knjige:");

        foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
        {
            Console.WriteLine(
                $"{knjiga.Id} - {knjiga.Naziv}");
        }

        Console.Write("Unesite ID knjige: ");
        int knjigaId = int.Parse(
            Console.ReadLine() ?? "");

        Knjiga izabranaKnjiga =
            _knjigaDAO.GetKnjigaById(knjigaId)
            ?? throw new Exception("Knjiga nije pronadjena.");

        Console.Write("Datum kupovine (dd.MM.yyyy): ");
        DateTime datumKupovine = DateTime.ParseExact(
            Console.ReadLine() ?? "",
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture);

        Console.Write("Ocena (1-5): ");
        int ocena = int.Parse(
            Console.ReadLine() ?? "");

        Console.Write("Komentar: ");
        string komentar = Console.ReadLine() ?? "";

        return new Kupovina
        {
            Posetilac = izabraniPosetilac,
            PosetilacId = posetilacId,
            Knjiga = izabranaKnjiga,
            KnjigaId = knjigaId,
            DatumKupovine = datumKupovine,
            Ocena = ocena,
            Komentar = komentar
        };
    }

    public void DodajKupovinu()
    {
        try
        {
            Kupovina kupovina = UnesiKupovinu();

            _kupovinaDAO.AddKupovina(kupovina);

            Console.WriteLine("Kupovina je uspesno dodata.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void IzmeniKupovinu()
    {
        try
        {
            PrikaziKupovine();

            Console.Write("Unesite ID kupovine za izmenu: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Kupovina? staraKupovina =
                _kupovinaDAO.GetKupovinaById(id);

            if (staraKupovina == null)
            {
                Console.WriteLine("Kupovina nije pronadjena.");
                return;
            }

            Console.Write("Nova ocena (1-5): ");
            int ocena = int.Parse(
                Console.ReadLine() ?? "");

            Console.Write("Novi komentar: ");
            string komentar = Console.ReadLine() ?? "";

            Kupovina kupovina = new Kupovina
            {
                Id = id,
                Posetilac = staraKupovina.Posetilac,
                PosetilacId = staraKupovina.PosetilacId,
                Knjiga = staraKupovina.Knjiga,
                KnjigaId = staraKupovina.KnjigaId,
                DatumKupovine = staraKupovina.DatumKupovine,
                Ocena = ocena,
                Komentar = komentar
            };

            _kupovinaDAO.UpdateKupovina(kupovina);

            Console.WriteLine("Kupovina je uspesno izmenjena.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }

    public void ObrisiKupovinu()
    {
        try
        {
            PrikaziKupovine();

            Console.Write("Unesite ID kupovine za brisanje: ");
            int id = int.Parse(Console.ReadLine() ?? "");

            Kupovina? kupovina =
                _kupovinaDAO.RemoveKupovina(id);

            if (kupovina == null)
            {
                Console.WriteLine("Kupovina nije pronadjena.");
                return;
            }

            Console.WriteLine("Kupovina je uspesno obrisana.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greska: {ex.Message}");
        }
    }
}

