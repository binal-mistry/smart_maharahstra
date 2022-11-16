using SmartMaharashtra.Business.Logger.ELK;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;

namespace SmartMaharashtra.Business.Common
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        ICustomLogger _customLogger;

        public ErrorHandlerMiddleware(RequestDelegate next, ICustomLogger customLogger)
        {
            _next = next;
            _customLogger = customLogger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";

                switch (error)
                {
                    case AppException e:
                        // custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;
                    case KeyNotFoundException e:
                        // not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    default:
                        // unhandled error
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }

                var result = JsonSerializer.Serialize(new { message = error?.Message });
                _customLogger.Errorlog("Global Exception Caught", error.StackTrace.ToString(), error.Message.ToString(), "", "");
                await response.WriteAsync(response.StatusCode.ToString());
            }
        }

    }

    public class AppException : Exception
    {
        public AppException() : base() { }

        public AppException(string message) : base(message) { }

        public AppException(string message, params object[] args)
            : base(String.Format(CultureInfo.CurrentCulture, message, args))
        {
        }
    }
}


