using System.ComponentModel;
using SajamKnjiga.Models;

namespace SajamKnjiga.DTO;

public class KnjigaDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string isbn = "";
    public string ISBN
    {
        get { return isbn; }
        set
        {
            if (value != isbn)
            {
                isbn = value;
                OnPropertyChanged("ISBN");
            }
        }
    }

    private string naziv = "";
    public string Naziv
    {
        get { return naziv; }
        set
        {
            if (value != naziv)
            {
                naziv = value;
                OnPropertyChanged("Naziv");
            }
        }
    }

    private string zanr = "";
    public string Zanr
    {
        get { return zanr; }
        set
        {
            if (value != zanr)
            {
                zanr = value;
                OnPropertyChanged("Zanr");
            }
        }
    }

    private int godinaIzdanja;
    public int GodinaIzdanja
    {
        get { return godinaIzdanja; }
        set
        {
            if (value != godinaIzdanja)
            {
                godinaIzdanja = value;
                OnPropertyChanged("GodinaIzdanja");
            }
        }
    }

    private decimal cena;
    public decimal Cena
    {
        get { return cena; }
        set
        {
            if (value != cena)
            {
                cena = value;
                OnPropertyChanged("Cena");
            }
        }
    }

    private int brojStrana;
    public int BrojStrana
    {
        get { return brojStrana; }
        set
        {
            if (value != brojStrana)
            {
                brojStrana = value;
                OnPropertyChanged("BrojStrana");
            }
        }
    }

    private Izdavac? izdavac;
    public Izdavac? Izdavac
    {
        get { return izdavac; }
        set
        {
            if (value != izdavac)
            {
                izdavac = value;
                OnPropertyChanged("Izdavac");
                OnPropertyChanged("NazivIzdavaca");
            }
        }
    }

    public string NazivIzdavaca
    {
        get { return Izdavac?.Naziv ?? ""; }
    }

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        isbn = knjiga.ISBN;
        naziv = knjiga.Naziv;
        zanr = knjiga.Zanr;
        godinaIzdanja = knjiga.GodinaIzdanja;
        cena = knjiga.Cena;
        brojStrana = knjiga.BrojStrana;
        izdavac = knjiga.Izdavac;
    }

    public Knjiga ToKnjiga()
    {
        return new Knjiga
        {
            Id = Id,
            ISBN = ISBN,
            Naziv = Naziv,
            Zanr = Zanr,
            GodinaIzdanja = GodinaIzdanja,
            Cena = Cena,
            BrojStrana = BrojStrana,
            Izdavac = Izdavac!,
            IzdavacId = Izdavac?.Id ?? 0
        };
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(
                this, new PropertyChangedEventArgs(name));
        }
    }
}