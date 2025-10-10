using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Filters
{
    public class AddFooterFilter : ResultFilterAttribute
    {
        private readonly ILogger<AddFooterFilter> _logger;

        public AddFooterFilter(ILogger<AddFooterFilter> logger)
        {
            _logger = logger;
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            if (context.Controller is Controller)
            {
                _logger.LogInformation($"Department added successfully at {DateTime.Now}");
            }
            base.OnResultExecuted(context);
        }
    }
}
