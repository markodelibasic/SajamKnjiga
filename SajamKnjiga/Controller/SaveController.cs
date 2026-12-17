using SajamKnjiga.DAO;

namespace SajamKnjiga.Controller;

public class SaveController
{
    private readonly AdresaDAO adresaDAO;
    private readonly AutorDAO autorDAO;
    private readonly KnjigaDAO knjigaDAO;
    private readonly PosetilacDAO posetilacDAO;
    private readonly IzdavacDAO izdavacDAO;
    private readonly KupovinaDAO kupovinaDAO;
    private readonly AutorKnjigaDAO autorKnjigaDAO;
    private readonly IzdavacAutorDAO izdavacAutorDAO;
    private readonly PosetilacKnjigaDAO posetilacKnjigaDAO;

    public SaveController(
        AdresaDAO adresaDAO,
        AutorDAO autorDAO,
        KnjigaDAO knjigaDAO,
        PosetilacDAO posetilacDAO,
        IzdavacDAO izdavacDAO,
        KupovinaDAO kupovinaDAO,
        AutorKnjigaDAO autorKnjigaDAO,
        IzdavacAutorDAO izdavacAutorDAO,
        PosetilacKnjigaDAO posetilacKnjigaDAO)
    {
        this.adresaDAO = adresaDAO;
        this.autorDAO = autorDAO;
        this.knjigaDAO = knjigaDAO;
        this.posetilacDAO = posetilacDAO;
        this.izdavacDAO = izdavacDAO;
        this.kupovinaDAO = kupovinaDAO;
        this.autorKnjigaDAO = autorKnjigaDAO;
        this.izdavacAutorDAO = izdavacAutorDAO;
        this.posetilacKnjigaDAO = posetilacKnjigaDAO;
    }

    public void Save()
    {
        adresaDAO.Save();
        autorDAO.Save();
        izdavacDAO.Save();
        knjigaDAO.Save();
        posetilacDAO.Save();
        kupovinaDAO.Save();
        autorKnjigaDAO.Save();
        izdavacAutorDAO.Save();
        posetilacKnjigaDAO.Save();
    }
}