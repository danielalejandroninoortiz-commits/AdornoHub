using AdornoHub.Models;
using AdornoHub.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace AdornoHub.ViewModels
{
    internal class ProjectsViewModel : ViewModelBase
    {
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
        public bool HasError => !String.IsNullOrEmpty(ErrorMessage);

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
        public ICommand CreateProjectCommand { get; }


        public ProjectsViewModel()
        {

            _projectService = new ProjectService();
            Projects = new ObservableCollection<Project>();
            try
            {
                var ProjectsInBD = _projectService.GetAllProjects();
                if (ProjectsInBD == null)
                {
                    throw new InvalidOperationException("No se pudo obtener la lista de proyectos");
                }

                foreach (var project in ProjectsInBD)
                {
                    Projects.Add(project);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar proyectos {ex.Message}";
            }


            CreateProjectCommand = new Commands.RelayCommand(CreateProject, CanCreateProject);

        }

        public ObservableCollection<Project> Projects { get; }

        private void CreateProject(object? parameter)
        {
            var project = new Project
            {
                Name = NewProjectName,
                Description = NewProjectDescription
            };
            _projectService.CreateProject(project);
            Projects.Add(project);
            NewProjectDescription = string.Empty;
            NewProjectName = string.Empty;
        }

        private bool CanCreateProject(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewProjectName);
        }

    }
}
