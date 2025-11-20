using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;

using SmartMaharashtra.Business.Common;

using System;
using System.Threading.Tasks;

public class ApiKeyAuthAttribute : Attribute, IAsyncActionFilter
{
    private const string APIKEYHEADER = "smart-api-key";
    private readonly string APISecret = Constant.IDAMConfigurationConfig.CBODtailsAPISecret;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        //var config = (IConfiguration)context.HttpContext.RequestServices.GetService(typeof(IConfiguration));

        if (!context.HttpContext.Request.Headers.TryGetValue(APIKEYHEADER, out var extractedKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401,
                Content = "API Key missing"
            };
            return;
        }

        //var apiKey = config.GetValue<string>("Security:ApiKey");

        if (!APISecret.Equals(extractedKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401,
                Content = "Invalid API Key"
            };
            return;
        }

        await next();
    }
}
