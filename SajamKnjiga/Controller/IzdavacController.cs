using System.Collections.Generic;
using SajamKnjiga.DAO;
using SajamKnjiga.Models;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class IzdavacController
{
    private readonly IzdavacDAO _izdavacDAO;
    private readonly IzdavacAutorDAO _izdavacAutorDAO;

    public IzdavacController(
        IzdavacDAO izdavacDAO,
        IzdavacAutorDAO izdavacAutorDAO)
    {
        _izdavacDAO = izdavacDAO;
        _izdavacAutorDAO = izdavacAutorDAO;
    }

    public List<Izdavac> GetAllIzdavaci()
    {
        return _izdavacDAO.GetAllIzdavaci();
    }

    public Izdavac? GetIzdavacById(int id)
    {
        return _izdavacDAO.GetIzdavacById(id);
    }

    public void Add(Izdavac izdavac)
    {
        _izdavacDAO.AddIzdavac(izdavac);
    }

    public void Update(Izdavac izdavac)
    {
        _izdavacDAO.UpdateIzdavac(izdavac);
    }

    public void Delete(int id)
    {
        _izdavacDAO.RemoveIzdavac(
            id, _izdavacAutorDAO);
    }

    public void Subscribe(IObserver observer)
    {
        _izdavacDAO.IzdavacSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _izdavacDAO.IzdavacSubject.Unsubscribe(observer);
    }
}