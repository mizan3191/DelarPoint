namespace DEALER.DataAccess
{
    /// <summary>
    /// Stores application errors in dbo.ErrorLogs and serves the Error Log page.
    /// </summary>
    public interface IErrorLogManager
    {
        /// <summary>Creates dbo.ErrorLogs when missing (the project does not apply EF migrations at runtime).</summary>
        Task EnsureErrorLogTableAsync();

        Task<List<ErrorLogListDTO>> GetRecentErrorLogsAsync(int take = 300);

        /// <summary>Writes an error using a fresh DbContext scope (safe to call from a failed request/page).</summary>
        void LogError(ErrorLog errorLog);

        /// <summary>Async variant of <see cref="LogError"/>.</summary>
        Task LogErrorAsync(ErrorLog errorLog);

        Task<bool> DeleteErrorLogAsync(int id);

        Task<int> ClearErrorLogsAsync();
    }
}
