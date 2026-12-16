namespace eforeNavigation.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public UserProfile UserProfile { get; set; } = default!; // Navigation property to UserProfile

        public int DepartmentId { get; set; } // Foreign key to Department
        public Department Department { get; set; } = default!; // Navigation property to Department
    }
}
