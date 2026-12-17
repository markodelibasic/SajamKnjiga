
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Observer;

namespace SajamKnjiga.DAO;

public class KnjigaDAO
{
    private readonly List<Knjiga> _knjige;
    private readonly Storage<Knjiga> _storage;
    private readonly IzdavacDAO _izdavacDAO;

    public Subject KnjigaSubject;

    public KnjigaDAO(IzdavacDAO izdavacDAO)
    {
        _izdavacDAO = izdavacDAO;

        _storage = new Storage<Knjiga>("knjige.csv");
        _knjige = _storage.Load();

        foreach (Knjiga knjiga in _knjige)
        {
            knjiga.Izdavac = _izdavacDAO.GetIzdavacById(
                knjiga.IzdavacId)
                ?? throw new InvalidOperationException(
                    "Izdavac nije pronadjen.");

            knjiga.Izdavac.Knjige.Add(knjiga);
        }

        KnjigaSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_knjige.Count == 0) return 1;

        return _knjige.Max(k => k.Id) + 1;
    }

    public Knjiga AddKnjiga(Knjiga knjiga)
    {
        if (knjiga == null)
        {
            throw new ArgumentNullException(nameof(knjiga));
        }

        if (_knjige.Any(k => k.ISBN == knjiga.ISBN))
        {
            throw new Exception(
                "Knjiga sa tim ISBN brojem vec postoji.");
        }

        knjiga.Izdavac = _izdavacDAO.GetIzdavacById(
            knjiga.Izdavac.Id)
            ?? throw new Exception("Izdavac nije pronadjen.");

        knjiga.Id = GenerateId();
        knjiga.IzdavacId = knjiga.Izdavac.Id;

        _knjige.Add(knjiga);
        knjiga.Izdavac.Knjige.Add(knjiga);

        _storage.Save(_knjige);

        KnjigaSubject.NotifyObservers();

        return knjiga;
    }

    public Knjiga? UpdateKnjiga(Knjiga knjiga)
    {
        Knjiga? oldKnjiga = GetKnjigaById(knjiga.Id);

        if (oldKnjiga == null) return null;

        Izdavac noviIzdavac = _izdavacDAO.GetIzdavacById(
            knjiga.Izdavac.Id)
            ?? throw new Exception("Izdavac nije pronadjen.");

        oldKnjiga.Naziv = knjiga.Naziv;
        oldKnjiga.Zanr = knjiga.Zanr;
        oldKnjiga.GodinaIzdanja = knjiga.GodinaIzdanja;
        oldKnjiga.Cena = knjiga.Cena;
        oldKnjiga.BrojStrana = knjiga.BrojStrana;

        oldKnjiga.Izdavac.Knjige.Remove(oldKnjiga);

        oldKnjiga.Izdavac = noviIzdavac;
        oldKnjiga.IzdavacId = noviIzdavac.Id;

        noviIzdavac.Knjige.Add(oldKnjiga);

        _storage.Save(_knjige);

        KnjigaSubject.NotifyObservers();

        return oldKnjiga;
    }


    public Knjiga? RemoveKnjiga(
        int id,
        AutorKnjigaDAO autorKnjigaDAO,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        Knjiga? knjiga = GetKnjigaById(id);

        if (knjiga == null) return null;

        if (knjiga.Kupili.Count > 0)
        {
            throw new Exception(
                "Nije moguce obrisati knjigu koja ima kupovine.");
        }

        autorKnjigaDAO.RemoveVezeZaKnjigu(id);

        posetilacKnjigaDAO.RemoveVezeZaKnjigu(id);

        knjiga.Izdavac.Knjige.Remove(knjiga);

        _knjige.Remove(knjiga);

        _storage.Save(_knjige);

        KnjigaSubject.NotifyObservers();

        return knjiga;
    }


    public Knjiga? GetKnjigaById(int id)
    {
        return _knjige.Find(k => k.Id == id);
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjige;
    }

    public void Save()
    {
        _storage.Save(_knjige);
    }
}
