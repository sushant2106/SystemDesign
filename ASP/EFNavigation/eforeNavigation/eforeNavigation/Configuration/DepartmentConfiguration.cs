using eforeNavigation.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace eforeNavigation.Configuration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {   
            builder.Property(x => x.DepartmentName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(x => x.Users)
                    .WithOne(x => x.Department)
                    .HasForeignKey(x => x.DepartmentId)
                    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
