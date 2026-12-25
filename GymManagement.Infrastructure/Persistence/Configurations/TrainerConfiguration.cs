using GymManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Infrastructure;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.FirstName).HasMaxLength(PersonConstants.FirstNameMaxLength).IsRequired();
        b.Property(x => x.LastName).HasMaxLength(PersonConstants.LastNameMaxLength).IsRequired();
        b.Property(x => x.PhoneNumber).HasMaxLength(PersonConstants.PhoneNumberLength).IsFixedLength().IsRequired();
        b.HasIndex(x => x.PhoneNumber).IsUnique();

        b.HasOne<Gym>().WithMany().HasForeignKey(x => x.GymId).OnDelete(DeleteBehavior.Restrict);
    }
}