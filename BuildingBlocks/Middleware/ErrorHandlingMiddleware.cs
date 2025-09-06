using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;



namespace BuildingBlocks.Middleware
{
    public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Time} : An unexpected error occurred.", DateTime.Now);
                await HandleExceptionAsync(context, ex, env);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IHostEnvironment env)
        {
            var statusCode = GetStatusCode(exception);
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var st = new System.Diagnostics.StackTrace(exception, true);
            var frame = st.GetFrame(0);

            if (env.IsDevelopment())
            {
                var problem = new CustomProblemDetails
                {
                    Title = exception.Message,
                    Status = statusCode,
                    Instance = context.Request.Path,
                    Method = frame?.GetMethod()?.Name!,
                    File = frame?.GetFileName()!,
                    Line = (int)frame?.GetFileLineNumber()!,
                    StackTrace = exception.StackTrace!,
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
            else
            {
                await context.Response.WriteAsync(JsonSerializer.Serialize(exception));
            }
        }


        private static int GetStatusCode(Exception ex) =>
                 ex switch
                {
                    ArgumentException => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status500InternalServerError
                };
    }
}

