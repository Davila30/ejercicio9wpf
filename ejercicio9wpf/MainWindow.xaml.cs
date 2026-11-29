using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace ejercicio9wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CodeOnlyExerciseHost.Content = new CodeOnlyExerciseControl();
        }

        private void InnerButton_Click(object sender, RoutedEventArgs e)
        {
            BubbleResult.Text = "Button.Click se ha originado en el botón y ahora continúa propagándose hacia el StackPanel.";
            MessageBox.Show("Se ha ejecutado Button.Click en el botón.", "Ejercicio 3");
        }

        private void ParentStackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"El evento {e.RoutedEvent.Name} ha llegado al StackPanel contenedor.\n\nEn WPF, los eventos bubbling suben desde el control de origen hacia sus elementos padre.",
                "Ejercicio 3 - Evento bubbling",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OpenWebLink(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }

        private void OpenIconWindow_Click(object sender, RoutedEventArgs e)
        {
            new IconExerciseWindow { Owner = this }.ShowDialog();
        }

        private void ThrowAndCatchException_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] values = [1];
                _ = values[1];
            }
            catch (IndexOutOfRangeException exception)
            {
                MessageBox.Show(
                    $"Se capturó {exception.GetType().Name}: {exception.Message}",
                    "Excepción capturada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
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
