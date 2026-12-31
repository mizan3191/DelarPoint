namespace DEALER.DataAccess
{
    /// <summary>
    /// Application logger contract. The web implementation writes to the daily
    /// file log and persists critical errors into dbo.ErrorLogs.
    /// </summary>
    public interface IErrorLogger
    {
        /// <summary>
        /// Logs an exception (as text) synchronously. Intended for catch blocks:
        /// logging must never throw or break the page flow.
        /// </summary>
        void CriticalEntry(string userName, string exception, string requestPath = null);

        /// <summary>Async variant of <see cref="CriticalEntry"/>.</summary>
        Task CriticalEntryAsync(string userName, string exception, string requestPath = null);

        /// <summary>Logs an <see cref="Exception"/> instance (used by the error boundary and middleware).</summary>
        Task LogExceptionAsync(string userName, Exception exception, string requestPath = null);
    }
}
