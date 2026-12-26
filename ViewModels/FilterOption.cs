namespace AdornoHub.ViewModels
{
    internal class FilterOption<T> : ViewModelBase where T : struct
    {
        public T? Value { get; }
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
        public FilterOption(string label, T? value)
        {
            Label = label;
            Value = value;
        }
    }
}
