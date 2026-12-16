using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Entities;

public class PersonsDbContextFactory : IDesignTimeDbContextFactory<PersonsDbContext>
{
    public PersonsDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<PersonsDbContext> optionsBuilder =
            new DbContextOptionsBuilder<PersonsDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=SUSHANT\\SQLEXPRESS;Database=PersonDataBase;Trusted_Connection=True;TrustServerCertificate=True");

        return new PersonsDbContext(optionsBuilder.Options);
    }
}