using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ReadNewsAPI.AuthorizationHandlers
{
    public class AdminOrOwnerHandler : AuthorizationHandler<AdminOrOwnerRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminOrOwnerHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            AdminOrOwnerRequirement requirement)
        {
            var user = context.User;
            var httpContext = _httpContextAccessor.HttpContext;

            // Lấy role
            var role = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            // Lấy userId từ claim
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Task.CompletedTask;
            }

            // Lấy authorId từ route
            var routeValues = httpContext?.Request.RouteValues;
            if (routeValues == null || !routeValues.TryGetValue("authorId", out var authorIdObj))
            {
                return Task.CompletedTask;
            }

            if (!int.TryParse(authorIdObj?.ToString(), out int authorId))
            {
                return Task.CompletedTask;
            }

            if (role == "Admin" || userId == authorId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
