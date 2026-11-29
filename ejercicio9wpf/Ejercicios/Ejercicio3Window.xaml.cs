using System.Windows;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio3Window : Window
    {
        public Ejercicio3Window()
        {
            InitializeComponent();
        }

        private void InnerButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Se ha ejecutado el evento Click del botón.", "Ejercicio 3");
        }

        private void ParentStackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"El evento {e.RoutedEvent.Name} ha llegado al StackPanel. El bubbling propaga el evento desde el control de origen hacia sus elementos padre.",
                "Ejercicio 3 - Bubbling",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
