using AdornoHub.Views; // Ensure this using is present
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AdornoHub.ViewModels; // Ensure this using is present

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
            DataContext = new MainViewModel(); // Set the DataContext to MainViewModel
        }
    
        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            _isMenuOpen = !_isMenuOpen;
            MenuColumn.Width = new GridLength(_isMenuOpen ? 240 : 45);
            RotateTransform rotateTransform = new RotateTransform(_isMenuOpen ? 0 : 180);
            MenuIcon.RenderTransform = rotateTransform;
            Visibility visibility = _isMenuOpen ? Visibility.Visible : Visibility.Collapsed;
            MenuOptionsPanel.Visibility = visibility;
            
        }
        

    }
}