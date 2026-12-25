using GymManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Infrastructure;

public class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(MembershipPlanConstants.NameMaxLength).IsRequired();
        b.HasIndex(x => x.Name).IsUnique();
        b.Property(x => x.Price).HasPrecision(18, 0);
    }
}