namespace ERP.Middleware
{
    public class TimeoutMiddleware
    {
        private readonly TimeSpan _timeout;
        private readonly RequestDelegate _next;
        private readonly string _apiPathPrefix;

        public TimeoutMiddleware(TimeSpan timeout,RequestDelegate next, string apiPathPrefix)
        {
            _next = next;
            _timeout = timeout;
            _apiPathPrefix = apiPathPrefix;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments(_apiPathPrefix))
            {
                var cts = new System.Threading.CancellationTokenSource();
                var linkedCts = System.Threading.CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, cts.Token);

                var task = _next(context);
                if (await Task.WhenAny(task, Task.Delay(_timeout, linkedCts.Token)) == task)
                {
                    cts.Cancel(); 
                    await task;
                }
                else
                {
                    context.Response.StatusCode = 408; // Timeout status code
                    await context.Response.WriteAsync("Request timed out.");
                }
            }
            else
            {
                 await _next(context);
            }
        }
    } 
    public static class TimeoutMiddlewareExtensions
    {
        public static IApplicationBuilder UseTimeoutMiddleware(this IApplicationBuilder builder, TimeSpan timeout, string apiPathPrefix)
        {
            return builder.UseMiddleware<TimeoutMiddleware>(timeout, apiPathPrefix);
        }
    }

}
