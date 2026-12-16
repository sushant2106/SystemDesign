namespace Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

public class PersonsDbContext : DbContext
{
    public DbSet<Country> Countries { get; set; }

    public DbSet<Person> Persons { get; set; }

    public PersonsDbContext(DbContextOptions<PersonsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().ToTable("Countries");
        modelBuilder.Entity<Person>().ToTable("Persons");
         


         //Fluent API
          modelBuilder.Entity<Country>().Property(temp => temp.CountryName)
          .HasColumnType("varchar(20)")
          .HasDefaultValue("India")
          .IsRequired();
          
        // modelBuilder.Entity<Person>().HasIndex(temp => temp.CountryID).IsUnique();

        // modelBuilder.Entity<Person>(entity =>
        // {
        //     entity.HasOne<Country>(c=>c.Country)
        //     .WithMany(p=>p.Person);
          
        // });

        // Seed Countries
        modelBuilder.Entity<Country>().HasData(
            new Country
            {
                CountryID = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                CountryName = "India"
            },
            new Country
            {
                CountryID = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                CountryName = "USA"
            },
            new Country
            {
                CountryID = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                CountryName = "UK"
            }
        );

        // Seed Persons
        modelBuilder.Entity<Person>().HasData(
            new Person
            {
                PersonID = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                PersonName = "Sushant",
                Email = "sushant@example.com",
                DateOfBirth = new DateTime(1998, 1, 15),
                Gender = "Male",
                CountryID = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Address = "Bihar, India",
                ReceiveNewsLetters = true
            },
            new Person
            {
                PersonID = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                PersonName = "John",
                Email = "john@example.com",
                DateOfBirth = new DateTime(1995, 5, 20),
                Gender = "Male",
                CountryID = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Address = "New York, USA",
                ReceiveNewsLetters = false
            }
        );
        
    }
    public List<Person> sp_GetAllPersons()
    {
        return Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]").ToList();
    }

    public int sp_InsertPerson(Person person)
    {
        SqlParameter[] parameters=new SqlParameter[]
        {
           new SqlParameter("@PersonID", person.PersonID),
           new SqlParameter("@PersonName", person.PersonName),
           new SqlParameter("@Email", person.Email),
           new SqlParameter("@DateOfBirth", person.DateOfBirth),
           new SqlParameter("@Gender", person.Gender),
           new SqlParameter("@CountryID", person.CountryID),
           new SqlParameter("@Address", person.Address),
           new SqlParameter("@ReceiveNewsLetters",
           person.ReceiveNewsLetters)
            
        };

    return Database.ExecuteSqlRaw(@"EXECUTE [dbo].[InsertPerson]
        @PersonID,@PersonName,@Email,@DateOfBirth,
        @Gender,@CountryID,@Address,@ReceiveNewsLetters",parameters);

    }



    
}