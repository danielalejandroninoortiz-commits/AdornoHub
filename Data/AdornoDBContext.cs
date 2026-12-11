using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.IO;
namespace AdornoHub.Data
{
    class AdornoDBContext : DbContext
    {
        public DbSet<Models.Project> Projects { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string route = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string folder = Path.Combine(route, "AdornoHub");
            Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, "adornohub.db");
            optionsBuilder.UseSqlite($"Data Source={fullPath}");
           
        }

       
            
        

    }
}
