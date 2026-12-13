
using System;

namespace SajamKnjiga.Konzola.ConsoleView;

public class MainConsoleView
{
    private readonly AutorConsoleView _autorView;
    private readonly IzdavacConsoleView _izdavacView;
    private readonly KnjigaConsoleView _knjigaView;
    private readonly PosetilacConsoleView _posetilacView;
    private readonly KupovinaConsoleView _kupovinaView;

    public MainConsoleView(
        AutorConsoleView autorView,
        IzdavacConsoleView izdavacView,
        KnjigaConsoleView knjigaView,
        PosetilacConsoleView posetilacView,
        KupovinaConsoleView kupovinaView)
    {
        _autorView = autorView;
        _izdavacView = izdavacView;
        _knjigaView = knjigaView;
        _posetilacView = posetilacView;
        _kupovinaView = kupovinaView;
    }

    private void PrikaziMeni()
    {
        Console.WriteLine("\n===== SAJAM KNJIGA =====");

        Console.WriteLine("1. Prikaz autora");
        Console.WriteLine("2. Prikaz izdavaca");
        Console.WriteLine("3. Prikaz knjiga");
        Console.WriteLine("4. Prikaz posetilaca");
        Console.WriteLine("5. Prikaz kupovina");

        Console.WriteLine("6. Dodavanje autora");
        Console.WriteLine("7. Izmena autora");
        Console.WriteLine("8. Brisanje autora");

        Console.WriteLine("9. Dodavanje izdavaca");
        Console.WriteLine("10. Izmena izdavaca");
        Console.WriteLine("11. Brisanje izdavaca");

        Console.WriteLine("12. Dodavanje knjige");
        Console.WriteLine("13. Izmena knjige");
        Console.WriteLine("14. Brisanje knjige");

        Console.WriteLine("15. Dodavanje posetioca");
        Console.WriteLine("16. Izmena posetioca");
        Console.WriteLine("17. Brisanje posetioca");

        Console.WriteLine("18. Dodavanje kupovine");
        Console.WriteLine("19. Izmena kupovine");
        Console.WriteLine("20. Brisanje kupovine");

        Console.WriteLine("21. Dodavanje knjige autoru");
        Console.WriteLine("22. Uklanjanje knjige autoru");

        Console.WriteLine("23. Dodavanje autora izdavacu");
        Console.WriteLine("24. Uklanjanje autora izdavacu");

        Console.WriteLine("25. Dodavanje knjige na listu zelja");
        Console.WriteLine("26. Uklanjanje knjige sa liste zelja");

        Console.WriteLine("0. Izlaz");

        Console.Write("\nIzaberite opciju: ");
    }

    public void Run()
    {
        while (true)
        {
            PrikaziMeni();

            string opcija = Console.ReadLine() ?? "0";

            switch (opcija)
            {
                case "1":
                    _autorView.PrikaziAutore();
                    break;

                case "2":
                    _izdavacView.PrikaziIzdavace();
                    break;

                case "3":
                    _knjigaView.PrikaziKnjige();
                    break;

                case "4":
                    _posetilacView.PrikaziPosetioce();
                    break;

                case "5":
                    _kupovinaView.PrikaziKupovine();
                    break;

                case "6":
                    _autorView.DodajAutora();
                    break;

                case "7":
                    _autorView.IzmeniAutora();
                    break;

                case "8":
                    _autorView.ObrisiAutora();
                    break;

                case "9":
                    _izdavacView.DodajIzdavaca();
                    break;

                case "10":
                    _izdavacView.IzmeniIzdavaca();
                    break;

                case "11":
                    _izdavacView.ObrisiIzdavaca();
                    break;

                case "12":
                    _knjigaView.DodajKnjigu();
                    break;

                case "13":
                    _knjigaView.IzmeniKnjigu();
                    break;

                case "14":
                    _knjigaView.ObrisiKnjigu();
                    break;

                case "15":
                    _posetilacView.DodajPosetioca();
                    break;

                case "16":
                    _posetilacView.IzmeniPosetioca();
                    break;

                case "17":
                    _posetilacView.ObrisiPosetioca();
                    break;

                case "18":
                    _kupovinaView.DodajKupovinu();
                    break;

                case "19":
                    _kupovinaView.IzmeniKupovinu();
                    break;

                case "20":
                    _kupovinaView.ObrisiKupovinu();
                    break;

                case "21":
                    _autorView.DodajKnjiguAutoru();
                    break;

                case "22":
                    _autorView.UkloniKnjiguAutoru();
                    break;

                case "23":
                    _izdavacView.DodajAutoraIzdavacu();
                    break;

                case "24":
                    _izdavacView.UkloniAutoraIzdavacu();
                    break;

                case "25":
                    _posetilacView.DodajKnjiguNaListuZelja();
                    break;

                case "26":
                    _posetilacView.UkloniKnjiguSaListeZelja();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Nepostojeca opcija.");
                    break;
            }
        }
    }
}
