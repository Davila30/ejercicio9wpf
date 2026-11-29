using System.Windows;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio9Window : Window
    {
        public Ejercicio9Window()
        {
            InitializeComponent();
        }

        private void ContactButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Gracias por ponerte en contacto con nosotros. Te responderemos lo antes posible.",
                "Información de contacto",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
