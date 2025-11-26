using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SchoolManagementSystem.API.Utilities;

namespace SchoolManagementSystem.API.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CustomAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {

            if (context.ActionDescriptor.EndpointMetadata.Any(em => em.GetType() == typeof(AllowAnonymousAttribute)))
                return;

            var user = context.HttpContext.Items["User"];
            if (user == null)
            {
                context.Result = new JsonResult(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Unauthorized"
                })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }


            var userRoleProperty = user.GetType().GetProperty("Role");
            if (userRoleProperty != null)
            {
                var userRole = userRoleProperty.GetValue(user)?.ToString();

                if (_roles.Any() && (userRole == null || !_roles.Contains(userRole)))
                {
                    context.Result = new JsonResult(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Forbidden - Insufficient permissions"
                    })
                    { StatusCode = StatusCodes.Status403Forbidden };
                }
            }
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public class AllowAnonymousAttribute : Attribute
    {
    }
}