using AdornoHub.Commands;
using System.Windows.Input;

namespace AdornoHub.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        private readonly AssistantViewModel _assistantViewModel;
        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                if (_currentViewModel != value)
                {
                    _currentViewModel = value;
                    OnPropertyChanged(nameof(CurrentViewModel));
                }
            }
        }

        public ICommand NavigateCommand { get; }
        public MainViewModel()
        {
            _assistantViewModel = new AssistantViewModel();
            _currentViewModel = new TestViewModel();
            NavigateCommand = new RelayCommand(Navigate);
        }
        private void Navigate(object? parameter)
        {
            if (parameter is string viewModelName)
            {
                switch (viewModelName)
                {
                    case "Home":
                        CurrentViewModel = new TestViewModel();
                        break;
                    case "Assistant":
                        CurrentViewModel = _assistantViewModel;
                        break;
                    case "Settings":
                        CurrentViewModel = new SettingsViewModel();
                        break;
                    case "About":
                        CurrentViewModel = new AboutViewModel();
                        break;
                    case "Projects":
                        CurrentViewModel = new ProjectsViewModel();
                        break;
                    default:
                        throw new ArgumentException($"ViewModel no encontrado: {viewModelName}");
                }
            }
        }
    }
}
