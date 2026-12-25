using FluentValidation;
using GymManagement.Application;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GymManagement.Api;

public class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext ctx, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, string[]>();
        foreach (var arg in ctx.ActionArguments.Values)
        {
            if (arg == null) continue;
            var type = typeof(IValidator<>).MakeGenericType(arg.GetType());
            if (ctx.HttpContext.RequestServices.GetService(type) is IValidator v)
            {
                var result = await v.ValidateAsync(new ValidationContext<object>(arg));
                foreach (var g in result.Errors.GroupBy(e => e.PropertyName))
                    errors[g.Key] = g.Select(e => e.ErrorMessage).ToArray();
            }
        }

        if (errors.Count > 0) throw new AppException(400, "اطلاعات واردشده معتبر نیست", errors);
        await next();
    }
}