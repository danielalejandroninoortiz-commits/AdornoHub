using AdornoHub.Views; // Ensure this using is present
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AdornoHub
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _columnaAbierta = true;
       
       

        public MainWindow()
        {
            InitializeComponent();
            ContenidoPrincipal.Content = new InicioView();
           

        }
        private void Navegar_Click(object sender, RoutedEventArgs e)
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
            }
        }
        private readonly AsistenteView _assistantView = new AsistenteView();
        private void AlternarMenu(object sender, RoutedEventArgs e)
        {
            _columnaAbierta = !_columnaAbierta;
            ColumnaOpciones.Width = new GridLength(_columnaAbierta ? 240 : 45);
            RotateTransform rotateTransform = new RotateTransform(_columnaAbierta ? 0 : 180);
            IconoMenu.RenderTransform = rotateTransform;
            Visibility visibility = _columnaAbierta ? Visibility.Visible : Visibility.Collapsed;
            StackPanelOpciones.Visibility = visibility;
            
        }
        

    }
}