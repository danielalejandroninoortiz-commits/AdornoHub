using System.Windows.Input;

namespace AdornoHub.ViewModels
{
    internal class TestViewModel : ViewModelBase
    {
       
        private int _counter;
        public int Counter
        {
            get => _counter;
            set
            {
                if (_counter != value)
                {
                    _counter = value;
                    OnPropertyChanged(nameof(Counter));
                }
            }
        }
        public ICommand IncrementCommand { get; }
        public TestViewModel()
        {
            IncrementCommand = new Commands.RelayCommand(IncrementCounter, CanIncrement);
        }
        private void IncrementCounter(object? parameter)
        {
            Counter++;
        }
        private bool CanIncrement(object? parameter)
        {
            return _counter < 5;
        }
        
       
    }
}
