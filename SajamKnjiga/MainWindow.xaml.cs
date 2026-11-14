using SajamKnjiga.Models;
using SajamKnjiga.Storage;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

using SajamKnjiga.Services;
using System.Linq;

namespace SajamKnjiga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<Autor> autori = new List<Autor>();
        private List<Izdavac> izdavaci = new List<Izdavac>();
        private List<Knjiga> knjige = new List<Knjiga>();
        private List<Posetilac> posetioci = new List<Posetilac>();
        private List<Kupovina> kupovine = new List<Kupovina>();
        public MainWindow()
        {
            InitializeComponent();

            PodaciStorage.UcitajSve(
                out autori,
                out izdavaci,
                out knjige,
                out posetioci,
                out kupovine);

        }


        protected override void OnClosed(EventArgs e)
        {
            PodaciStorage.SacuvajSve(
                autori,
                izdavaci,
                knjige,
                posetioci,
                kupovine);

            base.OnClosed(e);
        }






    }
}