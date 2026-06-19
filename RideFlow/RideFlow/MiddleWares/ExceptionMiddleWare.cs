using System.Text.Json;
using RideFlow.Exceptions;
namespace RideFlow.MiddleWares
{
    public class ExceptionMiddleWare
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context,ex);
            }
        }

        public static Task HandleException(HttpContext context,Exception ex)
        {
            var statusCode = StatusCodes.Status500InternalServerError;
            if(ex is NotFoundException)
                statusCode= StatusCodes.Status404NotFound;
            if(ex is ValidationException)
                statusCode= StatusCodes.Status400BadRequest;

            var response = new
            {
                Error = ex.GetType().Name,
                ex.Message
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }

}
