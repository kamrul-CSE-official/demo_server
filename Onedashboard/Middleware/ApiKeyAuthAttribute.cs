using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;

namespace OneDashboard.Middleware
{
    public class ApiKeyAuthAttribute : Attribute, IAsyncActionFilter
    {
        private const string APIKEYNAME = "X-API-KEY";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var config = context.HttpContext.RequestServices.GetService<IConfiguration>();
            if (config == null)
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 500,
                    Content = "Configuration service is not available."
                };
                return;
            }

            var expectedApiKey = config.GetValue<string>("ApiKeySettings:Key");

            // Try to get API key from header
            string? extractedApiKey = null;
            if (context.HttpContext.Request.Headers.TryGetValue(APIKEYNAME, out var headerValue))
            {
                extractedApiKey = headerValue;
            }
            else if (context.HttpContext.Request.Query.TryGetValue("apiKey", out var queryValue)) // fallback to query string
            {
                extractedApiKey = queryValue;
            }

            if (string.IsNullOrEmpty(extractedApiKey))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 401,
                    Content = "API Key was not provided in header or query parameter."
                };
                return;
            }

            if (string.IsNullOrEmpty(expectedApiKey) || !expectedApiKey.Equals(extractedApiKey))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 403,
                    Content = "Unauthorized access. Invalid API Key."
                };
                return;
            }

            await next();
        }
    }
}
