using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication1.Models;

namespace WebApplication1.Filters
{
    public class CheckLocationFilter : ActionFilterAttribute
    {
        private readonly string[] _validLocations;

        public CheckLocationFilter(params string[] validLocations)
        {
            _validLocations = validLocations.Length > 0 ? validLocations : new[] { "EG", "USA" };
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.TryGetValue("department", out var depObj) && depObj is Department department)
            {
                if (!IsValidLocation(department.Location))
                {
                    context.Result = new BadRequestObjectResult($"Location must be one of: {string.Join(", ", _validLocations)}");
                    return;
                }
            }
            base.OnActionExecuting(context);
        }

        private bool IsValidLocation(string location)
        {
            return _validLocations.Contains(location);
        }
    }
}
