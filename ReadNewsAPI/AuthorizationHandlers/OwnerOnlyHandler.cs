using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ReadNewsAPI.AuthorizationHandlers;

public class OwnerOnlyHandler:AuthorizationHandler<OwnerOnlyRequirement>
{
private readonly IHttpContextAccessor _httpContextAccessor;

public OwnerOnlyHandler(IHttpContextAccessor httpContextAccessor)
{
    _httpContextAccessor = httpContextAccessor;
}

protected override Task HandleRequirementAsync(
    AuthorizationHandlerContext context,
    OwnerOnlyRequirement requirement)
{
    var user = context.User;
    var httpContext = _httpContextAccessor.HttpContext;

    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
    if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
    {
        return Task.CompletedTask;
    }

    var routeValues = httpContext?.Request.RouteValues;
    if (routeValues == null || !routeValues.TryGetValue("authorId", out var authorIdObj))
    {
        return Task.CompletedTask;
    }

    if (!int.TryParse(authorIdObj?.ToString(), out int authorId))
    {
        return Task.CompletedTask;
    }

    if (userId == authorId)
    {
        context.Succeed(requirement);
    }

    return Task.CompletedTask;
}

}
