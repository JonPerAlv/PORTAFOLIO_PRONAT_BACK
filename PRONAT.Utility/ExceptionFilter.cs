using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PRONAT.Utility
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var response = new Response<bool>
            {
                status = false,
                msg = context.Exception.Message
            };

            context.Result = new OkObjectResult(response);
        }
    }
}