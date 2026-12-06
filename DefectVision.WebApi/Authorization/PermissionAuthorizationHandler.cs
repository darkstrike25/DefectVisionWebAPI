using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DefectVision.WebApi.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User == null)
        {
            return Task.CompletedTask;
        }

        var permissionsClaim = context.User.Claims.FirstOrDefault(c => c.Type == "Permissions");
        if (permissionsClaim != null)
        {
            var permissions = permissionsClaim.Value.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (permissions.Contains(requirement.Permission, StringComparer.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
        }

        bool isAdmin = context.User.IsInRole("Admin") ||
                       context.User.Claims.Any(c =>
                           (c.Type == ClaimTypes.Role || c.Type == "role" || c.Type == "Role") &&
                           string.Equals(c.Value, "Admin", StringComparison.OrdinalIgnoreCase));

        if (isAdmin)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
