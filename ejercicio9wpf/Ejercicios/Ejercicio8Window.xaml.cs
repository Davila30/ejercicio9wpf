using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio8Window : Window
    {
        public Ejercicio8Window()
        {
            InitializeComponent();
        }

        private void OpenWebLink(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
