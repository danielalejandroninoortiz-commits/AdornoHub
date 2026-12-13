using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.CompilerServices;
using System.ComponentModel;
namespace AdornoHub.Views
{
    /// <summary>
    /// Lógica de interacción para AsistenteView.xaml
    /// </summary>
    public partial class AsistenteView : UserControl
    {
        public AsistenteView()
        {
            InitializeComponent();
        }
        private void EntradaUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                bool shiftPressed = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
                if (!shiftPressed)
                {
                    EnviarButton_Click(sender, e);
                    e.Handled = true; // Evita que se agregue una nueva línea
                }

            }

        }
        private void AgregarMensaje(string mensaje, Brush color)
        {
            TextBlock nuevoMensaje = new TextBlock
            {
                Text = mensaje,
                Foreground = color,
                FontSize = 14,
                Margin = new Thickness(10),
                TextWrapping = TextWrapping.Wrap
            };
            HistorialMensajes.Children.Add(nuevoMensaje);
            Scroller.ScrollToEnd();
            EntradaUsuario.Focus();
        }
        private void EnviarButton_Click(object sender, RoutedEventArgs e)
        {
            string userInput = EntradaUsuario.Text.Trim();

            if (!string.IsNullOrWhiteSpace(userInput))
            {
                // Crear TextBlock para mostrar el mensaje del usuario
                AgregarMensaje($"Usuario: {userInput}", Brushes.Cyan);
                

                // Aquí puedes agregar la lógica del asistente para generar una respuesta
                AgregarMensaje($"Asistente: He recibido tu mensaje: {userInput}", Brushes.LightGreen);

                // Limpiar el TextBox después de enviar
                EntradaUsuario.Clear();
            }
            else
            {
                // Mostrar mensaje de error si el texto está vacío
                AgregarMensaje("Por favor, ingresa un mensaje antes de enviar.", Brushes.Red);
            }
        }
    }
}
