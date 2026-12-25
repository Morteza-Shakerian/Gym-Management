using GymManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Infrastructure;

public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.UserName).HasMaxLength(AdminUserConstants.UserNameMaxLength).IsRequired();
        b.HasIndex(x => x.UserName).IsUnique();

        b.Property(x => x.PasswordHash).HasMaxLength(AdminUserConstants.PasswordHashMaxLength).IsRequired();

        b.HasIndex(x => x.GymId).IsUnique();
        b.HasOne<Gym>().WithOne().HasForeignKey<AdminUser>(x => x.GymId).OnDelete(DeleteBehavior.Cascade);
    }
}