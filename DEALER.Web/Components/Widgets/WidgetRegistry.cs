using DEALER.Domain;

namespace DEALER.Web.Components.Widgets;

/// <summary>
/// Resolves each <see cref="WidgetComponents"/> enum value to the Razor
/// component class with the same name in this namespace
/// (e.g. TodaySalesStatWidget -> TodaySalesStatWidget.razor).
/// </summary>
public static class WidgetRegistry
{
    private const string WidgetNamespace = "DEALER.Web.Components.Widgets";

    private static readonly Dictionary<WidgetComponents, Type> Map = Build();

    private static Dictionary<WidgetComponents, Type> Build()
    {
        var types = typeof(WidgetRegistry).Assembly.GetTypes()
            .Where(t => t.Namespace == WidgetNamespace && t.IsClass && !t.IsAbstract)
            .Select(t => new { Type = t, Name = StripSuffix(t.Name) })
            .GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Type, StringComparer.OrdinalIgnoreCase);

        var map = new Dictionary<WidgetComponents, Type>();
        foreach (var value in Enum.GetValues<WidgetComponents>())
        {
            map[value] = types.TryGetValue(value.ToString(), out var type) ? type : null;
        }

        return map;
    }

    // Razor components may be compiled with an "Razor" suffix in some SDK versions.
    private static string StripSuffix(string name) =>
        name.EndsWith("Razor", StringComparison.Ordinal) ? name[..^5] : name;

    /// <summary>Returns the Razor component type for a widget, or null when missing.</summary>
    public static Type Resolve(WidgetComponents component) =>
        Map.TryGetValue(component, out var type) ? type : null;

    public static bool IsRegistered(WidgetComponents component) => Resolve(component) is not null;
}
