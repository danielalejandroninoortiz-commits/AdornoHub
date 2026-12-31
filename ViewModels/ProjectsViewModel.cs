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
        private bool _isConfirmingDelete;
        public bool IsConfirmingDelete
        {
            get => _isConfirmingDelete;
            set
            {
                if (_isConfirmingDelete != value)
                {
                    _isConfirmingDelete = value;
                    OnPropertyChanged(nameof(IsConfirmingDelete));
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
                    OnPropertyChanged(nameof(IsEditing));
                    OnPropertyChanged(nameof(IsFormMode));
                    OnPropertyChanged(nameof(FormTitle));
                    OnPropertyChanged(nameof(FormSubmitText));
                }
            }
        }

        public bool IsToolsMode => PanelMode == ProjectPanelMode.Tools;
        public bool IsCreating => PanelMode == ProjectPanelMode.Creating;
        public bool IsDetailsMode => PanelMode == ProjectPanelMode.Details;
        public bool IsEditing => PanelMode == ProjectPanelMode.Editing;
        public bool IsFormMode => IsCreating || IsEditing;
        public string FormTitle => IsEditing ? "Editar proyecto" : "Nuevo proyecto";
        public string FormSubmitText => IsEditing ? "Guardar cambios" : "Crear proyecto";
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
        public ObservableCollection<FilterOption<ProjectStatus>> FormStatusOptions { get; }
        public ObservableCollection<FilterOption<ProjectPriority>> FormPriorityOptions { get; }

        public ICommand StartCreateCommand { get; }
        public ICommand CancelFormCommand { get; }
        public ICommand SaveProjectCommand { get; }
        public ICommand ToggleStatusFilterCommand { get; }
        public ICommand TogglePriorityFilterCommand { get; }
        public ICommand SelectProjectCommand { get; }
        public ICommand CloseDetailsCommand { get; }
        public ICommand StartEditCommand { get; }
        public ICommand StartDeleteCommand { get; }
        public ICommand CancelDeleteCommand { get; }
        public ICommand DeleteProjectCommand { get; }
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
            FormStatusOptions = new ObservableCollection<FilterOption<ProjectStatus>>
            {
                new FilterOption<ProjectStatus>("Pendiente", ProjectStatus.Pending),
                new FilterOption<ProjectStatus>("En progreso", ProjectStatus.InProgress),
                new FilterOption<ProjectStatus>("Completado", ProjectStatus.Completed),
                new FilterOption<ProjectStatus>("Archivado", ProjectStatus.Archived)
            };
            FormPriorityOptions = new ObservableCollection<FilterOption<ProjectPriority>>
            {
                new FilterOption<ProjectPriority>("Baja", ProjectPriority.Low),
                new FilterOption<ProjectPriority>("Media", ProjectPriority.Medium),
                new FilterOption<ProjectPriority>("Alta", ProjectPriority.High)
            };

            UpdateStatusOptions();
            UpdatePriorityOptions();

            SaveProjectCommand = new Commands.RelayCommand(SaveProject, CanSaveProject);
            StartCreateCommand = new Commands.RelayCommand(StartCreate);
            CancelFormCommand = new Commands.RelayCommand(CancelForm);
            ToggleStatusFilterCommand = new Commands.RelayCommand(ToggleStatusFilter);
            TogglePriorityFilterCommand = new Commands.RelayCommand(TogglePriorityFilter);
            SelectProjectCommand = new Commands.RelayCommand(SelectProject);
            CloseDetailsCommand = new Commands.RelayCommand(CloseDetails);
            StartEditCommand = new Commands.RelayCommand(StartEdit);
            StartDeleteCommand = new Commands.RelayCommand(StartDelete);
            CancelDeleteCommand = new Commands.RelayCommand(CancelDelete);
            DeleteProjectCommand = new Commands.RelayCommand(DeleteProject);
        }

        // El formulario sirve para crear y para editar: SaveProject solo decide cuál de los dos hacer
        private void SaveProject(object? parameter)
        {
            if (IsEditing)
            {
                UpdateSelectedProject();
            }
            else
            {
                CreateNewProject();
            }
        }

        private void CreateNewProject()
        {
            try
            {
                IsConfirmingDelete = false;
                var project = new Project
                {
                    Name = NewProjectName,
                    Description = NewProjectDescription
                };
                _projectService.CreateProject(project);
                _allProjects.Insert(0, project);
                ApplyFilter();
                ClearForm();
                ErrorMessage = string.Empty;
                PanelMode = ProjectPanelMode.Tools;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudo crear el proyecto: {ex.Message}";
            }
        }

        private void UpdateSelectedProject()
        {
            IsConfirmingDelete = false;
            if (SelectedProject == null)
            {
                return;
            }

            try
            {
                SelectedProject.Name = NewProjectName;
                SelectedProject.Description = NewProjectDescription;
                // Todo lo del formulario se copia antes de guardar; si no, se guardan los valores viejos
                foreach (var option in FormStatusOptions)
                {
                    if (option.IsSelected)
                    {
                        SelectedProject.Status = option.Value.Value;
                    }
                }
                foreach (var option in FormPriorityOptions)
                {
                    if (option.IsSelected)
                    {
                        SelectedProject.Priority = option.Value.Value;
                    }
                }

                // UpdateProject devuelve false si el proyecto ya no existe en la base
                if (!_projectService.UpdateProject(SelectedProject))
                {
                    ErrorMessage = "No se encontró el proyecto en la base de datos.";
                    return;
                }

                // Project no avisa cuando cambia: las tarjetas se vuelven a dibujar con ApplyFilter,
                // y el panel de detalle se actualiza avisando a mano que cambió SelectedProject
                ApplyFilter();
                OnPropertyChanged(nameof(SelectedProject));
                ClearForm();
                ErrorMessage = string.Empty;
                PanelMode = ProjectPanelMode.Details;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudieron guardar los cambios: {ex.Message}";
            }
        }

        private void StartCreate(object? parameter)
        {
            IsConfirmingDelete = false;
            PanelMode = ProjectPanelMode.Creating;
        }
        private void StartDelete(object? parameter)
        {
            IsConfirmingDelete = true;
        }
        private void CancelDelete(object? parameter)
        {
            IsConfirmingDelete = false;
        }
        private void DeleteProject(object? parameter)
        {
            if (SelectedProject == null)
            {
                return;
            }
            try
            {

                if (!_projectService.DeleteProject(SelectedProject.Id))
                {
                    ErrorMessage = "No se encontró el proyecto en la base de datos.";
                    return;
                }
                _allProjects.Remove(SelectedProject);
                SelectedProject = null;
                ApplyFilter();
                IsConfirmingDelete = false;

                PanelMode = ProjectPanelMode.Tools;

            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudo eliminar el proyecto: {ex.Message}";
            }
        }
        private void CancelForm(object? parameter)
        {
            ClearForm();
            ErrorMessage = string.Empty;
            // Se pregunta el modo antes de cambiarlo: al cancelar una edición se vuelve al proyecto
            PanelMode = IsEditing ? ProjectPanelMode.Details : ProjectPanelMode.Tools;
        }

        private void ClearForm()
        {
            NewProjectName = string.Empty;
            NewProjectDescription = string.Empty;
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

        private void StartEdit(object? parameter)
        {
            IsConfirmingDelete = false;
            if (SelectedProject == null)
            {
                return;
            }

            NewProjectName = SelectedProject.Name;
            NewProjectDescription = SelectedProject.Description;
            ErrorMessage = string.Empty;
            // Se marca la píldora del estado y la prioridad que tiene hoy el proyecto
            foreach (var option in FormStatusOptions)
            {
                option.IsSelected = option.Value == SelectedProject.Status;
            }
            foreach (var option in FormPriorityOptions)
            {
                option.IsSelected = option.Value == SelectedProject.Priority;
            }
            PanelMode = ProjectPanelMode.Editing;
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

        private bool CanSaveProject(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewProjectName);
        }
    }
}