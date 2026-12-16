using Microsoft.EntityFrameworkCore;

namespace eforeNavigation.Data
{
    public class SampledbContext : DbContext
    {

        public SampledbContext(DbContextOptions<SampledbContext> options)
            : base(options)
        {
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SampledbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

    }
}
