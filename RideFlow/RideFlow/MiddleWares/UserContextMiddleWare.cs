namespace RideFlow.MiddleWares
{
    public class UserContextMiddleWare
    {
        private readonly RequestDelegate _next;

        public UserContextMiddleWare(RequestDelegate next)
        {
            _next = next;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            var userId = context.User.FindFirst(ClaimTypes)
        } 
    }
}
