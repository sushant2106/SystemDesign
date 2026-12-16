namespace eforeNavigation.Data
{
    public class Department
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; } = default!;

        public ICollection<User> Users { get; set; } = new List<User>(); // Navigation property to Users

    }
}
