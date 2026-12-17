using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.DTO;
using SajamKnjiga.Models;

namespace SajamKnjiga.View
{
    public partial class DodajPosetioca : Window
    {
        private readonly PosetilacController controller;

        public PosetilacDTO Posetilac { get; set; }

        private int brojGresaka = 0;

        public DodajPosetioca(PosetilacController controller)
        {
            InitializeComponent();

            this.controller = controller;

            Posetilac = new PosetilacDTO();

            Posetilac.DatumRodjenja = DateTime.Today;
            Posetilac.TrenutnaGodinaClanstva = 1;
            Posetilac.ProsecnaOcenaRecenzija = 0;
            Posetilac.Status = StatusPosetioca.R;

            StatusComboBox.ItemsSource =
                Enum.GetValues(typeof(StatusPosetioca));

            Validation.AddErrorHandler(this, Validation_Error);

            Posetilac.PropertyChanged += Posetilac_PropertyChanged;

            DataContext = Posetilac;

            ProveriValidnost();
        }

        private void Posetilac_PropertyChanged(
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
                ValidanTekst(Posetilac.Ime) &&
                ValidanTekst(Posetilac.Prezime) &&
                ValidanTekst(Posetilac.Ulica) &&
                ValidanTekst(Posetilac.Broj) &&
                ValidanTekst(Posetilac.Grad) &&
                ValidanTekst(Posetilac.Drzava) &&
                ValidanTekst(Posetilac.KontaktTelefon) &&
                ValidanTekst(Posetilac.Email) &&
                MailAddress.TryCreate(Posetilac.Email, out _) &&
                ValidanTekst(Posetilac.BrojClanskeKarte) &&
                Posetilac.DatumRodjenja > DateTime.MinValue &&
                Posetilac.DatumRodjenja <= DateTime.Today &&
                Posetilac.TrenutnaGodinaClanstva > 0 &&
                Posetilac.ProsecnaOcenaRecenzija >= 0 &&
                Posetilac.ProsecnaOcenaRecenzija <= 5;
        }

        private void Potvrdi_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                controller.Add(Posetilac.ToPosetilac());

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