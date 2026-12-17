
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Observer;

namespace SajamKnjiga.DAO;

public class PosetilacDAO
{
    private readonly List<Posetilac> _posetioci;
    private readonly Storage<Posetilac> _storage;
    private readonly AdresaDAO _adresaDAO;

    public Subject PosetilacSubject;

    public PosetilacDAO(AdresaDAO adresaDAO)
    {
        _adresaDAO = adresaDAO;

        _storage = new Storage<Posetilac>("posetioci.csv");
        _posetioci = _storage.Load();

        foreach (Posetilac posetilac in _posetioci)
        {
            posetilac.Adresa = _adresaDAO.GetAdresaById(
                posetilac.AdresaId)
                ?? throw new InvalidOperationException(
                    "Adresa posetioca nije pronadjena.");
        }

        PosetilacSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_posetioci.Count == 0) return 1;

        return _posetioci.Max(p => p.Id) + 1;
    }

    public Posetilac AddPosetilac(Posetilac posetilac)
    {
        if (posetilac == null)
        {
            throw new ArgumentNullException(nameof(posetilac));
        }

        if (_posetioci.Any(p =>
            p.BrojClanskeKarte == posetilac.BrojClanskeKarte))
        {
            throw new Exception(
                "Posetilac sa tim brojem clanske karte vec postoji.");
        }

        posetilac.Id = GenerateId();

        _adresaDAO.AddAdresa(posetilac.Adresa);
        posetilac.AdresaId = posetilac.Adresa.Id;

        _posetioci.Add(posetilac);
        _storage.Save(_posetioci);

        PosetilacSubject.NotifyObservers();

        return posetilac;
    }

    public Posetilac? UpdatePosetilac(Posetilac posetilac)
    {
        Posetilac? oldPosetilac = GetPosetilacById(posetilac.Id);

        if (oldPosetilac == null) return null;

        oldPosetilac.Ime = posetilac.Ime;
        oldPosetilac.Prezime = posetilac.Prezime;
        oldPosetilac.DatumRodjenja = posetilac.DatumRodjenja;
        oldPosetilac.KontaktTelefon = posetilac.KontaktTelefon;
        oldPosetilac.Email = posetilac.Email;
        oldPosetilac.TrenutnaGodinaClanstva =
            posetilac.TrenutnaGodinaClanstva;
        oldPosetilac.Status = posetilac.Status;
        oldPosetilac.ProsecnaOcenaRecenzija =
            posetilac.ProsecnaOcenaRecenzija;

        posetilac.Adresa.Id = oldPosetilac.AdresaId;

        oldPosetilac.Adresa = _adresaDAO.UpdateAdresa(
            posetilac.Adresa)
            ?? throw new InvalidOperationException(
                "Adresa posetioca nije pronadjena.");

        _storage.Save(_posetioci);

        PosetilacSubject.NotifyObservers();

        return oldPosetilac;
    }


    public Posetilac? RemovePosetilac(
        int id,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        Posetilac? posetilac = GetPosetilacById(id);

        if (posetilac == null) return null;

        if (posetilac.Kupovine.Count > 0)
        {
            throw new Exception(
                "Nije moguce obrisati posetioca koji ima kupovine.");
        }

        posetilacKnjigaDAO.RemoveVezeZaPosetioca(id);

        _posetioci.Remove(posetilac);
        _storage.Save(_posetioci);

        _adresaDAO.RemoveAdresa(posetilac.AdresaId);

        PosetilacSubject.NotifyObservers();

        return posetilac;
    }


    public Posetilac? GetPosetilacById(int id)
    {
        return _posetioci.Find(p => p.Id == id);
    }

    public List<Posetilac> GetAllPosetioci()
    {
        return _posetioci;
    }

    public void Save()
    {
        _storage.Save(_posetioci);
    }
}
