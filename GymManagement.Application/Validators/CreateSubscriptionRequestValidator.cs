using FluentValidation;

namespace GymManagement.Application;

public class CreateSubscriptionRequestValidator : AbstractValidator<CreateSubscriptionRequest>
{
    public CreateSubscriptionRequestValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty().WithMessage("عضو انتخاب نشده است");
        RuleFor(x => x.PlanId).NotEmpty().WithMessage("پلن انتخاب نشده است");
    }
}