
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;

namespace SajamKnjiga.DAO;

public class PosetilacKnjigaDAO
{
    private readonly List<PosetilacKnjiga> _veze;
    private readonly Storage<PosetilacKnjiga> _storage;
    private readonly PosetilacDAO _posetilacDAO;
    private readonly KnjigaDAO _knjigaDAO;

    public PosetilacKnjigaDAO(PosetilacDAO posetilacDAO,
                              KnjigaDAO knjigaDAO)
    {
        _posetilacDAO = posetilacDAO;
        _knjigaDAO = knjigaDAO;

        _storage = new Storage<PosetilacKnjiga>("lista_zelja.csv");
        _veze = _storage.Load();

        foreach (PosetilacKnjiga veza in _veze)
        {
            Posetilac posetilac = _posetilacDAO.GetPosetilacById(
                veza.PosetilacId)
                ?? throw new Exception("Posetilac nije pronadjen.");

            Knjiga knjiga = _knjigaDAO.GetKnjigaById(
                veza.KnjigaId)
                ?? throw new Exception("Knjiga nije pronadjena.");

            if (!posetilac.ListaZelja.Contains(knjiga))
                posetilac.ListaZelja.Add(knjiga);

            if (!knjiga.ListaZelja.Contains(posetilac))
                knjiga.ListaZelja.Add(posetilac);
        }
    }

    public void AddVeza(int posetilacId, int knjigaId)
    {
        Posetilac posetilac = _posetilacDAO.GetPosetilacById(
            posetilacId)
            ?? throw new Exception("Posetilac nije pronadjen.");

        Knjiga knjiga = _knjigaDAO.GetKnjigaById(knjigaId)
            ?? throw new Exception("Knjiga nije pronadjena.");

        if (posetilac.Kupovine.Any(k => k.KnjigaId == knjigaId))
        {
            throw new Exception("Posetilac je vec kupio ovu knjigu.");
        }

        if (_veze.Any(v =>
            v.PosetilacId == posetilacId &&
            v.KnjigaId == knjigaId))
        {
            throw new Exception("Knjiga je vec na listi zelja.");
        }

        PosetilacKnjiga veza =
            new PosetilacKnjiga(posetilacId, knjigaId);

        _veze.Add(veza);

        if (!posetilac.ListaZelja.Contains(knjiga))
            posetilac.ListaZelja.Add(knjiga);

        if (!knjiga.ListaZelja.Contains(posetilac))
            knjiga.ListaZelja.Add(posetilac);

        _storage.Save(_veze);
    }

    public void RemoveVeza(int posetilacId, int knjigaId)
    {
        PosetilacKnjiga? veza = _veze.Find(v =>
            v.PosetilacId == posetilacId &&
            v.KnjigaId == knjigaId);

        if (veza == null) return;

        Posetilac posetilac = _posetilacDAO.GetPosetilacById(
            posetilacId)
            ?? throw new Exception("Posetilac nije pronadjen.");

        Knjiga knjiga = _knjigaDAO.GetKnjigaById(knjigaId)
            ?? throw new Exception("Knjiga nije pronadjena.");

        posetilac.ListaZelja.Remove(knjiga);
        knjiga.ListaZelja.Remove(posetilac);

        _veze.Remove(veza);
        _storage.Save(_veze);
    }

    public void RemoveVezeZaKnjigu(int knjigaId)
    {
        List<PosetilacKnjiga> veze = _veze
            .Where(v => v.KnjigaId == knjigaId)
            .ToList();

        foreach (PosetilacKnjiga veza in veze)
        {
            RemoveVeza(veza.PosetilacId, veza.KnjigaId);
        }
    }

    public void RemoveVezeZaPosetioca(int posetilacId)
    {
        List<PosetilacKnjiga> veze = _veze
            .Where(v => v.PosetilacId == posetilacId)
            .ToList();

        foreach (PosetilacKnjiga veza in veze)
        {
            RemoveVeza(veza.PosetilacId, veza.KnjigaId);
        }
    }

    public List<PosetilacKnjiga> GetAllVeze()
    {
        return _veze;
    }

    public void Save()
    {
        _storage.Save(_veze);
    }
}
