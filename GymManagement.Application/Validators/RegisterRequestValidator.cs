using FluentValidation;
using GymManagement.Domain;

namespace GymManagement.Application;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty()
            .MinimumLength(AdminUserConstants.UserNameMinLength)
            .MaximumLength(AdminUserConstants.UserNameMaxLength)
            .WithMessage("نام کاربری باید بین ۳ تا ۵۰ حرف باشد");
        RuleFor(x => x.Password).MinimumLength(AdminUserConstants.PasswordMinLength)
            .WithMessage("رمز عبور حداقل ۸ کاراکتر باشد");
        RuleFor(x => x.GymName).NotEmpty().MaximumLength(GymConstants.NameMaxLength)
            .WithMessage("نام باشگاه الزامی است (حداکثر ۱۵۰ حرف)");
        RuleFor(x => x.GymAddress).NotEmpty().MaximumLength(GymConstants.AddressMaxLength)
            .WithMessage("آدرس باشگاه الزامی است (حداکثر ۳۰۰ حرف)");
    }
}
