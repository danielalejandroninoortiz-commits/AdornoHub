using System.Windows;
using System.Windows.Media;
using AdornoHub.ViewModels;

namespace AdornoHub
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isMenuOpen = true;
       
       

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    
        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            _isMenuOpen = !_isMenuOpen;
            // Plegado: 56 = el botón de 32 más 12 de margen a cada lado
            MenuColumn.Width = new GridLength(_isMenuOpen ? 220 : 56);
            RotateTransform rotateTransform = new RotateTransform(_isMenuOpen ? 0 : 180);
            MenuIcon.RenderTransform = rotateTransform;
            Visibility visibility = _isMenuOpen ? Visibility.Visible : Visibility.Collapsed;
            MenuOptionsPanel.Visibility = visibility;
            // Hasta que el menú plegado muestre solo íconos, también se ocultan el título y las opciones de abajo
            MenuBottomPanel.Visibility = visibility;
            AppTitle.Visibility = visibility;
            
        }
        

    }
}