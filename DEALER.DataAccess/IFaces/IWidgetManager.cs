namespace DEALER.DataAccess
{
    /// <summary>
    /// Per-user dashboard widget assignment (dbo.Widgets). Mirrors the widget
    /// manager used by the ClothShowroom and Diagnostic projects.
    /// </summary>
    public interface IWidgetManager
    {
        /// <summary>Creates dbo.Widgets when missing and seeds role defaults for existing users.</summary>
        Task EnsureWidgetsTableAsync();

        Task<List<Widget>> GetUserWidgetsAsync(int userId);
        Task<bool> IsAssignedAsync(int userId, WidgetComponents component);
        Task<(Widget Widget, string Error)> AssignAsync(Widget widget);
        Task<bool> RemoveAsync(int id);
        Task<bool> MoveAsync(int id, int userId, string direction);
        Task ResetUserWidgetsAsync(int userId, string roleName);
    }
}
