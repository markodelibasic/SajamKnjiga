
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using SajamKnjiga.Observer;

namespace SajamKnjiga.DAO;

public class KupovinaDAO
{
    private readonly List<Kupovina> _kupovine;
    private readonly Storage<Kupovina> _storage;
    private readonly PosetilacDAO _posetilacDAO;
    private readonly KnjigaDAO _knjigaDAO;

    public Subject KupovinaSubject;

    private readonly PosetilacKnjigaDAO _posetilacKnjigaDAO;

    public KupovinaDAO(PosetilacDAO posetilacDAO,
                   KnjigaDAO knjigaDAO,
                   PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        _posetilacDAO = posetilacDAO;
        _knjigaDAO = knjigaDAO;
        _posetilacKnjigaDAO = posetilacKnjigaDAO;

        _storage = new Storage<Kupovina>("kupovine.csv");
        _kupovine = _storage.Load();

        foreach (Kupovina kupovina in _kupovine)
        {
            kupovina.Posetilac = _posetilacDAO.GetPosetilacById(
                kupovina.PosetilacId)
                ?? throw new InvalidOperationException(
                    "Posetilac nije pronadjen.");

            kupovina.Knjiga = _knjigaDAO.GetKnjigaById(
                kupovina.KnjigaId)
                ?? throw new InvalidOperationException(
                    "Knjiga nije pronadjena.");

            kupovina.Posetilac.Kupovine.Add(kupovina);

            if (!kupovina.Knjiga.Kupili.Contains(
                kupovina.Posetilac))
            {
                kupovina.Knjiga.Kupili.Add(kupovina.Posetilac);
            }
        }

        KupovinaSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_kupovine.Count == 0) return 1;

        return _kupovine.Max(k => k.Id) + 1;
    }

    public Kupovina AddKupovina(Kupovina kupovina)
    {
        if (kupovina == null)
        {
            throw new ArgumentNullException(nameof(kupovina));
        }

        if (kupovina.Posetilac == null ||
            kupovina.Knjiga == null)
        {
            throw new Exception(
                "Kupovina mora imati posetioca i knjigu.");
        }

        if (kupovina.Ocena < 1 || kupovina.Ocena > 5)
        {
            throw new Exception(
                "Ocena mora biti od 1 do 5.");
        }

        kupovina.Posetilac = _posetilacDAO.GetPosetilacById(
            kupovina.Posetilac.Id)
            ?? throw new Exception("Posetilac nije pronadjen.");

        kupovina.Knjiga = _knjigaDAO.GetKnjigaById(
            kupovina.Knjiga.Id)
            ?? throw new Exception("Knjiga nije pronadjena.");

        kupovina.Id = GenerateId();

        kupovina.PosetilacId = kupovina.Posetilac.Id;
        kupovina.KnjigaId = kupovina.Knjiga.Id;

        _kupovine.Add(kupovina);

        kupovina.Posetilac.Kupovine.Add(kupovina);

        if (!kupovina.Knjiga.Kupili.Contains(
            kupovina.Posetilac))
        {
            kupovina.Knjiga.Kupili.Add(kupovina.Posetilac);
        }

        _storage.Save(_kupovine);

        _posetilacKnjigaDAO.RemoveVeza(
    kupovina.PosetilacId,
    kupovina.KnjigaId);

        KupovinaSubject.NotifyObservers();

        return kupovina;
    }

    public Kupovina? UpdateKupovina(Kupovina kupovina)
    {
        Kupovina? oldKupovina = GetKupovinaById(kupovina.Id);

        if (oldKupovina == null) return null;

        if (kupovina.Ocena < 1 || kupovina.Ocena > 5)
        {
            throw new Exception(
                "Ocena mora biti od 1 do 5.");
        }

        oldKupovina.Ocena = kupovina.Ocena;
        oldKupovina.Komentar = kupovina.Komentar;

        _storage.Save(_kupovine);

        KupovinaSubject.NotifyObservers();

        return oldKupovina;
    }

    public Kupovina? RemoveKupovina(int id)
    {
        Kupovina? kupovina = GetKupovinaById(id);

        if (kupovina == null) return null;

        _kupovine.Remove(kupovina);

        kupovina.Posetilac.Kupovine.Remove(kupovina);

        bool imaDrugihKupovina = _kupovine.Any(k =>
            k.PosetilacId == kupovina.PosetilacId &&
            k.KnjigaId == kupovina.KnjigaId);

        if (!imaDrugihKupovina)
        {
            kupovina.Knjiga.Kupili.Remove(
                kupovina.Posetilac);
        }

        _storage.Save(_kupovine);

        KupovinaSubject.NotifyObservers();

        return kupovina;
    }

    public Kupovina? GetKupovinaById(int id)
    {
        return _kupovine.Find(k => k.Id == id);
    }

    public List<Kupovina> GetAllKupovine()
    {
        return _kupovine;
    }

    public void Save()
    {
        _storage.Save(_kupovine);
    }
}
