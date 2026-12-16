using BookCrud.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace BookCrud.Configurtion
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
               builder.Property(x => x.FirstName).IsRequired().HasMaxLength(50);

                builder.Property(x => x.LastName).IsRequired().HasMaxLength(50);

                builder.Property(x => x.Email).IsRequired(false);

            builder.Property(x => x.CompleteName).HasComputedColumnSql("[FirstName] + ' ' + [LastName]");
            
        }
    }
}
