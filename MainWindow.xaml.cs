using System.Text;
using System.Windows;
using AdornoHub.Views; // Ensure this using is present
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace AdornoHub
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool ColumnaAbierta = false;
        public MainWindow()
        {
            InitializeComponent();
            
        }
        private void Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                switch (button.Name)
                {
                    case "BotonInicio":
                        ContenidoPrincipal.Content = new InicioView();
                        break;
                    case "BotonConfiguracion":
                        ContenidoPrincipal.Content = new ConfiguracionView();
                        break;
                    case "BotonAcercaDe":
                        ContenidoPrincipal.Content = new AcercaDeView();
                        break;
                    case "BotonAsistente":
                        ContenidoPrincipal.Content = _assistantView;
                        break;
                    default:
                        ContenidoPrincipal.Content = null;
                        break;
                }
                string buttonText = button.Content?.ToString() ?? "Desconocido";
            }
        }
        private readonly AsistenteView _assistantView = new AsistenteView();
        private void AlternarMenu(object sender, RoutedEventArgs e)
        {
           if (ColumnaAbierta)
            {
                ColumnaOpciones.Width = new GridLength(45);
                RotateTransform rotateTransform = new RotateTransform(180);
                IconoMenu.RenderTransform = rotateTransform;
                StackPanelOpciones.Visibility = Visibility.Collapsed;
            }
            else
            {
                ColumnaOpciones.Width = new GridLength(240);
                StackPanelOpciones.Visibility = Visibility.Visible;
                RotateTransform rotateTransform = new RotateTransform(0);
                IconoMenu.RenderTransform = rotateTransform;
            }
            ColumnaAbierta = !ColumnaAbierta;
        }
        
    }
}