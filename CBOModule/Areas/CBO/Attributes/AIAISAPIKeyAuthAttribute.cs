using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartMaharashtra.Business.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Attributes
{
    public class AIAISAPIKeyAuthAttribute : Attribute, IAsyncActionFilter
    {
        private const string AIAISAPIKEYHEADER = "aiais-api-key";
        private readonly string AIAISAPISecret = Constant.IDAMConfigurationConfig.AIAISCBODetailsAPISecret;
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(AIAISAPIKEYHEADER, out var key))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 401,
                    Content = "API Key missing"
                };
                return;
            }

            if (!AIAISAPISecret.Equals(key))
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
}
