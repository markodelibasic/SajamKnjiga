using System.Windows;
using SajamKnjiga.Controller;

namespace SajamKnjiga.View
{
    public partial class Izdavaci : Window
    {
        public Izdavaci(IzdavacController controller)
        {
            InitializeComponent();

            IzdavaciDataGrid.ItemsSource =
                controller.GetAllIzdavaci();
        }

        private void Zatvori_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}