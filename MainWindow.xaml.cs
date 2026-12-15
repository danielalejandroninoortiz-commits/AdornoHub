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
        private bool _isMenuOpen = true;
       
       

        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new HomeView();
           

        }
        private void Navigate_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                switch (button.Name)
                {
                    case "HomeButton":
                        MainContent.Content = new HomeView();
                        break;
                    case "SettingsButton":
                        MainContent.Content = new SettingsView();
                        break;
                    case "AboutButton":
                        MainContent.Content = new AboutView();
                        break;
                    case "AssistantButton":
                        MainContent.Content = _assistantView;
                        break;
                    default:
                        MainContent.Content = null;
                        break;
                }
            }
        }
        private readonly AssistantView _assistantView = new AssistantView();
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