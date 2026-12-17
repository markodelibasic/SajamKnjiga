using System.Collections.Generic;
using SajamKnjiga.DAO;
using SajamKnjiga.Models;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class AutorController
{
    private readonly AutorDAO _autorDAO;
    private readonly IzdavacDAO _izdavacDAO;
    private readonly IzdavacAutorDAO _izdavacAutorDAO;

    public AutorController(
        AutorDAO autorDAO,
        IzdavacDAO izdavacDAO,
        IzdavacAutorDAO izdavacAutorDAO)
    {
        _autorDAO = autorDAO;
        _izdavacDAO = izdavacDAO;
        _izdavacAutorDAO = izdavacAutorDAO;
    }

    public List<Autor> GetAllAutori()
    {
        return _autorDAO.GetAllAutori();
    }

    public Autor? GetAutorById(int id)
    {
        return _autorDAO.GetAutorById(id);
    }

    public void Add(Autor autor)
    {
        _autorDAO.AddAutor(autor);
    }

    public void Update(Autor autor)
    {
        _autorDAO.UpdateAutor(autor, _izdavacDAO);
    }

    public void Delete(int id)
    {
        _autorDAO.RemoveAutor(
            id, _izdavacDAO, _izdavacAutorDAO);
    }

    public void Subscribe(IObserver observer)
    {
        _autorDAO.AutorSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _autorDAO.AutorSubject.Unsubscribe(observer);
    }
}