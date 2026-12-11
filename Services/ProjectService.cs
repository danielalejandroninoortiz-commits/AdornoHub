using AdornoHub.Data;
using AdornoHub.Models;
using System;
using System.Collections.Generic;
using System.Text;
using var context = new AdornoDBContext();

namespace AdornoHub.Services
{
    
    class ProjectService
    {
        public void CreateProject(Project project)
        {
            using (var context = new AdornoDBContext())
            {
                context.Projects.Add(project);
                context.SaveChanges();
            }
        }
        public List<Project> GetAllProjects()
        {
            using (var context = new AdornoDBContext())
            {
                return context.Projects.ToList();
            }
        }
        public Project? GetProjectByID(int id)
        {
            using (var context = new AdornoDBContext())
            {
                return context.Projects.Find(id);
            }
        }
        public bool UpdateProject(Project project)
        {
            using (var context = new AdornoDBContext())
            {
                var existingProject = context.Projects.Find(project.Id);
                if (existingProject == null)
                {
                    return false;
                }
                existingProject.Name = project.Name;
                existingProject.Description = project.Description;
                existingProject.TargetDate = project.TargetDate;
                existingProject.Status = project.Status;
                context.SaveChanges();
                return true;
            }
        }
        public bool DeleteProject(int id)
        {
            using (var context = new AdornoDBContext())
            {
                var project = context.Projects.Find(id);
                if (project == null)
                {
                    return false;
                }
                context.Projects.Remove(project);
                context.SaveChanges();
                return true;
            }
        }
    }
}
