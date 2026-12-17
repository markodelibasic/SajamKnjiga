using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.DTO;

namespace SajamKnjiga.View
{
    public partial class DodajKnjigu : Window
    {
        private readonly KnjigaController controller;

        public KnjigaDTO Knjiga { get; set; }

        private int brojGresaka = 0;

        public DodajKnjigu(
            KnjigaController controller,
            IzdavacController izdavacController)
        {
            InitializeComponent();

            this.controller = controller;

            Knjiga = new KnjigaDTO();

            Knjiga.GodinaIzdanja = DateTime.Today.Year;
            Knjiga.Cena = 0;
            Knjiga.BrojStrana = 1;

            IzdavaciComboBox.ItemsSource =
                izdavacController.GetAllIzdavaci();

            Validation.AddErrorHandler(this, Validation_Error);

            Knjiga.PropertyChanged += Knjiga_PropertyChanged;

            DataContext = Knjiga;

            ProveriValidnost();
        }

        private void Knjiga_PropertyChanged(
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
                ValidanTekst(Knjiga.ISBN) &&
                ValidanTekst(Knjiga.Naziv) &&
                ValidanTekst(Knjiga.Zanr) &&
                Knjiga.GodinaIzdanja > 0 &&
                Knjiga.GodinaIzdanja <= DateTime.Today.Year &&
                Knjiga.Cena >= 0 &&
                Knjiga.BrojStrana > 0 &&
                Knjiga.Izdavac != null;
        }

        private void Potvrdi_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                controller.Add(Knjiga.ToKnjiga());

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