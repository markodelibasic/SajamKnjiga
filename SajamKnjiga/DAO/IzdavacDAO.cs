
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Observer;

namespace SajamKnjiga.DAO;

public class IzdavacDAO
{
    private readonly List<Izdavac> _izdavaci;
    private readonly Storage<Izdavac> _storage;
    private readonly AutorDAO _autorDAO;

    public Subject IzdavacSubject;

    public IzdavacDAO(AutorDAO autorDAO)
    {
        _autorDAO = autorDAO;

        _storage = new Storage<Izdavac>("izdavaci.csv");
        _izdavaci = _storage.Load();

        foreach (Izdavac izdavac in _izdavaci)
        {
            if (izdavac.SefIzdavacaId.HasValue)
            {
                izdavac.SefIzdavaca = _autorDAO.GetAutorById(
                    izdavac.SefIzdavacaId.Value)
                    ?? throw new InvalidOperationException(
                        "Sef izdavaca nije pronadjen.");
            }
        }
        IzdavacSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_izdavaci.Count == 0) return 1;

        return _izdavaci.Max(i => i.Id) + 1;
    }

    private Autor? ProveriSefaIzdavaca(Autor? sef)
    {
        if (sef == null)
            return null;

        Autor autor = _autorDAO.GetAutorById(sef.Id)
            ?? throw new Exception("Autor nije pronadjen.");

        if (autor.GodineIskustva < 5)
        {
            throw new Exception(
                "Sef izdavaca mora imati najmanje 5 godina iskustva.");
        }

        return autor;
    }

    public Izdavac AddIzdavac(Izdavac izdavac)
    {
        if (izdavac == null)
        {
            throw new ArgumentNullException(nameof(izdavac));
        }

        if (_izdavaci.Any(i => i.Sifra == izdavac.Sifra))
        {
            throw new Exception(
                "Izdavac sa tom sifrom vec postoji.");
        }

        izdavac.SefIzdavaca =
    ProveriSefaIzdavaca(izdavac.SefIzdavaca)!;

        izdavac.Id = GenerateId();
        izdavac.SefIzdavacaId = izdavac.SefIzdavaca?.Id;

        _izdavaci.Add(izdavac);
        _storage.Save(_izdavaci);

        IzdavacSubject.NotifyObservers();

        return izdavac;
    }

    public Izdavac? UpdateIzdavac(Izdavac izdavac)
    {
        Izdavac? oldIzdavac = GetIzdavacById(izdavac.Id);

        if (oldIzdavac == null) return null;

        Autor? sef = ProveriSefaIzdavaca(izdavac.SefIzdavaca);

        oldIzdavac.Naziv = izdavac.Naziv;
        oldIzdavac.SefIzdavaca = sef!;
        oldIzdavac.SefIzdavacaId = sef?.Id;

        _storage.Save(_izdavaci);

        IzdavacSubject.NotifyObservers();

        return oldIzdavac;
    }


    public Izdavac? RemoveIzdavac(
        int id,
        IzdavacAutorDAO izdavacAutorDAO)
    {
        Izdavac? izdavac = GetIzdavacById(id);

        if (izdavac == null) return null;

        if (izdavac.Knjige.Count > 0)
        {
            throw new Exception(
                "Nije moguce obrisati izdavaca koji ima knjige.");
        }

        izdavacAutorDAO.RemoveVezeZaIzdavaca(id);

        izdavac.SefIzdavaca = null!;
        izdavac.SefIzdavacaId = null;

        _izdavaci.Remove(izdavac);

        _storage.Save(_izdavaci);

        IzdavacSubject.NotifyObservers();

        return izdavac;
    }


    public Izdavac? GetIzdavacById(int id)
    {
        return _izdavaci.Find(i => i.Id == id);
    }

    public List<Izdavac> GetAllIzdavaci()
    {
        return _izdavaci;
    }

    public void Save()
    {
        _storage.Save(_izdavaci);
    }
}
