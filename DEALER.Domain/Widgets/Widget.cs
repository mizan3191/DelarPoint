using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace DEALER.Domain
{
    /// <summary>
    /// Per-user dashboard widget assignment stored in dbo.Widgets.
    /// The same architecture is used across our other projects (ClothShowroom,
    /// Diagnostic Management System): the admin assigns widgets per user,
    /// controls the order, and each role has a default set.
    /// </summary>
    public class Widget
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public WidgetComponents WidgetComponentId { get; set; }
        public WidgetType WidgetType { get; set; }
        public int WidgetOrder { get; set; }
    }

    /// <summary>
    /// Each enum name matches its Blazor component class name inside
    /// DEALER.Web.Components.Widgets (e.g. TodaySalesStatWidget.razor).
    /// WidgetRegistry resolves the enum value to that component at render time.
    /// </summary>
    public enum WidgetComponents
    {
        // Overview
        [Display(GroupName = "ওভারভিউ", Name = "আজকের বিক্রয় (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager,Sales")]
        TodaySalesStatWidget = 1,

        [Display(GroupName = "ওভারভিউ", Name = "আজকের অর্ডার (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager,Sales")]
        TodayOrdersStatWidget = 2,

        [Display(GroupName = "ওভারভিউ", Name = "এই মাসের বিক্রয় (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager,Sales")]
        MonthSalesStatWidget = 3,

        [Display(GroupName = "ওভারভিউ", Name = "সর্বকালের বিক্রয় (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TotalSalesStatWidget = 4,

        [Display(GroupName = "ওভারভিউ", Name = "আজকের আদায় (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager,Sales")]
        TodayCollectedStatWidget =5,

        [Display(GroupName = "ফিনান্স", Name = "লেজার / নগদ ব্যালেন্স (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        CashBalanceStatWidget = 6,

        // Finance
        [Display(GroupName = "ফিনান্স", Name = "আজকের লাভ (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TodayProfitStatWidget = 7,

        [Display(GroupName = "ফিনান্স", Name = "এই মাসের লাভ (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        MonthProfitStatWidget = 8,

        [Display(GroupName = "ফিনান্স", Name = "মোট পাওনা / DSR বাকি (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        ReceivableStatWidget = 9,

        [Display(GroupName = "ফিনান্স", Name = "মোট প্রদেয় / সাপ্লায়ার বাকি (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        PayableStatWidget = 10,

        [Display(GroupName = "ফিনান্স", Name = "আজকের খরচ (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TodayExpenseStatWidget = 11,

        [Display(GroupName = "ফিনান্স", Name = "এই মাসের খরচ (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        MonthExpenseStatWidget = 12,

        // Analytics
        [Display(GroupName = "অ্যানালিটিক্স", Name = "গত ৭ দিনের বিক্রয় (চার্ট)"), Category("Administrator,Admin,Manager,Sales")]
        SalesLast7ChartWidget = 13,

        [Display(GroupName = "অ্যানালিটিক্স", Name = "বিক্রয় বনাম খরচ, গত ৬ মাস (চার্ট)"), Category("Administrator,Admin,Manager")]
        MonthlySalesExpenseChartWidget = 14,

        // Sales
        [Display(GroupName = "বিক্রয়", Name = "সাম্প্রতিক অর্ডার (টেবিল)"), Category("Administrator,Admin,Manager,Sales")]
        RecentOrdersWidget = 15,

        [Display(GroupName = "বিক্রয়", Name = "সেরা পণ্য, গত ৩০ দিন (লিস্ট)"), Category("Administrator,Admin,Manager,Sales")]
        TopProductsWidget = 16,

        [Display(GroupName = "বিক্রয়", Name = "এই মাসের সেরা DSR (লিস্ট)"), Category("Administrator,Admin,Manager")]
        TopDsrSalesWidget = 17,

        [Display(GroupName = "বিক্রয়", Name = "সাম্প্রতিক ফেরত (লিস্ট)"), Category("Administrator,Admin,Manager")]
        RecentReturnsWidget = 18,

        [Display(GroupName = "বিক্রয়", Name = "সাম্প্রতিক আদায় (লিস্ট)"), Category("Administrator,Admin,Manager")]
        RecentPaymentsWidget = 19,

        // Inventory
        [Display(GroupName = "ইনভেন্টরি", Name = "মোট পণ্য (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TotalProductsStatWidget = 20,

        [Display(GroupName = "ইনভেন্টরি", Name = "স্টকের মূল্য (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        StockValueStatWidget = 21,

        [Display(GroupName = "ইনভেন্টরি", Name = "কম স্টকের সতর্কতা (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        LowStockStatWidget = 22,

        [Display(GroupName = "ইনভেন্টরি", Name = "কম স্টকের পণ্য (লিস্ট)"), Category("Administrator,Admin,Manager")]
        LowStockListWidget = 23,

        [Display(GroupName = "ইনভেন্টরি", Name = "ক্যাটাগরি অনুযায়ী স্টক (লিস্ট)"), Category("Administrator,Admin,Manager")]
        StockByCategoryWidget = 24,

        [Display(GroupName = "ইনভেন্টরি", Name = "ড্যামেজ স্টক (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        DamageStockStatWidget = 25,

        // Purchases & parties
        [Display(GroupName = "পার্টি", Name = "অপেক্ষমাণ ড্যামেজ হস্তান্তর (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        PendingHandoverStatWidget = 26,

        [Display(GroupName = "পার্টি", Name = "সাম্প্রতিক ক্রয় (লিস্ট)"), Category("Administrator,Admin,Manager")]
        RecentPurchasesWidget = 27,

        [Display(GroupName = "পার্টি", Name = "সাম্প্রতিক খরচ (লিস্ট)"), Category("Administrator,Admin,Manager")]
        RecentExpensesWidget = 28,

        [Display(GroupName = "পার্টি", Name = "মোট DSR / স্টাফ (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TotalDsrStatWidget = 29,

        [Display(GroupName = "পার্টি", Name = "মোট সাপ্লায়ার (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        TotalSuppliersStatWidget = 30,

        [Display(GroupName = "পার্টি", Name = "স্টাফ অ্যাকাউন্ট (স্ট্যাট কার্ড)"), Category("Administrator,Admin,Manager")]
        StaffAccountsStatWidget = 31,

        [Display(GroupName = "পার্টি", Name = "সর্বোচ্চ DSR বাকি (লিস্ট)"), Category("Administrator,Admin,Manager")]
        TopCustomerDuesWidget = 32,

        [Display(GroupName = "পার্টি", Name = "সর্বোচ্চ সাপ্লায়ার বাকি (লিস্ট)"), Category("Administrator,Admin,Manager")]
        TopSupplierDuesWidget = 33,

        // Shortcuts
        [Display(GroupName = "শর্টকাট", Name = "দ্রুত কাজ"), Category("Administrator,Admin,Manager,Sales")]
        QuickActionsWidget = 34
    }

    public enum WidgetType
    {
        [Display(Name = "জরুরি", GroupName = "#1b6ec2")]
        Essentials = 0,

        [Display(Name = "সতর্কতা", GroupName = "#b42318")]
        Alert = 1,

        [Display(Name = "নোটিফিকেশন", GroupName = "#a4620a")]
        Notification = 2
    }

    public static class WidgetExtensions
    {
        public static string GetDisplayName(this WidgetComponents widget)
        {
            var member = typeof(WidgetComponents).GetField(widget.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? widget.ToString();
        }

        public static string GetGroupName(this WidgetComponents widget)
        {
            var member = typeof(WidgetComponents).GetField(widget.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.GroupName ?? "সাধারণ";
        }

        /// <summary>Comma separated roles this widget is designed for (from [Category]).</summary>
        public static string GetRoles(this WidgetComponents widget)
        {
            var member = typeof(WidgetComponents).GetField(widget.ToString());
            return member?.GetCustomAttribute<CategoryAttribute>()?.Category ?? "";
        }

        public static string GetDisplayName(this WidgetType type)
        {
            var member = typeof(WidgetType).GetField(type.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? type.ToString();
        }

        public static string GetColor(this WidgetType type)
        {
            var member = typeof(WidgetType).GetField(type.ToString());
            return member?.GetCustomAttribute<DisplayAttribute>()?.GroupName ?? "#1b6ec2";
        }

        /// <summary>CSS grid column class used by the dashboard widget grid (12 column grid).</summary>
        public static string GetColumnClass(this WidgetComponents widget) => widget switch
        {
            WidgetComponents.QuickActionsWidget => "widget-col-4",
            WidgetComponents.TopProductsWidget => "widget-col-4",
            WidgetComponents.TopDsrSalesWidget => "widget-col-4",
            WidgetComponents.StockByCategoryWidget => "widget-col-4",
            WidgetComponents.TopCustomerDuesWidget => "widget-col-4",
            WidgetComponents.TopSupplierDuesWidget => "widget-col-4",
            WidgetComponents.RecentPaymentsWidget => "widget-col-4",
            WidgetComponents.RecentPurchasesWidget => "widget-col-4",
            WidgetComponents.RecentReturnsWidget => "widget-col-4",
            WidgetComponents.RecentExpensesWidget => "widget-col-4",

            WidgetComponents.SalesLast7ChartWidget => "widget-col-8",
            WidgetComponents.MonthlySalesExpenseChartWidget => "widget-col-8",
            WidgetComponents.RecentOrdersWidget => "widget-col-8",

            WidgetComponents.LowStockListWidget => "widget-col-6",
            _ => "widget-col-3"
        };

        /// <summary>Default widgets assigned to a new user or restored by "Reset to Role Defaults".</summary>
        public static IList<(WidgetComponents Component, WidgetType Type)> GetRoleDefaults(string? roleName)
        {
            string role = (roleName ?? string.Empty).Trim().ToLowerInvariant();
            return role switch
            {
                "administrator" or "admin" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TodaySalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayOrdersStatWidget, WidgetType.Essentials),
                    (WidgetComponents.MonthSalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayCollectedStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayProfitStatWidget, WidgetType.Essentials),
                    (WidgetComponents.ReceivableStatWidget, WidgetType.Alert),
                    (WidgetComponents.PayableStatWidget, WidgetType.Alert),
                    (WidgetComponents.LowStockStatWidget, WidgetType.Alert),
                    (WidgetComponents.QuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.SalesLast7ChartWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentOrdersWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentPaymentsWidget, WidgetType.Essentials),
                    (WidgetComponents.TopProductsWidget, WidgetType.Essentials),
                    (WidgetComponents.TopCustomerDuesWidget, WidgetType.Notification),
                    (WidgetComponents.TopSupplierDuesWidget, WidgetType.Notification),
                    (WidgetComponents.MonthlySalesExpenseChartWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentPurchasesWidget, WidgetType.Essentials),
                    (WidgetComponents.LowStockListWidget, WidgetType.Alert)
                },
                "manager" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TodaySalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayOrdersStatWidget, WidgetType.Essentials),
                    (WidgetComponents.MonthSalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayCollectedStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayProfitStatWidget, WidgetType.Essentials),
                    (WidgetComponents.ReceivableStatWidget, WidgetType.Alert),
                    (WidgetComponents.PayableStatWidget, WidgetType.Alert),
                    (WidgetComponents.LowStockStatWidget, WidgetType.Alert),
                    (WidgetComponents.QuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.SalesLast7ChartWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentOrdersWidget, WidgetType.Essentials),
                    (WidgetComponents.TopProductsWidget, WidgetType.Essentials),
                    (WidgetComponents.TopCustomerDuesWidget, WidgetType.Notification),
                    (WidgetComponents.TopSupplierDuesWidget, WidgetType.Notification),
                    (WidgetComponents.LowStockListWidget, WidgetType.Alert),
                    (WidgetComponents.RecentPurchasesWidget, WidgetType.Essentials)
                },
                "sales" => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TodaySalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayOrdersStatWidget, WidgetType.Essentials),
                    (WidgetComponents.MonthSalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayCollectedStatWidget, WidgetType.Essentials),
                    (WidgetComponents.QuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.SalesLast7ChartWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentOrdersWidget, WidgetType.Essentials),
                    (WidgetComponents.TopProductsWidget, WidgetType.Essentials),
                    (WidgetComponents.TopCustomerDuesWidget, WidgetType.Notification),
                    (WidgetComponents.LowStockListWidget, WidgetType.Alert)
                },
                _ => new List<(WidgetComponents, WidgetType)>
                {
                    (WidgetComponents.TodaySalesStatWidget, WidgetType.Essentials),
                    (WidgetComponents.TodayOrdersStatWidget, WidgetType.Essentials),
                    (WidgetComponents.QuickActionsWidget, WidgetType.Essentials),
                    (WidgetComponents.RecentOrdersWidget, WidgetType.Essentials)
                }
            };
        }
    }
}
