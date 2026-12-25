using GymManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Infrastructure;

public class MemberSubscriptionConfiguration : IEntityTypeConfiguration<MemberSubscription>
{
    public void Configure(EntityTypeBuilder<MemberSubscription> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.PlanNameSnapshot).HasMaxLength(MembershipPlanConstants.NameMaxLength).IsRequired();
        b.Property(x => x.PriceSnapshot).HasPrecision(18, 0);
        b.HasIndex(x => x.MemberId);
    }
}