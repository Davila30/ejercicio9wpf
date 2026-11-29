using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ejercicio9wpf
{
    public sealed class CodeOnlyExerciseControl : UserControl
    {
        public CodeOnlyExerciseControl()
        {
            var buttonText = new TextBlock();
            buttonText.Inlines.Add(new Run("Texto verde ") { Foreground = Brushes.Green });
            buttonText.Inlines.Add(new Run("y azul ") { Foreground = Brushes.Blue });
            buttonText.Inlines.Add(new Run("sin formato"));

            var button = new Button
            {
                Content = buttonText,
                Padding = new Thickness(14, 8, 14, 8),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            button.Click += (_, _) => MessageBox.Show(
                "Este botón y su contenido se crearon completamente en C#.",
                "Ejercicio 2",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            var description = new TextBlock
            {
                Text = "Este ejemplo construye el contenedor, el texto con formato y el botón desde el archivo .cs, sin un Grid en XAML.",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 18)
            };

            var panel = new StackPanel { Margin = new Thickness(24) };
            panel.Children.Add(description);
            panel.Children.Add(button);

            Content = panel;
        }
    }
}
