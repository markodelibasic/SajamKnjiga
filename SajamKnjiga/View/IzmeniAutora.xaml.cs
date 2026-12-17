using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.DTO;

namespace SajamKnjiga.View
{
    public partial class IzmeniAutora : Window
    {
        private readonly AutorController controller;

        public AutorDTO Autor { get; set; }

        private int brojGresaka = 0;

        public IzmeniAutora(
            AutorController controller,
            AutorDTO selectedAutor)
        {
            InitializeComponent();

            this.controller = controller;

            Autor = new AutorDTO(
                selectedAutor.ToAutor());

            Validation.AddErrorHandler(this, Validation_Error);

            Autor.PropertyChanged += Autor_PropertyChanged;

            DataContext = Autor;

            ProveriValidnost();
        }

        private void Autor_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void Validation_Error(
            object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
                brojGresaka++;
            else
                brojGresaka--;

            ProveriValidnost();
        }

        private bool ValidanTekst(string tekst)
        {
            return !string.IsNullOrWhiteSpace(tekst)
                && !tekst.Contains('|')
                && !tekst.Contains('\n')
                && !tekst.Contains('\r');
        }

        private void ProveriValidnost()
        {
            PotvrdiButton.IsEnabled =
                brojGresaka == 0 &&
                ValidanTekst(Autor.Ime) &&
                ValidanTekst(Autor.Prezime) &&
                ValidanTekst(Autor.Ulica) &&
                ValidanTekst(Autor.Broj) &&
                ValidanTekst(Autor.Grad) &&
                ValidanTekst(Autor.Drzava) &&
                ValidanTekst(Autor.Telefon) &&
                ValidanTekst(Autor.Email) &&
                MailAddress.TryCreate(Autor.Email, out _) &&
                ValidanTekst(Autor.BrojLicneKarte) &&
                Autor.DatumRodjenja > DateTime.MinValue &&
                Autor.DatumRodjenja <= DateTime.Today &&
                Autor.GodineIskustva >= 0;
        }

        private void Potvrdi_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                controller.Update(Autor.ToAutor());

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}