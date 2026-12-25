using GymManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Infrastructure;

public class GymConfiguration : IEntityTypeConfiguration<Gym>
{
    public void Configure(EntityTypeBuilder<Gym> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(GymConstants.NameMaxLength).IsRequired();
        b.Property(x => x.Address).HasMaxLength(GymConstants.AddressMaxLength).IsRequired();
    }
}