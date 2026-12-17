
using SajamKnjiga.DAO;
using System.Windows;
using System.IO;
using System;
using System.Windows.Threading;
using SajamKnjiga.Controller;
using SajamKnjiga.DTO;
using SajamKnjiga.Observer;
using System.Collections.ObjectModel;
using SajamKnjiga.View;
using System.Windows.Data;

namespace SajamKnjiga
{
    public partial class MainWindow : Window, IObserver
    {


        private readonly AdresaDAO adresaDAO;
        private readonly AutorDAO autorDAO;
        private readonly IzdavacDAO izdavacDAO;
        private readonly KnjigaDAO knjigaDAO;
        private readonly PosetilacDAO posetilacDAO;
        private readonly KupovinaDAO kupovinaDAO;

        private readonly AutorKnjigaDAO autorKnjigaDAO;
        private readonly IzdavacAutorDAO izdavacAutorDAO;
        private readonly PosetilacKnjigaDAO posetilacKnjigaDAO;
        private readonly AutorController autorController;
        private readonly KnjigaController knjigaController;
        private readonly PosetilacController posetilacController;

        private readonly IzdavacController izdavacController;

        public ObservableCollection<AutorDTO> Autori { get; set; }
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }

        public AutorDTO? SelectedAutor { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }
        public PosetilacDTO? SelectedPosetilac { get; set; }

        private readonly DispatcherTimer timer;

        private readonly SaveController saveController;

