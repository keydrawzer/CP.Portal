using CP.Portal.Users.Module.Data.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CP.Portal.Users.Module.Data.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {

        builder.Navigation(u => u.CartItems)
            .HasField("CartMovies")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        
        builder.HasMany(u => u.CartItems)
            .WithOne()
            .HasForeignKey(ci => ci.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }

}
