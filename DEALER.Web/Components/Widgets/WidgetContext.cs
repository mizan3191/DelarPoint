using DEALER.Domain;

namespace DEALER.Web.Components.Widgets;

/// <summary>
/// Everything a dashboard widget needs for one render: the shared dashboard
/// snapshot plus the signed-in user's identity. Passed as a single
/// DynamicComponent parameter to every widget component.
/// </summary>
public sealed class WidgetContext
{
    public DashboardSummary Summary { get; init; } = new();
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;

    public bool IsAdmin =>
        string.Equals(Role, "Administrator", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
}
