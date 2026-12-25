using System.ComponentModel.DataAnnotations.Schema;

namespace AdornoHub.Models
{
    internal class Project
    {
        public int Id { get; set; }
        private string _name = string.Empty;

        public string Name
        {
            get => _name;
            set
            {
                // Primero se valida el valor que llega; _name solo cambia si es válido
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre no puede estar vacío", nameof(value));
                }
                _name = value.Trim();
            }
        }

        private string _description = string.Empty;

        public string Description
        {
            get => _description;
            set => _description = value ?? throw new ArgumentNullException(nameof(value), "La descripción no puede ser nula");
        }

        [NotMapped]
        public DateTime CreatedAtLocal { get => CreatedAt.ToLocalTime(); }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? TargetDate { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Pending;
        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;
    }
}