using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace AdornoHub.Views
{
    /// <summary>
    /// Lógica de interacción para AssistantView.xaml
    /// </summary>
    public partial class AssistantView : UserControl
    {
        public AssistantView()
        {
            InitializeComponent();
        }
        private void SendMessage()
        {
            string userInput = InputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                return;
            }

            // Crear TextBlock para mostrar el mensaje del usuario
            AddMessage($"Usuario: {userInput}", Brushes.Cyan);

            // Aquí puedes agregar la lógica del asistente para generar una respuesta
            AddMessage($"Asistente: He recibido tu mensaje: {userInput}", Brushes.LightGreen);

            // Limpiar el TextBox después de enviar
            InputTextBox.Clear();
        }

        private void InputTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                bool shiftPressed = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);
                if (!shiftPressed)
                {
                    SendMessage();
                    e.Handled = true; // Evita que se agregue una nueva línea
                }

            }

        }
        private void AddMessage(string message, Brush color)
        {
            TextBlock newMessage = new TextBlock
            {
                Text = message,
                Foreground = color,
                FontSize = 14,
                Margin = new Thickness(10),
                TextWrapping = TextWrapping.Wrap
            };
            MessageHistory.Children.Add(newMessage);
            Scroller.ScrollToEnd();
            InputTextBox.Focus();
        }
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }
    }
}
