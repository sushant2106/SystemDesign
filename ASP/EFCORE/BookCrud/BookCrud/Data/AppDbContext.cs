using Microsoft.EntityFrameworkCore;
using BookCrud.Models;
using BookCrud.Configurtion;

namespace BookCrud.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Customer>(x =>
            //{
            //    x.Property(x => x.FirstName).IsRequired().HasMaxLength(50);

            //    x.Property(x => x.LastName).IsRequired().HasMaxLength(50);

            //    x.Property(x => x.Email).IsRequired(false);
            //});

           // modelBuilder.ApplyConfiguration(new CustomerConfiguration());

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Book> Books { get; set; }

        public DbSet<Customer> Customers { get; set; }

    }
}
