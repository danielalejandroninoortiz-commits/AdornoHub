using System.Windows.Controls;
using AdornoHub.ViewModels;

namespace AdornoHub.Views
{
    /// <summary>
    /// Lógica de interacción para HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        public HomeView()
        {
            InitializeComponent();
            DataContext = new TestViewModel();
        }
    }
}
