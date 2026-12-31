using System.Diagnostics;
using DEALER.DataAccess;
using DEALER.Domain;

namespace DEALER.Web.Logging
{
    /// <summary>
    /// Captures framework-logged errors (unhandled Blazor circuit exceptions, unhandled
    /// request exceptions, EF failures, ...) and persists them into dbo.ErrorLogs.
    /// Registered once in Program.cs via <c>builder.Services.AddSingleton&lt;ILoggerProvider, DbErrorLogProvider&gt;()</c>.
    /// Every write uses a fresh DbContext scope, and a re-entrancy guard prevents the
    /// logger from logging its own database failures.
    /// </summary>
    public sealed class DbErrorLogProvider : ILoggerProvider
    {
        private static readonly AsyncLocal<bool> s_Writing = new();

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpContextAccessor _http;

        public DbErrorLogProvider(IServiceScopeFactory scopeFactory, IHttpContextAccessor http)
        {
            _scopeFactory = scopeFactory;
            _http = http;
        }

        public ILogger CreateLogger(string categoryName) => new DbErrorLogLogger(categoryName, this);

        public void Dispose()
        {
        }

        internal void Write(string category, LogLevel level, string message, Exception exception)
        {
            if (s_Writing.Value)
            {
                return;
            }

            s_Writing.Value = true;
            try
            {
                var httpContext = _http.HttpContext;
                var path = httpContext?.Request.Path.Value;
                var userName = httpContext?.User?.Identity?.Name;

                var (msg, inner, stack) = exception != null
                    ? (exception.Message, exception.InnerException?.ToString(), exception.ToString())
                    : ParseText(message);

                using var scope = _scopeFactory.CreateScope();
                var errorLogs = scope.ServiceProvider.GetRequiredService<IErrorLogManager>();
                errorLogs.LogError(new ErrorLog
                {
                    Message = Truncate(msg, 2000) ?? "Unknown error",
                    InnerException = Truncate(inner, 4000),
                    StackTrace = Truncate(stack, 8000),
                    RequestPath = Truncate(string.IsNullOrWhiteSpace(path) ? "/" : path, 500),
                    UserName = Truncate(string.IsNullOrWhiteSpace(userName) ? "system" : userName, 256),
                    CreatedAt = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            finally
            {
                s_Writing.Value = false;
            }
        }

        private static (string Message, string Inner, string Stack) ParseText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return ("Unknown error", null, null);
            }

            var lines = text.Replace("\r\n", "\n").Split('\n');
            var message = lines.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l)) ?? "Unknown error";
            var inner = lines.FirstOrDefault(l => l.Contains("InnerException", StringComparison.OrdinalIgnoreCase));
            return (message.Trim(), inner?.Trim(), text);
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return value.Length <= max ? value : value[..max];
        }

        private sealed class DbErrorLogLogger : ILogger
        {
            private readonly string _category;
            private readonly DbErrorLogProvider _provider;

            public DbErrorLogLogger(string category, DbErrorLogProvider provider)
            {
                _category = category;
                _provider = provider;
            }

            public IDisposable BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (!IsEnabled(logLevel))
                {
                    return;
                }

                var message = formatter?.Invoke(state, exception) ?? string.Empty;
                if (exception == null && string.IsNullOrWhiteSpace(message))
                {
                    return;
                }

                _provider.Write(_category, logLevel, message, exception);
            }
        }
    }
}
