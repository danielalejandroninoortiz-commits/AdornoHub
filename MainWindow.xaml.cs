using AdornoHub.ViewModels;
using System.Windows;
using System.Windows.Media;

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
            // Los botones del menú leen este Tag para ocultar el texto y achicar sus márgenes
            MenuDock.Tag = _isMenuOpen;
            // Plegado: 56 = el botón de 32 más 12 de margen a cada lado
            MenuColumn.Width = new GridLength(_isMenuOpen ? 220 : 56);
            RotateTransform rotateTransform = new RotateTransform(_isMenuOpen ? 0 : 180);
            MenuIcon.RenderTransform = rotateTransform;
            Visibility visibility = _isMenuOpen ? Visibility.Visible : Visibility.Collapsed;
            AppTitle.Visibility = visibility;
        }
    }
}