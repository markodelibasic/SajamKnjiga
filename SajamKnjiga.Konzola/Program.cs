
using System;
using System.IO;
using SajamKnjiga.DAO;
using SajamKnjiga.Konzola.ConsoleView;

// Podesavanje putanje do podataka
Directory.SetCurrentDirectory(
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "SajamKnjiga", "bin", "Debug",
            "net10.0-windows")));

// Kreiranje osnovnih DAO objekata
AdresaDAO adresaDAO = new AdresaDAO();

AutorDAO autorDAO = new AutorDAO(adresaDAO);

IzdavacDAO izdavacDAO = new IzdavacDAO(autorDAO);

KnjigaDAO knjigaDAO = new KnjigaDAO(izdavacDAO);

PosetilacDAO posetilacDAO = new PosetilacDAO(adresaDAO);

// Kreiranje DAO objekata za veze
AutorKnjigaDAO autorKnjigaDAO =
    new AutorKnjigaDAO(autorDAO, knjigaDAO);

IzdavacAutorDAO izdavacAutorDAO =
    new IzdavacAutorDAO(izdavacDAO, autorDAO);

PosetilacKnjigaDAO posetilacKnjigaDAO =
    new PosetilacKnjigaDAO(posetilacDAO, knjigaDAO);

KupovinaDAO kupovinaDAO =
    new KupovinaDAO(posetilacDAO, knjigaDAO,
        posetilacKnjigaDAO);

// Kreiranje ConsoleView objekata
AutorConsoleView autorView =
    new AutorConsoleView(autorDAO, izdavacDAO,
        izdavacAutorDAO, knjigaDAO, autorKnjigaDAO);

IzdavacConsoleView izdavacView =
    new IzdavacConsoleView(izdavacDAO, autorDAO,
        izdavacAutorDAO);

KnjigaConsoleView knjigaView =
    new KnjigaConsoleView(knjigaDAO, izdavacDAO,
        autorKnjigaDAO, posetilacKnjigaDAO);

PosetilacConsoleView posetilacView =
    new PosetilacConsoleView(posetilacDAO,
        posetilacKnjigaDAO, knjigaDAO);

KupovinaConsoleView kupovinaView =
    new KupovinaConsoleView(kupovinaDAO,
        posetilacDAO, knjigaDAO);

// Kreiranje glavnog menija
MainConsoleView mainView =
    new MainConsoleView(autorView, izdavacView,
        knjigaView, posetilacView, kupovinaView);

// Pokretanje programa
mainView.Run();
