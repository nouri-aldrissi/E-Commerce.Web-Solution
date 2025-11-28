using E_Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.CustomMiddelWares
{
    public class ExcptionHandlerMiddelWare
    {
        public RequestDelegate Next;
        public ILogger<ExcptionHandlerMiddelWare> Logger;

        public ExcptionHandlerMiddelWare(RequestDelegate next, ILogger<ExcptionHandlerMiddelWare> logger)
        {
            Next = next;
            Logger = logger;
        }

     
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await Next.Invoke(httpContext);
                await HandleNotFoundEndPointAsync(httpContext);

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Somthing Went Wrong");
              
                var Problem = new ProblemDetails()
                {
                    Title = "AN UnExpected Error Occured =",                 
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _ => StatusCodes.Status500InternalServerError
                    },

                };
                httpContext.Response.StatusCode = Problem.Status.Value;
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }
        }

        private static async Task HandleNotFoundEndPointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound && !httpContext.Response.HasStarted)
            {
                var Problem = new ProblemDetails()
                {
                    Title = "Error Will ProcessIng The Http Resource - Endpoint Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = $"Endpoint {httpContext.Request.Path} Not Found ",
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(Problem);
            }
        }
    }
}
