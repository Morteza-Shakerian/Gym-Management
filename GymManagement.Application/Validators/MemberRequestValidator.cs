using FluentValidation;
using GymManagement.Domain;

namespace GymManagement.Application;

public class MemberRequestValidator : AbstractValidator<MemberRequest>
{
    public MemberRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(PersonConstants.FirstNameMaxLength)
            .WithMessage("نام الزامی است (حداکثر ۵۰ حرف)");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(PersonConstants.LastNameMaxLength)
            .WithMessage("نام خانوادگی الزامی است (حداکثر ۵۰ حرف)");
        RuleFor(x => x.PhoneNumber).Matches(@"^09\d{9}$").WithMessage("شماره موبایل باید ۱۱ رقمی و به شکل 09xxxxxxxxx باشد");
        RuleFor(x => x.TrainerId).NotEmpty().WithMessage("انتخاب مربی الزامی است");
    }
}
