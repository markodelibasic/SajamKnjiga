using System.Windows;

namespace SajamKnjiga.View
{
    public partial class About : Window
    {
        public About()
        {
            InitializeComponent();
        }

        private void Zatvori_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}