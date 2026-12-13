
using SajamKnjiga.DAO;
using System.Windows;
using System.IO;
using System;

namespace SajamKnjiga
{
    public partial class MainWindow : Window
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

        public MainWindow()
        {
            InitializeComponent();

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
        }
    }
}
