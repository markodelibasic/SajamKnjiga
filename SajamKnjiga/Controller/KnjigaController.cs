using System.Collections.Generic;
using SajamKnjiga.DAO;
using SajamKnjiga.Models;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class KnjigaController
{
    private readonly KnjigaDAO _knjigaDAO;
    private readonly AutorKnjigaDAO _autorKnjigaDAO;
    private readonly PosetilacKnjigaDAO _posetilacKnjigaDAO;

    public KnjigaController(
        KnjigaDAO knjigaDAO,
        AutorKnjigaDAO autorKnjigaDAO,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        _knjigaDAO = knjigaDAO;
        _autorKnjigaDAO = autorKnjigaDAO;
        _posetilacKnjigaDAO = posetilacKnjigaDAO;
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjigaDAO.GetAllKnjige();
    }

    public Knjiga? GetKnjigaById(int id)
    {
        return _knjigaDAO.GetKnjigaById(id);
    }

    public void Add(Knjiga knjiga)
    {
        _knjigaDAO.AddKnjiga(knjiga);
    }

    public void Update(Knjiga knjiga)
    {
        _knjigaDAO.UpdateKnjiga(knjiga);
    }

    public void Delete(int id)
    {
        _knjigaDAO.RemoveKnjiga(
            id, _autorKnjigaDAO, _posetilacKnjigaDAO);
    }

    public void Subscribe(IObserver observer)
    {
        _knjigaDAO.KnjigaSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _knjigaDAO.KnjigaSubject.Unsubscribe(observer);
    }
}