
using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Models;
using SajamKnjiga.Storage;

namespace SajamKnjiga.DAO;

public class AutorKnjigaDAO
{
    private readonly List<AutorKnjiga> _veze;
    private readonly Storage<AutorKnjiga> _storage;
    private readonly AutorDAO _autorDAO;
    private readonly KnjigaDAO _knjigaDAO;

    public AutorKnjigaDAO(AutorDAO autorDAO,
                          KnjigaDAO knjigaDAO)
    {
        _autorDAO = autorDAO;
        _knjigaDAO = knjigaDAO;

        _storage = new Storage<AutorKnjiga>("autor_knjige.csv");
        _veze = _storage.Load();

        foreach (AutorKnjiga veza in _veze)
        {
            Autor autor = _autorDAO.GetAutorById(veza.AutorId)
                ?? throw new Exception("Autor nije pronadjen.");

            Knjiga knjiga = _knjigaDAO.GetKnjigaById(veza.KnjigaId)
                ?? throw new Exception("Knjiga nije pronadjena.");

            if (!autor.Knjige.Contains(knjiga))
                autor.Knjige.Add(knjiga);

            if (!knjiga.Autori.Contains(autor))
                knjiga.Autori.Add(autor);
        }
    }

    public void AddVeza(int autorId, int knjigaId)
    {
        Autor autor = _autorDAO.GetAutorById(autorId)
            ?? throw new Exception("Autor nije pronadjen.");

        Knjiga knjiga = _knjigaDAO.GetKnjigaById(knjigaId)
            ?? throw new Exception("Knjiga nije pronadjena.");

        if (_veze.Any(v =>
            v.AutorId == autorId &&
            v.KnjigaId == knjigaId))
        {
            throw new Exception("Veza vec postoji.");
        }

        AutorKnjiga veza = new AutorKnjiga(autorId, knjigaId);

        _veze.Add(veza);

        if (!autor.Knjige.Contains(knjiga))
            autor.Knjige.Add(knjiga);

        if (!knjiga.Autori.Contains(autor))
            knjiga.Autori.Add(autor);

        _storage.Save(_veze);
    }

    public void RemoveVeza(int autorId, int knjigaId)
    {
        AutorKnjiga? veza = _veze.Find(v =>
            v.AutorId == autorId &&
            v.KnjigaId == knjigaId);

        if (veza == null) return;

        Autor autor = _autorDAO.GetAutorById(autorId)
            ?? throw new Exception("Autor nije pronadjen.");

        Knjiga knjiga = _knjigaDAO.GetKnjigaById(knjigaId)
            ?? throw new Exception("Knjiga nije pronadjena.");

        autor.Knjige.Remove(knjiga);
        knjiga.Autori.Remove(autor);

        _veze.Remove(veza);
        _storage.Save(_veze);
    }

    public void RemoveVezeZaKnjigu(int knjigaId)
    {
        List<AutorKnjiga> veze = _veze
            .Where(v => v.KnjigaId == knjigaId)
            .ToList();

        foreach (AutorKnjiga veza in veze)
        {
            RemoveVeza(veza.AutorId, veza.KnjigaId);
        }
    }

    public List<AutorKnjiga> GetAllVeze()
    {
        return _veze;
    }

    public void Save()
    {
        _storage.Save(_veze);
    }
}
