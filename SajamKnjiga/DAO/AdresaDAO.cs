
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;

namespace SajamKnjiga.DAO;

public class AdresaDAO
{
    private readonly List<Adresa> _adrese;
    private readonly Storage<Adresa> _storage;

    public AdresaDAO()
    {
        _storage = new Storage<Adresa>("adrese.csv");
        _adrese = _storage.Load();
    }

    private int GenerateId()
    {
        if (_adrese.Count == 0) return 1;

        return _adrese.Max(a => a.Id) + 1;
    }

    public Adresa AddAdresa(Adresa adresa)
    {
        adresa.Id = GenerateId();

        _adrese.Add(adresa);
        _storage.Save(_adrese);

        return adresa;
    }

    public Adresa? UpdateAdresa(Adresa adresa)
    {
        Adresa? oldAdresa = GetAdresaById(adresa.Id);

        if (oldAdresa == null) return null;

        oldAdresa.Ulica = adresa.Ulica;
        oldAdresa.Broj = adresa.Broj;
        oldAdresa.Grad = adresa.Grad;
        oldAdresa.Drzava = adresa.Drzava;

        _storage.Save(_adrese);

        return oldAdresa;
    }

    public Adresa? RemoveAdresa(int id)
    {
        Adresa? adresa = GetAdresaById(id);

        if (adresa == null) return null;

        _adrese.Remove(adresa);
        _storage.Save(_adrese);

        return adresa;
    }

    public Adresa? GetAdresaById(int id)
    {
        return _adrese.Find(a => a.Id == id);
    }

    public List<Adresa> GetAllAdrese()
    {
        return _adrese;
    }

    public void Save()
    {
        _storage.Save(_adrese);
    }
}
