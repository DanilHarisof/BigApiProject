namespace Api.MiddleWares
{
    public class LoggerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggerMiddleWare> _logger;

        public LoggerMiddleWare(RequestDelegate next, ILogger<LoggerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var start = DateTime.UtcNow;

            _logger.LogInformation("{Method} {Path} начат", context.Request.Method, context.Request.Path);

            await _next(context); 

            var elapsed = DateTime.UtcNow - start;
            _logger.LogInformation("{Method} {Path} -> {StatusCode} за {ElapsedMs} мс", context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsed.TotalMilliseconds);
        }

    }

    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<LoggerMiddleWare>();
        }
    }
}
