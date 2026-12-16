namespace eforeNavigation.Data
{
    public class UserProfile
    {
        public int Id { get; set; }

        public string City { get; set; } = string.Empty;

        public string state { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public int UserId { get; set; } // Foreign key to User
        public User User { get; set; } = default!; // Navigation property to User
    }
}
