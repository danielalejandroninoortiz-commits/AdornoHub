namespace AdornoHub.Models
{
    class Project
    {
        public int Id { get; set; }
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                _name = value ?? throw new ArgumentNullException(nameof(value), "El nombre no puede ser nulo");
                if (string.IsNullOrWhiteSpace(_name))
                {
                    throw new ArgumentException("El nombre no puede estar vacío", nameof(value));
                }
                _name = _name.Trim();

            }


        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set => _description = value ?? throw new ArgumentNullException(nameof(value), "La descripción no puede ser nula");
        }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? TargetDate { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Pending;
        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;

    }



}
