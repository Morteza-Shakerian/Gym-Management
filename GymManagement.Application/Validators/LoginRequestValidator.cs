using FluentValidation;

namespace GymManagement.Application;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("نام کاربری الزامی است");
        RuleFor(x => x.Password).NotEmpty().WithMessage("رمز عبور الزامی است");
    }
}