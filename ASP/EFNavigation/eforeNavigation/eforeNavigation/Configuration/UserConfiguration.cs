using Microsoft.EntityFrameworkCore;
using eforeNavigation.Data;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace eforeNavigation.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasOne(u => u.UserProfile)
                .WithOne(up => up.User)
                .HasForeignKey<UserProfile>(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
