using System.Net;

namespace WebApi.Middleware
{
    public class SecurityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecurityMiddleware> _logger;

        public SecurityMiddleware(RequestDelegate next, ILogger<SecurityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Add security headers
            AddSecurityHeaders(context);

            // Log security events
            LogSecurityEvents(context);

            // Check for suspicious patterns
            if (await IsSuspiciousRequest(context))
            {
                _logger.LogWarning($"Suspicious request blocked from {context.Connection.RemoteIpAddress}");
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return;
            }

            await _next(context);
        }

        private void AddSecurityHeaders(HttpContext context)
        {
            var headers = context.Response.Headers;

            // Prevent MIME type sniffing
            headers["X-Content-Type-Options"] = "nosniff";

            // Prevent clickjacking
            headers["X-Frame-Options"] = "DENY";

            // Enable XSS protection
            headers["X-XSS-Protection"] = "1; mode=block";

            // Control referrer information
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // Content Security Policy
            headers["Content-Security-Policy"] = "default-src 'self'; " +
                "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " +
                "style-src 'self' 'unsafe-inline'; " +
                "img-src 'self' data: https:; " +
                "font-src 'self' data:;";

            // Strict Transport Security (HSTS)
            if (context.Request.IsHttps)
            {
                headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
            }

            // Remove server header
            headers.Remove("Server");
            headers.Remove("X-Powered-By");
        }

        private void LogSecurityEvents(HttpContext context)
        {
            // Log authentication attempts
            if (context.Request.Headers.ContainsKey("Authorization"))
            {
                _logger.LogInformation($"Authenticated request from {context.Connection.RemoteIpAddress}");
            }

            // Log suspicious paths
            var path = context.Request.Path.Value?.ToLower() ?? "";
            if (path.Contains("admin") || path.Contains("config") || path.Contains("backup"))
            {
                _logger.LogWarning($"Access attempt to sensitive path: {path} from {context.Connection.RemoteIpAddress}");
            }
        }

        private async Task<bool> IsSuspiciousRequest(HttpContext context)
        {
            var request = context.Request;
            var path = request.Path.Value?.ToLower() ?? "";
            var queryString = request.QueryString.Value?.ToLower() ?? "";

            // Check for common attack patterns
            var suspiciousPatterns = new[]
            {
                "../", "..\\",  // Path traversal
                "<script", "javascript:",  // XSS attempts
                "exec(", "eval(",  // Code injection
                "drop table", "delete from", "insert into",  // SQL injection
                "cmd.exe", "/bin/bash",  // Command injection
                ".git", ".env", "web.config"  // Sensitive file access
            };

            foreach (var pattern in suspiciousPatterns)
            {
                if (path.Contains(pattern) || queryString.Contains(pattern))
                {
                    return true;
                }
            }

            // Check for excessive query parameters (potential buffer overflow)
            if (queryString.Length > 2048)
            {
                return true;
            }

            // Check request body for suspicious content
            if (request.HasFormContentType && request.ContentLength > 0)
            {
                request.EnableBuffering();
                using var reader = new StreamReader(request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                request.Body.Position = 0;

                foreach (var pattern in suspiciousPatterns)
                {
                    if (body.ToLower().Contains(pattern))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    public static class SecurityMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityMiddleware>();
        }
    }
}