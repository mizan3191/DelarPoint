namespace DEALER.Domain
{
    /// <summary>
    /// A single snapshot of DelarPoint business data used by all dashboard
    /// widgets. Loaded once per dashboard render by IDashboardManager so every
    /// widget reads the same numbers.
    /// </summary>
    public class DashboardSummary
    {
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public string CompanyName { get; set; } = string.Empty;

        // Sales & collection
        public double TodaySales { get; set; }
        public int TodayOrders { get; set; }
        public double YesterdaySales { get; set; }
        public double MonthSales { get; set; }
        public int MonthOrders { get; set; }
        public double TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public double TodayCollected { get; set; }
        public int TodayCollections { get; set; }

        // Ledger, dues & profit
        public double CashBalance { get; set; }
        public double TodayCashIn { get; set; }
        public double TodayCashOut { get; set; }
        public double TodayProfit { get; set; }
        public double MonthProfit { get; set; }
        public double ReceivableTotal { get; set; }
        public int ReceivableCount { get; set; }
        public double PayableTotal { get; set; }
        public int PayableCount { get; set; }
        public double TodayExpense { get; set; }
        public double MonthExpense { get; set; }

        // Inventory
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int TotalStockQty { get; set; }
        public double StockValue { get; set; }
        public double StockSellingValue { get; set; }
        public int DamageStockCount { get; set; }
        public int DamageStockQty { get; set; }
        public double DamageStockValue { get; set; }
        public int PendingHandoverCount { get; set; }
        public double PendingHandoverValue { get; set; }

        // People & accounts
        public int TotalStaff { get; set; }
        public int ActiveStaff { get; set; }
        public int TotalSuppliers { get; set; }
        public int ActiveSuppliers { get; set; }
        public int TotalLoginUsers { get; set; }
        public int ActiveLoginUsers { get; set; }

        // Charts
        public List<DailySalesPoint> SalesLast7 { get; set; } = new();
        public List<MonthlySalesExpensePoint> MonthlySalesExpense { get; set; } = new();

        // Lists
        public List<RecentOrderItem> RecentOrders { get; set; } = new();
        public List<TopProductItem> TopProducts { get; set; } = new();
        public List<TopDsrItem> TopDsrThisMonth { get; set; } = new();
        public List<RecentReturnItem> RecentReturns { get; set; } = new();
        public List<RecentCollectionItem> RecentCollections { get; set; } = new();
        public List<LowStockItem> LowStockProducts { get; set; } = new();
        public List<CategoryStockItem> StockByCategory { get; set; } = new();
        public List<RecentPurchaseItem> RecentPurchases { get; set; } = new();
        public List<RecentExpenseItem> RecentExpenses { get; set; } = new();
        public List<PartyDueItem> TopCustomerDues { get; set; } = new();
        public List<PartyDueItem> TopSupplierDues { get; set; } = new();
    }

    public class DailySalesPoint
    {
        public DateTime Day { get; set; }
        public double Sales { get; set; }
        public double Collected { get; set; }
        public int Orders { get; set; }
    }

    public class MonthlySalesExpensePoint
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Label { get; set; } = string.Empty;
        public double Sales { get; set; }
        public double Expenses { get; set; }
    }

    public class RecentOrderItem
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double TotalAmount { get; set; }
        public double TotalPay { get; set; }
        public double TotalDue { get; set; }
    }

    public class TopProductItem
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Revenue { get; set; }
    }

    public class TopDsrItem
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Orders { get; set; }
        public double Sales { get; set; }
    }

    public class RecentReturnItem
    {
        public string Type { get; set; } = string.Empty;
        public int Id { get; set; }
        public string PartyName { get; set; } = string.Empty;
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }

    public class RecentCollectionItem
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public string Method { get; set; } = string.Empty;
    }

    public class LowStockItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public int StockQty { get; set; }
        public int ReOrderLevel { get; set; }
    }

    public class CategoryStockItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ProductCount { get; set; }
        public int StockQty { get; set; }
        public double StockValue { get; set; }
    }

    public class RecentPurchaseItem
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double TotalAmount { get; set; }
        public double TotalPay { get; set; }
        public double TotalDue { get; set; }
    }

    public class RecentExpenseItem
    {
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }

    public class PartyDueItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public double TotalDue { get; set; }
    }
}
