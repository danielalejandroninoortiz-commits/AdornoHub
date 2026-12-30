using AdornoHub.Models;
using AdornoHub.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace AdornoHub.ViewModels
{
    internal class ProjectsViewModel : ViewModelBase
    {
        private Project? _selectedProject = null;
        public Project? SelectedProject
        {
            get => _selectedProject;
            set
            {
                if (_selectedProject != value)
                {
                    _selectedProject = value;
                    OnPropertyChanged(nameof(SelectedProject));
                }
            }
        }
        private ProjectPanelMode _panelMode;
        public ProjectPanelMode PanelMode
        {
            get => _panelMode;
            set
            {
                if (_panelMode != value)
                {
                    _panelMode = value;
                    OnPropertyChanged(nameof(PanelMode));
                    OnPropertyChanged(nameof(IsToolsMode));
                    OnPropertyChanged(nameof(IsCreating));
                    OnPropertyChanged(nameof(IsDetailsMode));
                }
            }
        }
        public bool IsToolsMode => PanelMode == ProjectPanelMode.Tools;
        public bool IsCreating => PanelMode == ProjectPanelMode.Creating;
        public bool IsDetailsMode => PanelMode == ProjectPanelMode.Details;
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
        private readonly List<ProjectPriority> _selectedPriorities = new();

        public ObservableCollection<Project> Projects { get; }
        public ObservableCollection<FilterOption<ProjectStatus>> StatusOptions { get; }
        public ObservableCollection<FilterOption<ProjectPriority>> PriorityOptions { get; }

        public ICommand StartCreateCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand CreateProjectCommand { get; }
        public ICommand ToggleStatusFilterCommand { get; }
        public ICommand TogglePriorityFilterCommand { get; }
        public ICommand SelectProjectCommand { get; }
        public ICommand CloseDetailsCommand { get; }

        public ProjectsViewModel()
        {
            _projectService = new ProjectService();
            Projects = new ObservableCollection<Project>();
            StatusOptions = new ObservableCollection<FilterOption<ProjectStatus>>();
            PriorityOptions = new ObservableCollection<FilterOption<ProjectPriority>>();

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

            StatusOptions.Add(new FilterOption<ProjectStatus>("Todos", null));
            StatusOptions.Add(new FilterOption<ProjectStatus>("Pendiente", ProjectStatus.Pending));
            StatusOptions.Add(new FilterOption<ProjectStatus>("En progreso", ProjectStatus.InProgress));
            StatusOptions.Add(new FilterOption<ProjectStatus>("Completado", ProjectStatus.Completed));
            StatusOptions.Add(new FilterOption<ProjectStatus>("Archivado", ProjectStatus.Archived));
            PriorityOptions.Add(new FilterOption<ProjectPriority>("Todas", null));
            PriorityOptions.Add(new FilterOption<ProjectPriority>("Baja", ProjectPriority.Low));
            PriorityOptions.Add(new FilterOption<ProjectPriority>("Media", ProjectPriority.Medium));
            PriorityOptions.Add(new FilterOption<ProjectPriority>("Alta", ProjectPriority.High));
            UpdateStatusOptions();
            UpdatePriorityOptions();

            CreateProjectCommand = new Commands.RelayCommand(CreateProject, CanCreateProject);
            StartCreateCommand = new Commands.RelayCommand(StartCreate);
            CancelCreateCommand = new Commands.RelayCommand(CancelCreate);
            ToggleStatusFilterCommand = new Commands.RelayCommand(ToggleStatusFilter);
            TogglePriorityFilterCommand = new Commands.RelayCommand(TogglePriorityFilter);
            SelectProjectCommand = new Commands.RelayCommand(SelectProject);
            CloseDetailsCommand = new Commands.RelayCommand(CloseDetails);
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
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudo crear el proyecto: {ex.Message}";
            }
        }
        private void StartCreate(object? parameter)
        {
            PanelMode = ProjectPanelMode.Creating;
        }
        private void CancelCreate(object? parameter)
        {
            NewProjectDescription = string.Empty;
            NewProjectName = string.Empty;
            PanelMode = ProjectPanelMode.Tools;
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
        private void TogglePriorityFilter(object? parameter)
        {
            if (parameter is ProjectPriority priority)
            {
                if (!_selectedPriorities.Remove(priority))
                {
                    _selectedPriorities.Add(priority);
                }
            }
            else
            {
                _selectedPriorities.Clear();
            }

            ApplyFilter();
            UpdatePriorityOptions();
        }

        private void ApplyFilter()
        {
            Projects.Clear();
            foreach (var project in _allProjects.Where(p =>
                (_selectedStatuses.Count == 0 || _selectedStatuses.Contains(p.Status)) &&
                (_selectedPriorities.Count == 0 || _selectedPriorities.Contains(p.Priority))))
            {
                Projects.Add(project);
            }
        }
        private void CloseDetails(object? parameter)
        {
            PanelMode = ProjectPanelMode.Tools;
            SelectedProject = null;
        }
        private void UpdateStatusOptions()
        {
            foreach (var option in StatusOptions)
            {
                option.IsSelected = option.Value == null
                    ? _selectedStatuses.Count == 0
                    : _selectedStatuses.Contains(option.Value.Value);
            }
        }

        private void UpdatePriorityOptions()
        {
            foreach (var option in PriorityOptions)
            {
                option.IsSelected = option.Value == null
                    ? _selectedPriorities.Count == 0
                    : _selectedPriorities.Contains(option.Value.Value);
            }
        }
        private void SelectProject(object? parameter)
        {
            SelectedProject = parameter as Project;
            PanelMode = ProjectPanelMode.Details;
        }

        private bool CanCreateProject(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewProjectName);
        }
    }
}
