using System.Diagnostics;
using DEALER.DataAccess;
using DEALER.Domain;
using Microsoft.AspNetCore.Components;

namespace DEALER.Web.Services
{
    /// <summary>
    /// Application logger: writes to the daily file log (logs/dp-yyyyMMdd.log) and
    /// persists critical errors into dbo.ErrorLogs through <see cref="IErrorLogManager"/>,
    /// which uses a fresh DbContext scope so a failed page operation never poisons logging.
    /// Logging must never throw or break the caller's flow.
    /// </summary>
    public sealed class DbErrorLogger : IErrorLogger
    {
        private readonly IErrorLogManager _errorLogs;
        private readonly IHttpContextAccessor _http;
        private readonly IServiceProvider _services;
        private readonly string _logDirectory;

        public DbErrorLogger(IErrorLogManager errorLogs, IHttpContextAccessor http, IServiceProvider services)
        {
            _errorLogs = errorLogs;
            _http = http;
            _services = services;
            _logDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
        }

        public void CriticalEntry(string userName, string exception, string requestPath = null)
        {
            var path = ResolvePath(requestPath);
            WriteFile("CRITICAL", userName, exception, path);

            try
            {
                _errorLogs.LogError(BuildEntity(userName, exception, path));
            }
            catch
            {
                // Logging must never break page flow.
            }
        }

        public async Task CriticalEntryAsync(string userName, string exception, string requestPath = null)
        {
            var path = ResolvePath(requestPath);
            WriteFile("CRITICAL", userName, exception, path);

            try
            {
                await _errorLogs.LogErrorAsync(BuildEntity(userName, exception, path));
            }
            catch
            {
                // Logging must never break page flow.
            }
        }

        public Task LogExceptionAsync(string userName, Exception exception, string requestPath = null)
        {
            return CriticalEntryAsync(userName, exception?.ToString() ?? "Unknown error", requestPath);
        }

        /// <summary>
        /// Explicit path passed by the caller wins. Otherwise derive it from the
        /// Blazor circuit, then from the HTTP request.
        /// </summary>
        private string ResolvePath(string requestPath)
        {
            if (!string.IsNullOrWhiteSpace(requestPath))
            {
                return requestPath;
            }

            try
            {
                var navigation = _services.GetService<NavigationManager>();
                if (navigation != null)
                {
                    var relative = navigation.ToBaseRelativePath(navigation.Uri).Split('?', '#')[0].Trim('/');
                    if (!string.IsNullOrEmpty(relative))
                    {
                        return "/" + relative;
                    }
                }
            }
            catch
            {
                // NavigationManager is not available outside an active circuit.
            }

            return _http.HttpContext?.Request.Path.Value ?? "/";
        }

        private ErrorLog BuildEntity(string userName, string exception, string path)
        {
            var (message, inner, stack) = ParseException(exception);
            var user = string.IsNullOrWhiteSpace(userName)
                ? (_http.HttpContext?.User?.Identity?.Name ?? "anonymous")
                : userName;

            return new ErrorLog
            {
                Message = Truncate(message, 2000) ?? "Unknown error",
                InnerException = Truncate(inner, 4000),
                StackTrace = Truncate(stack, 8000),
                RequestPath = Truncate(string.IsNullOrWhiteSpace(path) ? "/" : path, 500),
                UserName = Truncate(user, 256),
                CreatedAt = DateTime.Now
            };
        }

        private static (string Message, string Inner, string Stack) ParseException(string exception)
        {
            if (string.IsNullOrWhiteSpace(exception))
            {
                return ("Unknown error", null, null);
            }

            var lines = exception.Replace("\r\n", "\n").Split('\n');
            var message = lines.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l)) ?? "Unknown error";
            var inner = lines.FirstOrDefault(l => l.Contains("InnerException", StringComparison.OrdinalIgnoreCase));
            return (message.Trim(), inner?.Trim(), exception);
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return value.Length <= max ? value : value[..max];
        }

        private void WriteFile(string level, string userName, string exception, string path)
        {
            try
            {
                Directory.CreateDirectory(_logDirectory);
                var file = Path.Combine(_logDirectory, $"dp-{DateTime.Now:yyyyMMdd}.log");
                var user = string.IsNullOrWhiteSpace(userName) ? "anonymous" : userName;
                var line = $"[{DateTime.Now:O}] [{level}] User: {user} | Path: {path}{Environment.NewLine}{exception}{Environment.NewLine}";
                File.AppendAllText(file, line);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }
    }
}
