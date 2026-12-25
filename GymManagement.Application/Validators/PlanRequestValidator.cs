using FluentValidation;
using GymManagement.Domain;

namespace GymManagement.Application;

public class PlanRequestValidator : AbstractValidator<PlanRequest>
{
    public PlanRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(MembershipPlanConstants.NameMaxLength).WithMessage("نام پلن الزامی است");
        RuleFor(x => x.DurationDays).InclusiveBetween(MembershipPlanConstants.MinDurationDays, MembershipPlanConstants.MaxDurationDays)
            .WithMessage("مدت پلن باید بین ۱ تا ۳۶۵۰ روز باشد");
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("قیمت نمی‌تواند منفی باشد");
    }
}
