using AdornoHub.Models;

namespace AdornoHub.ViewModels
{
    internal class StatusFilterOption : ViewModelBase
    {
        public ProjectStatus? Status { get; }
        public string Label { get; }
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }
        public StatusFilterOption(string label, ProjectStatus? status)
        {
            Label = label;
            Status = status;
        }
    }
}
