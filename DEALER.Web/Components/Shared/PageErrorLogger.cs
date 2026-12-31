using DEALER.DataAccess;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace DEALER.Web.Components.Shared
{
    /// <summary>
    /// Base class for every routable page. Gives the page a <see cref="LogErrorAsync"/>
    /// helper so a caught exception is persisted into dbo.ErrorLogs (and the daily file
    /// log) instead of only disappearing into the console.
    /// </summary>
    public class PageErrorLogger : ComponentBase
    {
        [Inject]
        protected IErrorLogger Logger { get; set; }

        [Inject]
        protected NavigationManager Navigation { get; set; }

        [Inject]
        protected AuthenticationStateProvider Auth { get; set; }

        /// <summary>Current page path, e.g. "/Customers" — used when no explicit path is passed.</summary>
        protected string ErrorPath
        {
            get
            {
                try
                {
                    var relative = Navigation.ToBaseRelativePath(Navigation.Uri).Split('?', '#')[0];
                    return "/" + relative;
                }
                catch
                {
                    return "/";
                }
            }
        }

        /// <summary>
        /// Logs an unhandled exception that was caught at the page level. Never throws.
        /// </summary>
        protected async Task LogErrorAsync(Exception ex, string path = null)
        {
            if (ex is null)
            {
                return;
            }

            try
            {
                var state = await Auth.GetAuthenticationStateAsync();
                var user = state.User?.Identity?.Name ?? "anonymous";
                await Logger.LogExceptionAsync(user, ex, path ?? ErrorPath);
            }
            catch
            {
                // Never throw from error logging.
            }
        }

        /// <summary>Synchronous variant for handlers that cannot be awaited.</summary>
        protected void LogError(Exception ex, string path = null)
        {
            if (ex is null)
            {
                return;
            }

            try
            {
                var user = "anonymous";
                try
                {
                    var state = Auth.GetAuthenticationStateAsync();
                    if (state.IsCompletedSuccessfully)
                    {
                        user = state.Result.User?.Identity?.Name ?? "anonymous";
                    }
                }
                catch
                {
                    // Fall back to anonymous when the auth state is unavailable.
                }

                Logger.CriticalEntry(user, ex.ToString(), path ?? ErrorPath);
            }
            catch
            {
                // Never throw from error logging.
            }
        }
    }
}
