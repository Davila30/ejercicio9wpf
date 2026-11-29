using System.Windows;

namespace ejercicio9wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ContactButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Gracias por ponerte en contacto con nosotros.",
                "Información de contacto",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
