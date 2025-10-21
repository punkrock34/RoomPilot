using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RoomPilot.Web.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequireViewRoleAttribute : Attribute, IAsyncActionFilter
{
    private readonly string[] _roles;

    public RequireViewRoleAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var httpContext = context.HttpContext;
        var role = httpContext.Session.GetString("UserRole");

        if (string.IsNullOrEmpty(role) || !_roles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            // redirect to home or sign-in
            context.Result = new RedirectToActionResult("Index", "Home", new { accessDenied = true });
            return;
        }

        await next();
    }
}
