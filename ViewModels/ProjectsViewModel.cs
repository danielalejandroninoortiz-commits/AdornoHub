using AdornoHub.Models;
using AdornoHub.Services;
using System.Collections.ObjectModel;
namespace AdornoHub.ViewModels
{
    internal class ProjectsViewModel : ViewModelBase
    {
        private readonly ProjectService _projectService;
        public ProjectsViewModel()
        {
            _projectService = new ProjectService();
            Projects = new ObservableCollection<Project>(_projectService.GetAllProjects());
        }

        public ObservableCollection<Project> Projects { get; }


    }
}
