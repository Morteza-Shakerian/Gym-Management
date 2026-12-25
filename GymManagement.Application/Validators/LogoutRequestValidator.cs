using FluentValidation;

namespace GymManagement.Application;

public class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator() => RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("توکن الزامی است");
}