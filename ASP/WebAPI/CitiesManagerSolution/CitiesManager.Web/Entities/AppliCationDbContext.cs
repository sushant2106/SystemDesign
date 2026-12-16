using Microsoft.EntityFrameworkCore;
using CitiesManager.Web.Models;

namespace CitiesManager.Web.Entities
{
    public class AppliCationDbContext : DbContext
    {
        public AppliCationDbContext(DbContextOptions<AppliCationDbContext> options)
            : base(options)
        {

        }

        public AppliCationDbContext()
        {
        }

        public virtual DbSet<City> Cities { get; set; }


        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<City>().HasData(new City()
            {
                CityId=Guid.Parse("D95C166E-32A2-44E5-BA57-F67F6CCCF740"),
                CityName="New York"
            });

            modelBuilder.Entity<City>().HasData(new City()
            {
                CityId = Guid.Parse("7E897130-A294-468A-81BB-67589E2BFDCE"),
                CityName = "Delhi"
            });
        }
    }
}
