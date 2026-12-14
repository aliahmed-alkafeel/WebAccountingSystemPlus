using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAccountingSystem.Server.Filters
{
    public sealed class ValidateOriginFilter : IAuthorizationFilter
    {
        private readonly IConfiguration _configuration;

        public ValidateOriginFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var allowedOrigin = _configuration["FrontendOrigin"];

            var origin = context.HttpContext.Request.Headers["Origin"].ToString();

            if (origin != allowedOrigin)
            {
                context.Result = new StatusCodeResult(403);
            }
        }
    }
}