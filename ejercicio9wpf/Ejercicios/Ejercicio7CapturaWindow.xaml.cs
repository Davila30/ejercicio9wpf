using System;
using System.Windows;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio7CapturaWindow : Window
    {
        public Ejercicio7CapturaWindow()
        {
            InitializeComponent();
        }

        private void ThrowAndCatchException_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] values = [0];
                values[values.Length] = 1;
            }
            catch (IndexOutOfRangeException exception)
            {
                MessageBox.Show(
                    $"Se capturó la excepción {exception.GetType().Name}: {exception.Message}",
                    "Ejercicio 7 - Excepción capturada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
