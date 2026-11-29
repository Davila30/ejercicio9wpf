using System.Windows;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio7Window : Window
    {
        public Ejercicio7Window()
        {
            InitializeComponent();
        }

        private void ThrowException_Click(object sender, RoutedEventArgs e)
        {
            int[] values = [0];
            values[values.Length] = 1;
        }
    }
}
