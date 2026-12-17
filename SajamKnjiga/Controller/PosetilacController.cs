using System.Collections.Generic;
using SajamKnjiga.DAO;
using SajamKnjiga.Models;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class PosetilacController
{
    private readonly PosetilacDAO _posetilacDAO;
    private readonly PosetilacKnjigaDAO _posetilacKnjigaDAO;

    public PosetilacController(
        PosetilacDAO posetilacDAO,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        _posetilacDAO = posetilacDAO;
        _posetilacKnjigaDAO = posetilacKnjigaDAO;
    }

    public List<Posetilac> GetAllPosetioci()
    {
        return _posetilacDAO.GetAllPosetioci();
    }

    public Posetilac? GetPosetilacById(int id)
    {
        return _posetilacDAO.GetPosetilacById(id);
    }

    public void Add(Posetilac posetilac)
    {
        _posetilacDAO.AddPosetilac(posetilac);
    }

    public void Update(Posetilac posetilac)
    {
        _posetilacDAO.UpdatePosetilac(posetilac);
    }

    public void Delete(int id)
    {
        _posetilacDAO.RemovePosetilac(
            id, _posetilacKnjigaDAO);
    }

    public void Subscribe(IObserver observer)
    {
        _posetilacDAO.PosetilacSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _posetilacDAO.PosetilacSubject.Unsubscribe(observer);
    }
}