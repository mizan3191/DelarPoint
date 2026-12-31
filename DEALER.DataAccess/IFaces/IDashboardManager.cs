namespace DEALER.DataAccess
{
    public interface IDashboardManager
    {
        /// <summary>Loads the complete dashboard snapshot used by every widget.</summary>
        Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
    }
}
