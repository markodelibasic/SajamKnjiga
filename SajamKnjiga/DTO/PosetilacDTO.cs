using System;
using System.ComponentModel;
using SajamKnjiga.Models;

namespace SajamKnjiga.DTO;

public class PosetilacDTO : INotifyPropertyChanged
{
    public int Id { get; set; }
    public int AdresaId { get; set; }

    private string ime = "";
    public string Ime
    {
        get { return ime; }
        set
        {
            if (value != ime)
            {
                ime = value;
                OnPropertyChanged("Ime");
            }
        }
    }

    private string prezime = "";
    public string Prezime
    {
        get { return prezime; }
        set
        {
            if (value != prezime)
            {
                prezime = value;
                OnPropertyChanged("Prezime");
            }
        }
    }

    private DateTime datumRodjenja = DateTime.Today;
    public DateTime DatumRodjenja
    {
        get { return datumRodjenja; }
        set
        {
            if (value != datumRodjenja)
            {
                datumRodjenja = value;
                OnPropertyChanged("DatumRodjenja");
            }
        }
    }

    private string kontaktTelefon = "";
    public string KontaktTelefon
    {
        get { return kontaktTelefon; }
        set
        {
            if (value != kontaktTelefon)
            {
                kontaktTelefon = value;
                OnPropertyChanged("KontaktTelefon");
            }
        }
    }

    private string email = "";
    public string Email
    {
        get { return email; }
        set
        {
            if (value != email)
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }
    }

    private string brojClanskeKarte = "";
    public string BrojClanskeKarte
    {
        get { return brojClanskeKarte; }
        set
        {
            if (value != brojClanskeKarte)
            {
                brojClanskeKarte = value;
                OnPropertyChanged("BrojClanskeKarte");
            }
        }
    }

    private int trenutnaGodinaClanstva;
    public int TrenutnaGodinaClanstva
    {
        get { return trenutnaGodinaClanstva; }
        set
        {
            if (value != trenutnaGodinaClanstva)
            {
                trenutnaGodinaClanstva = value;
                OnPropertyChanged("TrenutnaGodinaClanstva");
            }
        }
    }

    private StatusPosetioca status = StatusPosetioca.R;
    public StatusPosetioca Status
    {
        get { return status; }
        set
        {
            if (value != status)
            {
                status = value;
                OnPropertyChanged("Status");
            }
        }
    }

    private double prosecnaOcenaRecenzija;
    public double ProsecnaOcenaRecenzija
    {
        get { return prosecnaOcenaRecenzija; }
        set
        {
            if (value != prosecnaOcenaRecenzija)
            {
                prosecnaOcenaRecenzija = value;
                OnPropertyChanged("ProsecnaOcenaRecenzija");
            }
        }
    }

    private string ulica = "";
    public string Ulica
    {
        get { return ulica; }
        set
        {
            if (value != ulica)
            {
                ulica = value;
                OnPropertyChanged("Ulica");
            }
        }
    }

    private string broj = "";
    public string Broj
    {
        get { return broj; }
        set
        {
            if (value != broj)
            {
                broj = value;
                OnPropertyChanged("Broj");
            }
        }
    }

    private string grad = "";
    public string Grad
    {
        get { return grad; }
        set
        {
            if (value != grad)
            {
                grad = value;
                OnPropertyChanged("Grad");
            }
        }
    }

    private string drzava = "";
    public string Drzava
    {
        get { return drzava; }
        set
        {
            if (value != drzava)
            {
                drzava = value;
                OnPropertyChanged("Drzava");
            }
        }
    }

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        AdresaId = posetilac.AdresaId;

        ime = posetilac.Ime;
        prezime = posetilac.Prezime;
        datumRodjenja = posetilac.DatumRodjenja;
        kontaktTelefon = posetilac.KontaktTelefon;
        email = posetilac.Email;
        brojClanskeKarte = posetilac.BrojClanskeKarte;
        trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
        status = posetilac.Status;
        prosecnaOcenaRecenzija = posetilac.ProsecnaOcenaRecenzija;

        ulica = posetilac.Adresa.Ulica;
        broj = posetilac.Adresa.Broj;
        grad = posetilac.Adresa.Grad;
        drzava = posetilac.Adresa.Drzava;
    }

    public Posetilac ToPosetilac()
    {
        return new Posetilac
        {
            Id = Id,
            Ime = Ime,
            Prezime = Prezime,
            DatumRodjenja = DatumRodjenja,
            KontaktTelefon = KontaktTelefon,
            Email = Email,
            BrojClanskeKarte = BrojClanskeKarte,
            TrenutnaGodinaClanstva = TrenutnaGodinaClanstva,
            Status = Status,
            ProsecnaOcenaRecenzija = ProsecnaOcenaRecenzija,
            AdresaId = AdresaId,

            Adresa = new Adresa
            {
                Id = AdresaId,
                Ulica = Ulica,
                Broj = Broj,
                Grad = Grad,
                Drzava = Drzava
            }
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
    public string Adresa => $"{Ulica} {Broj}, {Grad}, {Drzava}";
}