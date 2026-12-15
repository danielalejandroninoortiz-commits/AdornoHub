using AdornoHub.Commands;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace AdornoHub.ViewModels
{
    internal class PruebaViewModel : ViewModelBase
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
        public PruebaViewModel()
        {
            IncrementCommand = new Commands.RelayCommand(IncrementCounter, IsActive);
        }
        private void IncrementCounter(object? parameter)
        {
            Counter++;
        }
        private bool IsActive(object? parameter)
        {
            return _counter < 5;
        }
        
       
    }
}
