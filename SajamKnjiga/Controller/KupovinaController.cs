using System.Collections.Generic;
using SajamKnjiga.DAO;
using SajamKnjiga.Models;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class KupovinaController
{
    private readonly KupovinaDAO _kupovinaDAO;

    public KupovinaController(KupovinaDAO kupovinaDAO)
    {
        _kupovinaDAO = kupovinaDAO;
    }

    public List<Kupovina> GetAllKupovine()
    {
        return _kupovinaDAO.GetAllKupovine();
    }

    public Kupovina? GetKupovinaById(int id)
    {
        return _kupovinaDAO.GetKupovinaById(id);
    }

    public void Add(Kupovina kupovina)
    {
        _kupovinaDAO.AddKupovina(kupovina);
    }

    public void Update(Kupovina kupovina)
    {
        _kupovinaDAO.UpdateKupovina(kupovina);
    }

    public void Delete(int id)
    {
        _kupovinaDAO.RemoveKupovina(id);
    }

    public void Subscribe(IObserver observer)
    {
        _kupovinaDAO.KupovinaSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _kupovinaDAO.KupovinaSubject.Unsubscribe(observer);
    }
}