using PolicyManagement.Data;
using System.Security.Claims;

namespace PolicyManagement.Middlewares
{
    public class CustomEndPointMiddleware
    {
        public RequestDelegate? _next;
        private readonly IConfiguration _configuration;

        public CustomEndPointMiddleware(IConfiguration configuration, RequestDelegate next)
        {
            _configuration = configuration;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
            
        {
            var scope = context.RequestServices.CreateScope();
            var _dbcontext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var getuserid = Convert.ToInt32(context.User.FindFirstValue(ClaimTypes.NameIdentifier));

            var permission = _dbcontext.Permissions.FirstOrDefault(p => p.UserId == getuserid);

            if (context.Request.Path.Value != null)
            {
                if (context.Request.Path.Value.StartsWith("/api/Users/leaves/{leaveId}/approve"))
                {
                    {
                        if (permission != null && (permission.ActionMethod == "POST" || permission.ActionMethod == "*") &&
                            (permission.Resource == "/api/Users/leaves/{leaveId}/approve" || permission.Resource == "/api/" || permission.Resource == "*"))
                        {
                            await _next(context);
                        }
                        else
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            throw new Exception("You are not allowed to access this resource");
                        }
                    }
                }
                else if (context.Request.Path.Value.StartsWith("/api/Users/permissions"))
                {

                    if (permission != null && (permission.ActionMethod == "POST" || permission.ActionMethod == "*") &&
                            (permission.Resource == "/api/Users/permissions" || permission.Resource == "/api/" || permission.Resource == "*"))
                    {
                        await _next(context);
                    }
                    else
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        throw new Exception("You are not allowed to access this resource");
                    }

                }
                else if (context.Request.Path.Value.StartsWith("/api/Users/register"))
                {
                    if (permission != null && (permission.ActionMethod == "PUT" || permission.ActionMethod == "*") &&
                            (permission.Resource == "/api/Users/register" || permission.Resource == "/api/" || permission.Resource == "*"))
                    {
                        await _next(context);
                    }
                    else
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        throw new Exception("You are not allowed to access this resource");
                    }
                }
                else
                {
                    await _next(context);
                }
            }
            else
            {
                await _next(context);
            }
        }
    }
}