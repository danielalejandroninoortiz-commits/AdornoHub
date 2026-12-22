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
        public ICommand StartCreateCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand CreateProjectCommand { get; }



        public ProjectsViewModel()
        {

            _projectService = new ProjectService();
            Projects = new ObservableCollection<Project>();
            try
            {
                foreach (var project in _projectService.GetAllProjects())
                {
                    Projects.Add(project);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"No se pudieron cargar los proyectos: {ex.Message}";
            }


            CreateProjectCommand = new Commands.RelayCommand(CreateProject, CanCreateProject);
            StartCreateCommand = new Commands.RelayCommand(StartCreate);
            CancelCreateCommand = new Commands.RelayCommand(CancelStartCreate);
        }

        public ObservableCollection<Project> Projects { get; }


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
                Projects.Insert(0, project);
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
        private void CancelStartCreate(object? parameter)
        {
            NewProjectDescription = string.Empty;
            NewProjectName = string.Empty;
            IsCreating = false;
        }

        private bool CanCreateProject(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewProjectName);
        }

    }
}
