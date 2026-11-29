using System.Windows;
using ejercicio9wpf.Ejercicios;

namespace ejercicio9wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenEjercicio1_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio1Window());

        private void OpenEjercicio2_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio2Window());

        private void OpenEjercicio3_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio3Window());

        private void OpenEjercicio4_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio4Window());

        private void OpenEjercicio5_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio5Window());

        private void OpenEjercicio6_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio6Window());

        private void OpenEjercicio7_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio7Window());

        private void OpenEjercicio7Captura_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio7CapturaWindow());

        private void OpenEjercicio8_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio8Window());

        private void OpenEjercicio9_Click(object sender, RoutedEventArgs e) => OpenWindow(new Ejercicio9Window());

        private void OpenWindow(Window window)
        {
            window.Owner = this;
            window.ShowDialog();
        }
    }
}
