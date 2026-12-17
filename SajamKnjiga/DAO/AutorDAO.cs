
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Observer;

namespace SajamKnjiga.DAO;



public class AutorDAO
{
    private readonly List<Autor> _autori;
    private readonly Storage<Autor> _storage;
    private readonly AdresaDAO _adresaDAO;

    public Subject AutorSubject;



    public AutorDAO(AdresaDAO adresaDAO)
    {

        _adresaDAO = adresaDAO;

        _storage = new Storage<Autor>("autori.csv");
        _autori = _storage.Load();

        foreach (Autor autor in _autori)
        {
            autor.Adresa = _adresaDAO.GetAdresaById(
                autor.AdresaId)
                ?? throw new InvalidOperationException(
                    "Adresa autora nije pronadjena.");
        }

        AutorSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_autori.Count == 0) return 1;

        return _autori.Max(a => a.Id) + 1;
    }

    public Autor AddAutor(Autor autor)
    {
        if (autor == null)
        {
            throw new ArgumentNullException(nameof(autor));
        }

        if (_autori.Any(a =>
            a.BrojLicneKarte == autor.BrojLicneKarte))
        {
            throw new Exception(
                "Autor sa tim brojem licne karte vec postoji.");
        }

        autor.Id = GenerateId();

        _adresaDAO.AddAdresa(autor.Adresa);
        autor.AdresaId = autor.Adresa.Id;

        _autori.Add(autor);
        _storage.Save(_autori);

        AutorSubject.NotifyObservers();

        return autor;
    }

    public Autor? UpdateAutor(Autor autor, IzdavacDAO izdavacDAO)
    {
        Autor? oldAutor = GetAutorById(autor.Id);

        if (oldAutor == null) return null;

        if (autor.GodineIskustva < 5 &&
    izdavacDAO.GetAllIzdavaci().Any(
        i => i.SefIzdavacaId == autor.Id))
        {
            throw new Exception(
                "Sef izdavaca mora imati najmanje 5 godina iskustva.");
        }

        oldAutor.Ime = autor.Ime;
        oldAutor.Prezime = autor.Prezime;
        oldAutor.DatumRodjenja = autor.DatumRodjenja;
        oldAutor.Telefon = autor.Telefon;
        oldAutor.Email = autor.Email;
        oldAutor.GodineIskustva = autor.GodineIskustva;

        autor.Adresa.Id = oldAutor.AdresaId;

        oldAutor.Adresa = _adresaDAO.UpdateAdresa(
            autor.Adresa)
            ?? throw new InvalidOperationException(
                "Adresa autora nije pronadjena.");

        _storage.Save(_autori);

        AutorSubject.NotifyObservers();

        return oldAutor;
    }


    public Autor? RemoveAutor(
        int id,
        IzdavacDAO izdavacDAO,
        IzdavacAutorDAO izdavacAutorDAO)
    {
        Autor? autor = GetAutorById(id);

        if (autor == null) return null;

        if (autor.Knjige.Count > 0)
        {
            throw new Exception(
                "Nije moguce obrisati autora koji ima knjige.");
        }

        if (izdavacDAO.GetAllIzdavaci().Any(
            i => i.SefIzdavacaId == id))
        {
            throw new Exception(
                "Nije moguce obrisati autora koji je sef izdavaca.");
        }

        izdavacAutorDAO.RemoveVezeZaAutora(id);

        _autori.Remove(autor);
        _storage.Save(_autori);

        _adresaDAO.RemoveAdresa(autor.AdresaId);

        AutorSubject.NotifyObservers();

        return autor;
    }


    public Autor? GetAutorById(int id)
    {
        return _autori.Find(a => a.Id == id);
    }

    public List<Autor> GetAllAutori()
    {
        return _autori;
    }

    public void Save()
    {
        _storage.Save(_autori);
    }
}