        public MainWindow()
        {
                
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            Directory.SetCurrentDirectory(
                AppContext.BaseDirectory);

            adresaDAO = new AdresaDAO();

            autorDAO = new AutorDAO(adresaDAO);

            izdavacDAO = new IzdavacDAO(autorDAO);

            knjigaDAO = new KnjigaDAO(izdavacDAO);

            posetilacDAO = new PosetilacDAO(adresaDAO);

            autorKnjigaDAO =
                new AutorKnjigaDAO(autorDAO, knjigaDAO);

            izdavacAutorDAO =
                new IzdavacAutorDAO(izdavacDAO, autorDAO);

            posetilacKnjigaDAO =
                new PosetilacKnjigaDAO(posetilacDAO, knjigaDAO);

            kupovinaDAO =
                new KupovinaDAO(posetilacDAO, knjigaDAO,
                    posetilacKnjigaDAO);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            UpdateDateTime();

            timer.Start();

            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();
            Posetioci = new ObservableCollection<PosetilacDTO>();

            autorController = new AutorController(
                autorDAO, izdavacDAO, izdavacAutorDAO);

            knjigaController = new KnjigaController(
                knjigaDAO, autorKnjigaDAO, posetilacKnjigaDAO);

            posetilacController = new PosetilacController(
                posetilacDAO, posetilacKnjigaDAO);

            izdavacController = new IzdavacController(
                izdavacDAO, izdavacAutorDAO);

            saveController = new SaveController(
            adresaDAO,
            autorDAO,
            knjigaDAO,
            posetilacDAO,
            izdavacDAO,
            kupovinaDAO,
            autorKnjigaDAO,
            izdavacAutorDAO,
            posetilacKnjigaDAO);

            DataContext = this;

            autorController.Subscribe(this);
            knjigaController.Subscribe(this);
            posetilacController.Subscribe(this);

            Update();
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy.");
            TimeTextBlock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        public void Update()
        {
            Autori.Clear();

            foreach (var autor in autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Knjige.Clear();

            foreach (var knjiga in knjigaController.GetAllKnjige())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }

            Posetioci.Clear();

            foreach (var posetilac in posetilacController.GetAllPosetioci())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }

        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                DodajPosetioca prozor =
                    new DodajPosetioca(posetilacController);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                DodajAutora prozor =
                    new DodajAutora(autorController);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                DodajKnjigu prozor =
                    new DodajKnjigu(
                        knjigaController, izdavacController);

                prozor.Owner = this;
                prozor.ShowDialog();
            }


        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show(
                        "Morate izabrati posetioca.",
                        "Obaveštenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                IzmeniPosetioca prozor =
                    new IzmeniPosetioca(
                        posetilacController, SelectedPosetilac);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show(
                        "Morate izabrati autora.",
                        "Obaveštenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                IzmeniAutora prozor =
                    new IzmeniAutora(
                        autorController, SelectedAutor);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show(
                        "Morate izabrati knjigu.",
                        "Obaveštenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                IzmeniKnjigu prozor =
                    new IzmeniKnjigu(
                        knjigaController,
                        izdavacController,
                        SelectedKnjiga);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainTabControl.SelectedIndex == 0)
                {
                    if (SelectedPosetilac == null)
                    {
                        MessageBox.Show("Morate izabrati posetioca.");
                        return;
                    }

                    MessageBoxResult rezultat = MessageBox.Show(
                        this,
                        "Da li ste sigurni da želite da obrišete posetioca?",
                        "Brisanje posetioca",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question,
                        MessageBoxResult.No);

                    if (rezultat == MessageBoxResult.Yes)
                    {
                        posetilacController.Delete(SelectedPosetilac.Id);
                    }
                }
                else if (MainTabControl.SelectedIndex == 1)
                {
                    if (SelectedAutor == null)
                    {
                        MessageBox.Show("Morate izabrati autora.");
                        return;
                    }

                    MessageBoxResult rezultat = MessageBox.Show(
                        this,
                        "Da li ste sigurni da želite da obrišete autora?",
                        "Brisanje autora",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question,
                        MessageBoxResult.No);

                    if (rezultat == MessageBoxResult.Yes)
                    {
                        autorController.Delete(SelectedAutor.Id);
                    }
                }
                else if (MainTabControl.SelectedIndex == 2)
                {
                    if (SelectedKnjiga == null)
                    {
                        MessageBox.Show("Morate izabrati knjigu.");
                        return;
                    }

                    MessageBoxResult rezultat = MessageBox.Show(
                        this,
                        "Da li ste sigurni da želite da obrišete knjigu?",
                        "Brisanje knjige",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question,
                        MessageBoxResult.No);

                    if (rezultat == MessageBoxResult.Yes)
                    {
                        knjigaController.Delete(SelectedKnjiga.Id);
                    }
                }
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

        private void About_Click(object sender, RoutedEventArgs e)
        {
            About prozor = new About();

            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                saveController.Save();

                MessageBox.Show(
                    this,
                    "Svi podaci su uspešno sačuvani.",
                    "Čuvanje podataka",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Greška pri čuvanju",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenIzdavaci_Click(
    object sender, RoutedEventArgs e)
        {
            Izdavaci prozor = new Izdavaci(izdavacController);

            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private bool SadrziTekst(string? tekst, string kriterijum)
        {
            return tekst != null &&
                tekst.Contains(
                    kriterijum,
                    StringComparison.OrdinalIgnoreCase);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string kriterijum = SearchTextBox.Text.Trim();

            if (MainTabControl.SelectedIndex == 0)
            {
                var view = CollectionViewSource.GetDefaultView(Posetioci);

                view.Filter = obj =>
                {
                    PosetilacDTO posetilac = (PosetilacDTO)obj;

                    return SadrziTekst(posetilac.Ime, kriterijum) ||
                           SadrziTekst(posetilac.Prezime, kriterijum) ||
                           SadrziTekst(posetilac.BrojClanskeKarte, kriterijum);
                };
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                var view = CollectionViewSource.GetDefaultView(Autori);

                view.Filter = obj =>
                {
                    AutorDTO autor = (AutorDTO)obj;

                    return SadrziTekst(autor.Ime, kriterijum) ||
                           SadrziTekst(autor.Prezime, kriterijum) ||
                           SadrziTekst(autor.BrojLicneKarte, kriterijum);
                };
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                var view = CollectionViewSource.GetDefaultView(Knjige);

                view.Filter = obj =>
                {
                    KnjigaDTO knjiga = (KnjigaDTO)obj;

                    return SadrziTekst(knjiga.ISBN, kriterijum) ||
                           SadrziTekst(knjiga.Naziv, kriterijum) ||
                           SadrziTekst(knjiga.Zanr, kriterijum);
                };
            }
        }
    }


}
