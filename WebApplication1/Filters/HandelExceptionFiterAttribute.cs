using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class HandelExceptionFiterAttribute : ExceptionFilterAttribute
    {
        private void LogException(Exception exception)
        {
            System.Diagnostics.Debug.WriteLine($"[Exception] {exception.Message}");
        }

        public override void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            LogException(exception);

            context.Result = new ObjectResult(new
            {
                Message = "Error.",
                Error = exception.Message,
                Time = DateTime.Now
            })
            {
                StatusCode = 500
            };
            context.ExceptionHandled = true;
        }
    }
}
