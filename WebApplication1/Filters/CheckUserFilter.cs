using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class CheckUserFilter : TypeFilterAttribute
    {
        public CheckUserFilter() : base(typeof(CheckUserFilterImpl)) { }

        private class CheckUserFilterImpl : IAuthorizationFilter
        {
            public void OnAuthorization(AuthorizationFilterContext context)
            {
                var headers = context.HttpContext.Request.Headers;
                if (!headers.TryGetValue("Student", out var headerValue) || string.IsNullOrEmpty(headerValue))
                {
                    context.Result = new UnauthorizedResult();
                }
            }
        }
    }
}
