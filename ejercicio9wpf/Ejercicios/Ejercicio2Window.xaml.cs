using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ejercicio9wpf.Ejercicios
{
    public partial class Ejercicio2Window : Window
    {
        public Ejercicio2Window()
        {
            InitializeComponent();

            var content = new Grid();
            var wrapPanel = new WrapPanel();
            wrapPanel.Children.Add(new TextBlock { Text = "Texto verde ", Foreground = Brushes.Green });
            wrapPanel.Children.Add(new TextBlock { Text = "texto azul ", Foreground = Brushes.Blue });
            wrapPanel.Children.Add(new TextBlock { Text = "texto sin formato" });

            var button = new Button
            {
                Content = wrapPanel,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(14, 10, 14, 10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            content.Children.Add(button);
            this.Content = content;
        }
    }
}
