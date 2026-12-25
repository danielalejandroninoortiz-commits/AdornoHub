using AdornoHub.Models;
using AdornoHub.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace AdornoHub.ViewModels
{
    internal class ProjectsViewModel : ViewModelBase
    {

        private bool _isCreating;
        public bool IsCreating
        {
            get => _isCreating;
            set
            {
                if (_isCreating != value)
                {
                    _isCreating = value;
                    OnPropertyChanged(nameof(IsCreating));
                }
            }
        }
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(nameof(ErrorMessage));
                    OnPropertyChanged(nameof(HasError));
                }

            }
        }
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        private string _newProjectName = string.Empty;
        public string NewProjectName
        {
            get => _newProjectName;
            set
            {
                if (_newProjectName != value)
                {
                    _newProjectName = value;
                    OnPropertyChanged(nameof(NewProjectName));
                }
            }
        }
        private string _newProjectDescription = string.Empty;
        public string NewProjectDescription
        {
            get => _newProjectDescription;
            set
            {
                if (_newProjectDescription != value)
                {
                    _newProjectDescription = value;
                    OnPropertyChanged(nameof(NewProjectDescription));
                }
            }
        }

        private readonly ProjectService _projectService;
        private readonly List<Project> _allProjects = new();
        private readonly List<ProjectStatus> _selectedStatuses = new();

        public ObservableCollection<Project> Projects { get; }
        public ObservableCollection<StatusFilterOption> StatusOptions { get; }

        public ICommand StartCreateCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand CreateProjectCommand { get; }
        public ICommand ToggleStatusFilterCommand { get; }

        public ProjectsViewModel()
        {
            _projectService = new ProjectService();
            Projects = new ObservableCollection<Project>();
            StatusOptions = new ObservableCollection<StatusFilterOption>();

            try
            {
                foreach (var project in _projectService.GetAllProjects())
                {
                    _allProjects.Add(project);
                }
                ApplyFilter();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudieron cargar los proyectos: {ex.Message}";
            }

            StatusOptions.Add(new StatusFilterOption("Todos", null));
            StatusOptions.Add(new StatusFilterOption("Pendiente", ProjectStatus.Pending));
            StatusOptions.Add(new StatusFilterOption("En progreso", ProjectStatus.InProgress));
            StatusOptions.Add(new StatusFilterOption("Completado", ProjectStatus.Completed));
            StatusOptions.Add(new StatusFilterOption("Archivado", ProjectStatus.Archived));
            UpdateStatusOptions();

            CreateProjectCommand = new Commands.RelayCommand(CreateProject, CanCreateProject);
            StartCreateCommand = new Commands.RelayCommand(StartCreate);
            CancelCreateCommand = new Commands.RelayCommand(CancelCreate);
            ToggleStatusFilterCommand = new Commands.RelayCommand(ToggleStatusFilter);
        }

        private void CreateProject(object? parameter)
        {
            try
            {
                var project = new Project
                {
                    Name = NewProjectName,
                    Description = NewProjectDescription
                };
                _projectService.CreateProject(project);
                _allProjects.Insert(0, project);
                ApplyFilter();
                NewProjectDescription = string.Empty;
                NewProjectName = string.Empty;
                ErrorMessage = string.Empty;
                IsCreating = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudo crear el proyecto: {ex.Message}";
            }
        }
        private void StartCreate(object? parameter)
        {
            IsCreating = true;
        }
        private void CancelCreate(object? parameter)
        {
            NewProjectDescription = string.Empty;
            NewProjectName = string.Empty;
            IsCreating = false;
        }
        private void ToggleStatusFilter(object? parameter)
        {
            if (parameter is ProjectStatus status)
            {
                if (!_selectedStatuses.Remove(status))
                {
                    _selectedStatuses.Add(status);
                }
            }
            else
            {
                _selectedStatuses.Clear();
            }

            ApplyFilter();
            UpdateStatusOptions();
        }
        private void ApplyFilter()
        {
            Projects.Clear();
            foreach (var project in _allProjects.Where(p => _selectedStatuses.Count == 0 || _selectedStatuses.Contains(p.Status)))
            {
                Projects.Add(project);
            }
        }
        private void UpdateStatusOptions()
        {
            foreach (var option in StatusOptions)
            {
                option.IsSelected = option.Status == null
                    ? _selectedStatuses.Count == 0
                    : _selectedStatuses.Contains(option.Status.Value);
            }
        }

        private bool CanCreateProject(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewProjectName);
        }
    }
}
