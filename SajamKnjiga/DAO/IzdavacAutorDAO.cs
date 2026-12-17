
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;

namespace SajamKnjiga.DAO;

public class IzdavacAutorDAO
{
    private readonly List<IzdavacAutor> _veze;
    private readonly Storage<IzdavacAutor> _storage;
    private readonly IzdavacDAO _izdavacDAO;
    private readonly AutorDAO _autorDAO;

    public IzdavacAutorDAO(IzdavacDAO izdavacDAO,
                           AutorDAO autorDAO)
    {
        _izdavacDAO = izdavacDAO;
        _autorDAO = autorDAO;

        _storage = new Storage<IzdavacAutor>("izdavac_autori.csv");
        _veze = _storage.Load();

        foreach (IzdavacAutor veza in _veze)
        {
            Izdavac izdavac = _izdavacDAO.GetIzdavacById(
                veza.IzdavacId)
                ?? throw new Exception("Izdavac nije pronadjen.");

            Autor autor = _autorDAO.GetAutorById(veza.AutorId)
                ?? throw new Exception("Autor nije pronadjen.");

            if (!izdavac.Autori.Contains(autor))
                izdavac.Autori.Add(autor);
        }
    }

    public void AddVeza(int izdavacId, int autorId)
    {
        Izdavac izdavac = _izdavacDAO.GetIzdavacById(izdavacId)
            ?? throw new Exception("Izdavac nije pronadjen.");

        Autor autor = _autorDAO.GetAutorById(autorId)
            ?? throw new Exception("Autor nije pronadjen.");

        if (_veze.Any(v =>
            v.IzdavacId == izdavacId &&
            v.AutorId == autorId))
        {
            throw new Exception("Veza vec postoji.");
        }

        IzdavacAutor veza =
            new IzdavacAutor(izdavacId, autorId);

        _veze.Add(veza);

        if (!izdavac.Autori.Contains(autor))
            izdavac.Autori.Add(autor);

        _storage.Save(_veze);
    }

    public void RemoveVeza(int izdavacId, int autorId)
    {
        IzdavacAutor? veza = _veze.Find(v =>
            v.IzdavacId == izdavacId &&
            v.AutorId == autorId);

        if (veza == null) return;

        Izdavac izdavac = _izdavacDAO.GetIzdavacById(izdavacId)
            ?? throw new Exception("Izdavac nije pronadjen.");

        Autor autor = _autorDAO.GetAutorById(autorId)
            ?? throw new Exception("Autor nije pronadjen.");

        izdavac.Autori.Remove(autor);

        _veze.Remove(veza);
        _storage.Save(_veze);
    }

    public void RemoveVezeZaIzdavaca(int izdavacId)
    {
        List<IzdavacAutor> veze = _veze
            .Where(v => v.IzdavacId == izdavacId)
            .ToList();

        foreach (IzdavacAutor veza in veze)
        {
            RemoveVeza(veza.IzdavacId, veza.AutorId);
        }
    }

    public void RemoveVezeZaAutora(int autorId)
    {
        List<IzdavacAutor> veze = _veze
            .Where(v => v.AutorId == autorId)
            .ToList();

        foreach (IzdavacAutor veza in veze)
        {
            RemoveVeza(veza.IzdavacId, veza.AutorId);
        }
    }

    public List<IzdavacAutor> GetAllVeze()
    {
        return _veze;
    }

    public void Save()
    {
        _storage.Save(_veze);
    }
}
