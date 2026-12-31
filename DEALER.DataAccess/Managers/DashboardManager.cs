using System.Globalization;

namespace DEALER.DataAccess
{
    /// <summary>
    /// Builds the live snapshot shown on the widget dashboard. Every query is
    /// read-only and based on the same tables / formulas the existing pages use.
    /// </summary>
    public class DashboardManager : BaseDataManager, IDashboardManager
    {
        public DashboardManager(DEALERContext model) : base(model)
        {
        }

        public async Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var ct = cancellationToken;
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var yesterday = today.AddDays(-1);
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var weekStart = today.AddDays(-6);
            var topProductsStart = today.AddDays(-29);
            var chartStart = monthStart.AddMonths(-5);

            var summary = new DashboardSummary { GeneratedAt = DateTime.Now };

            await LoadSalesAsync(summary, today, tomorrow, yesterday, monthStart, topProductsStart, ct);
            await LoadLedgerAsync(summary, today, tomorrow, ct);
            await LoadDuesAsync(summary, ct);
            await LoadInventoryAsync(summary, ct);
            await LoadPartiesAsync(summary, ct);
            await LoadChartsAsync(summary, weekStart, monthStart, chartStart, tomorrow, ct);

            return summary;
        }

        #region Sales, profit and expenses

        private async Task LoadSalesAsync(
            DashboardSummary summary,
            DateTime today,
            DateTime tomorrow,
            DateTime yesterday,
            DateTime monthStart,
            DateTime topProductsStart,
            CancellationToken ct)
        {
            summary.CompanyName = await _dbContext.CompanyInfos.AsNoTracking()
                .OrderBy(c => c.Id)
                .Select(c => c.Name)
                .FirstOrDefaultAsync(ct) ?? "DelarPoint";

            // All-time totals (one aggregate query).
            var allTime = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Orders = g.Count(),
                    Sales = g.Sum(o => (double?)o.TotalAmount) ?? 0
                })
                .FirstOrDefaultAsync(ct);

            if (allTime != null)
            {
                summary.TotalOrders = allTime.Orders;
                summary.TotalSales = allTime.Sales;
            }

            summary.RecentOrders = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.Date)
                .ThenByDescending(o => o.Id)
                .Take(8)
                .Select(o => new RecentOrderItem
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer.Name,
                    Date = o.Date,
                    TotalAmount = o.TotalAmount,
                    TotalPay = o.TotalPay,
                    TotalDue = o.TotalDue
                })
                .ToListAsync(ct);

            var todayOrders = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted && o.Date >= today && o.Date < tomorrow)
                .Select(o => new { o.TotalAmount })
                .ToListAsync(ct);

            summary.TodaySales = todayOrders.Sum(o => o.TotalAmount);
            summary.TodayOrders = todayOrders.Count;

            summary.YesterdaySales = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted && o.Date >= yesterday && o.Date < today)
                .SumAsync(o => (double?)o.TotalAmount, ct) ?? 0;

            var monthOrders = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted && o.Date >= monthStart && o.Date < tomorrow)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerId,
                    CustomerName = o.Customer.Name,
                    o.TotalAmount,
                    o.Discount,
                    o.Date
                })
                .ToListAsync(ct);

            summary.MonthSales = monthOrders.Sum(o => o.TotalAmount);
            summary.MonthOrders = monthOrders.Count;

            summary.TopDsrThisMonth = monthOrders
                .GroupBy(o => new { o.CustomerId, o.CustomerName })
                .Select(g => new TopDsrItem
                {
                    CustomerId = g.Key.CustomerId,
                    Name = g.Key.CustomerName,
                    Orders = g.Count(),
                    Sales = g.Sum(x => x.TotalAmount)
                })
                .OrderByDescending(x => x.Sales)
                .Take(5)
                .ToList();

            // Profit uses the same formula as ChartManager:
            // (Qty - ReturnQty) * (UnitPrice - BuyingPrice) - Order discount - expenses.
            var monthDetails = await (
                from d in _dbContext.OrderDetails.AsNoTracking()
                join o in _dbContext.Orders.AsNoTracking() on d.OrderId equals o.Id
                where !o.IsDeleted && o.Date >= monthStart && o.Date < tomorrow
                select new
                {
                    o.Id,
                    d.Quantity,
                    d.ReturnQuantity,
                    d.UnitPrice,
                    d.BuyingPrice
                }).ToListAsync(ct);

            var monthOrdersById = monthOrders.ToDictionary(o => o.Id);
            double monthGrossProfit = 0;
            double todayGrossProfit = 0;

            foreach (var group in monthDetails.GroupBy(d => d.Id))
            {
                if (!monthOrdersById.TryGetValue(group.Key, out var order))
                {
                    continue;
                }

                double margin = group.Sum(d =>
                    (d.Quantity - (d.ReturnQuantity ?? 0)) * (d.UnitPrice - d.BuyingPrice)) - order.Discount;

                monthGrossProfit += margin;

                if (order.Date >= today)
                {
                    todayGrossProfit += margin;
                }
            }

            var monthDailyExpenses = await _dbContext.DailyExpenses.AsNoTracking()
                .Where(e => !e.IsDeleted && e.Date >= monthStart && e.Date < tomorrow)
                .Select(e => new { e.Date, e.Amount })
                .ToListAsync(ct);

            var monthOtherExpenses = await _dbContext.Expenses.AsNoTracking()
                .Where(e => !e.IsDeleted && e.ExpenseDate >= monthStart && e.ExpenseDate < tomorrow)
                .Select(e => new { e.ExpenseDate, e.Amount })
                .ToListAsync(ct);

            summary.TodayExpense =
                monthDailyExpenses.Where(e => e.Date >= today && e.Date < tomorrow).Sum(e => e.Amount) +
                monthOtherExpenses.Where(e => e.ExpenseDate >= today && e.ExpenseDate < tomorrow).Sum(e => e.Amount);

            summary.MonthExpense = monthDailyExpenses.Sum(e => e.Amount) + monthOtherExpenses.Sum(e => e.Amount);
            summary.TodayProfit = todayGrossProfit - summary.TodayExpense;
            summary.MonthProfit = monthGrossProfit - summary.MonthExpense;

            // Top products of the last 30 days.
            var productSales = await (
                from d in _dbContext.OrderDetails.AsNoTracking()
                join o in _dbContext.Orders.AsNoTracking() on d.OrderId equals o.Id
                join p in _dbContext.Products.AsNoTracking() on d.ProductId equals p.Id
                where !o.IsDeleted && o.Date >= topProductsStart && o.Date < tomorrow
                select new
                {
                    ProductName = p.Name,
                    SizeName = p.ProductsSize != null ? p.ProductsSize.Name : string.Empty,
                    d.Quantity,
                    d.ReturnQuantity,
                    d.UnitPrice
                }).ToListAsync(ct);

            summary.TopProducts = productSales
                .GroupBy(x => new { x.ProductName, x.SizeName })
                .Select(g => new TopProductItem
                {
                    Name = string.IsNullOrWhiteSpace(g.Key.SizeName)
                        ? g.Key.ProductName
                        : $"{g.Key.ProductName} - {g.Key.SizeName}",
                    Quantity = g.Sum(x => x.Quantity - (x.ReturnQuantity ?? 0)),
                    Revenue = g.Sum(x => (x.Quantity - (x.ReturnQuantity ?? 0)) * x.UnitPrice)
                })
                .OrderByDescending(x => x.Revenue)
                .Take(5)
                .ToList();
        }

        #endregion

        #region Collections, ledger and recent activity

        private async Task LoadLedgerAsync(DashboardSummary summary, DateTime today, DateTime tomorrow, CancellationToken ct)
        {
            var todayCollections = await _dbContext.CustomerPaymentHistories.AsNoTracking()
                .Where(p => !p.IsDeleted && p.PaymentDate >= today && p.PaymentDate < tomorrow)
                .Select(p => p.AmountPaid)
                .ToListAsync(ct);

            summary.TodayCollected = todayCollections.Sum();
            summary.TodayCollections = todayCollections.Count(a => a > 0);

            summary.RecentCollections = await _dbContext.CustomerPaymentHistories.AsNoTracking()
                .Where(p => !p.IsDeleted && p.AmountPaid > 0)
                .OrderByDescending(p => p.PaymentDate)
                .ThenByDescending(p => p.Id)
                .Take(6)
                .Select(p => new RecentCollectionItem
                {
                    Id = p.Id,
                    CustomerName = p.Customer.Name,
                    Amount = p.AmountPaid,
                    Date = p.PaymentDate,
                    Method = p.PaymentMethod != null ? p.PaymentMethod.Name : string.Empty
                })
                .ToListAsync(ct);

            summary.CashBalance = await _dbContext.TransactionHistories.AsNoTracking()
                .Where(t => !t.IsDeleted)
                .OrderByDescending(t => t.Id)
                .Select(t => t.CurrentBalance ?? 0)
                .FirstOrDefaultAsync(ct);

            var todayTransactions = await _dbContext.TransactionHistories.AsNoTracking()
                .Where(t => !t.IsDeleted && t.Date >= today && t.Date < tomorrow)
                .Select(t => new { t.BalanceIn, t.BalanceOut })
                .ToListAsync(ct);

            summary.TodayCashIn = todayTransactions.Sum(t => t.BalanceIn ?? 0);
            summary.TodayCashOut = todayTransactions.Sum(t => t.BalanceOut ?? 0);

            summary.RecentPurchases = await _dbContext.Purchases.AsNoTracking()
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.Date)
                .ThenByDescending(p => p.Id)
                .Take(6)
                .Select(p => new RecentPurchaseItem
                {
                    Id = p.Id,
                    SupplierName = p.Supplier.Name,
                    Date = p.Date,
                    TotalAmount = p.TotalAmount,
                    TotalPay = p.TotalPay,
                    TotalDue = p.TotalDue
                })
                .ToListAsync(ct);

            var recentDailyExpenses = await _dbContext.DailyExpenses.AsNoTracking()
                .Where(e => !e.IsDeleted)
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.Id)
                .Take(6)
                .Select(e => new
                {
                    e.Description,
                    Category = e.DailyExpenseType.Name,
                    e.Amount,
                    e.Date
                })
                .ToListAsync(ct);

            var recentMonthlyExpenses = await _dbContext.Expenses.AsNoTracking()
                .Where(e => !e.IsDeleted)
                .OrderByDescending(e => e.ExpenseDate)
                .ThenByDescending(e => e.Id)
                .Take(6)
                .Select(e => new
                {
                    e.Description,
                    Category = e.ExpenseType.Name,
                    e.Amount,
                    e.ExpenseDate
                })
                .ToListAsync(ct);

            summary.RecentExpenses = recentDailyExpenses
                .Select(e => new RecentExpenseItem
                {
                    Title = string.IsNullOrWhiteSpace(e.Description) ? e.Category : e.Description,
                    Category = e.Category,
                    Amount = e.Amount,
                    Date = e.Date
                })
                .Concat(recentMonthlyExpenses.Select(e => new RecentExpenseItem
                {
                    Title = string.IsNullOrWhiteSpace(e.Description) ? e.Category : e.Description,
                    Category = e.Category,
                    Amount = e.Amount,
                    Date = e.ExpenseDate
                }))
                .OrderByDescending(e => e.Date)
                .Take(6)
                .ToList();

            var salesReturns = await _dbContext.CustomerProductReturns.AsNoTracking()
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .Take(6)
                .Select(r => new RecentReturnItem
                {
                    Type = "Sales return",
                    Id = r.Id,
                    PartyName = r.Customer.Name,
                    Amount = r.TotalAmount,
                    Date = r.Date
                })
                .ToListAsync(ct);

            var extraReturns = await _dbContext.ExtraReturnProducts.AsNoTracking()
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .Take(6)
                .Select(r => new RecentReturnItem
                {
                    Type = "Extra return",
                    Id = r.Id,
                    PartyName = r.Customer.Name,
                    Amount = r.TotalAmount,
                    Date = r.Date
                })
                .ToListAsync(ct);

            var damageReturns = await _dbContext.DamageProductReturns.AsNoTracking()
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .Take(6)
                .Select(r => new RecentReturnItem
                {
                    Type = "Damage return",
                    Id = r.Id,
                    PartyName = r.Customer.Name,
                    Amount = r.TotalAmount,
                    Date = r.Date
                })
                .ToListAsync(ct);

            summary.RecentReturns = salesReturns
                .Concat(extraReturns)
                .Concat(damageReturns)
                .OrderByDescending(r => r.Date)
                .Take(6)
                .ToList();
        }

        #endregion

        #region Receivable and payable dues

        private async Task LoadDuesAsync(DashboardSummary summary, CancellationToken ct)
        {
            // Latest non-deleted payment row per staff/DSR = current receivable.
            var lastCustomerPaymentIds = _dbContext.CustomerPaymentHistories
                .Where(p => !p.IsDeleted)
                .GroupBy(p => p.CustomerId)
                .Select(g => g.Max(x => x.Id));

            var lastCustomerDues = await _dbContext.CustomerPaymentHistories.AsNoTracking()
                .Where(p => !p.IsDeleted && lastCustomerPaymentIds.Contains(p.Id))
                .Select(p => new { p.CustomerId, p.TotalDueAfterPayment })
                .ToListAsync(ct);

            var customers = await _dbContext.Customers.AsNoTracking()
                .Select(c => new { c.Id, c.Name, c.Phone })
                .ToListAsync(ct);

            var customerDues = (
                from c in customers
                join d in lastCustomerDues on c.Id equals d.CustomerId
                where d.TotalDueAfterPayment > 0
                select new PartyDueItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone ?? string.Empty,
                    TotalDue = d.TotalDueAfterPayment
                })
                .OrderByDescending(x => x.TotalDue)
                .ToList();

            summary.ReceivableTotal = customerDues.Sum(x => x.TotalDue);
            summary.ReceivableCount = customerDues.Count;
            summary.TopCustomerDues = customerDues.Take(6).ToList();

            // Latest non-deleted payment row per supplier/company = current payable.
            var lastSupplierPaymentIds = _dbContext.SupplierPaymentHistories
                .Where(p => !p.IsDeleted)
                .GroupBy(p => p.SupplierId)
                .Select(g => g.Max(x => x.Id));

            var lastSupplierDues = await _dbContext.SupplierPaymentHistories.AsNoTracking()
                .Where(p => !p.IsDeleted && lastSupplierPaymentIds.Contains(p.Id))
                .Select(p => new { p.SupplierId, p.TotalDueAfterPayment })
                .ToListAsync(ct);

            var suppliers = await _dbContext.Suppliers.AsNoTracking()
                .Select(s => new { s.Id, s.Name, s.Phone })
                .ToListAsync(ct);

            var supplierDues = (
                from s in suppliers
                join d in lastSupplierDues on s.Id equals d.SupplierId
                where d.TotalDueAfterPayment > 0
                select new PartyDueItem
                {
                    Id = s.Id,
                    Name = s.Name,
                    Phone = s.Phone ?? string.Empty,
                    TotalDue = d.TotalDueAfterPayment
                })
                .OrderByDescending(x => x.TotalDue)
                .ToList();

            summary.PayableTotal = supplierDues.Sum(x => x.TotalDue);
            summary.PayableCount = supplierDues.Count;
            summary.TopSupplierDues = supplierDues.Take(6).ToList();
        }

        #endregion

        #region Inventory, damage stock and people counts

        private async Task LoadInventoryAsync(DashboardSummary summary, CancellationToken ct)
        {
            var products = await _dbContext.Products.AsNoTracking()
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    SizeName = p.ProductsSize != null ? p.ProductsSize.Name : string.Empty,
                    CategoryName = p.ProductCategory != null ? p.ProductCategory.Name : "Uncategorized",
                    SupplierName = p.Supplier != null ? p.Supplier.Name : string.Empty,
                    p.StockQty,
                    p.ReOrderLevel,
                    p.BuyingPrice,
                    p.SellingPrice
                })
                .ToListAsync(ct);

            summary.TotalProducts = products.Count;
            summary.TotalStockQty = products.Sum(p => p.StockQty);
            summary.StockValue = products.Sum(p => p.StockQty * p.BuyingPrice);
            summary.StockSellingValue = products.Sum(p => p.StockQty * p.SellingPrice);

            var lowStock = products
                .Where(p => p.StockQty <= p.ReOrderLevel)
                .OrderBy(p => p.StockQty)
                .ThenBy(p => p.Name)
                .ToList();

            summary.LowStockCount = lowStock.Count;
            summary.LowStockProducts = lowStock
                .Take(8)
                .Select(p => new LowStockItem
                {
                    ProductId = p.Id,
                    Name = string.IsNullOrWhiteSpace(p.SizeName) ? p.Name : $"{p.Name} - {p.SizeName}",
                    SupplierName = p.SupplierName ?? string.Empty,
                    StockQty = p.StockQty,
                    ReOrderLevel = p.ReOrderLevel
                })
                .ToList();

            summary.StockByCategory = products
                .GroupBy(p => string.IsNullOrWhiteSpace(p.CategoryName) ? "Uncategorized" : p.CategoryName)
                .Select(g => new CategoryStockItem
                {
                    CategoryName = g.Key,
                    ProductCount = g.Count(),
                    StockQty = g.Sum(p => p.StockQty),
                    StockValue = g.Sum(p => p.StockQty * p.BuyingPrice)
                })
                .OrderByDescending(x => x.StockValue)
                .Take(6)
                .ToList();

            var damageTotals = await _dbContext.DamageProducts.AsNoTracking()
                .Where(d => !d.IsReceived)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Count = g.Count(),
                    Quantity = g.Sum(d => d.Quantity),
                    Value = g.Sum(d => d.UnitPrice * d.Quantity)
                })
                .FirstOrDefaultAsync(ct);

            if (damageTotals != null)
            {
                summary.DamageStockCount = damageTotals.Count;
                summary.DamageStockQty = damageTotals.Quantity;
                summary.DamageStockValue = damageTotals.Value;
            }

            var pendingHandovers = await _dbContext.DamageProductHandovers.AsNoTracking()
                .Where(h => !h.IsReceived && !h.IsDeleted)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Count = g.Count(),
                    Value = g.Sum(h => h.TotalPrice)
                })
                .FirstOrDefaultAsync(ct);

            if (pendingHandovers != null)
            {
                summary.PendingHandoverCount = pendingHandovers.Count;
                summary.PendingHandoverValue = pendingHandovers.Value;
            }
        }

        private async Task LoadPartiesAsync(DashboardSummary summary, CancellationToken ct)
        {
            var staff = await _dbContext.Customers.AsNoTracking()
                .Select(c => new { c.IsDisable })
                .ToListAsync(ct);

            summary.TotalStaff = staff.Count;
            summary.ActiveStaff = staff.Count(c => !c.IsDisable);

            var suppliers = await _dbContext.Suppliers.AsNoTracking()
                .Select(s => new { s.IsDisable })
                .ToListAsync(ct);

            summary.TotalSuppliers = suppliers.Count;
            summary.ActiveSuppliers = suppliers.Count(s => !s.IsDisable);

            var users = await _dbContext.Users.AsNoTracking()
                .Select(u => new { u.IsDisable })
                .ToListAsync(ct);

            summary.TotalLoginUsers = users.Count;
            summary.ActiveLoginUsers = users.Count(u => !u.IsDisable);
        }

        #endregion

        #region Charts

        private async Task LoadChartsAsync(
            DashboardSummary summary,
            DateTime weekStart,
            DateTime monthStart,
            DateTime chartStart,
            DateTime tomorrow,
            CancellationToken ct)
        {
            var weekOrders = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted && o.Date >= weekStart && o.Date < tomorrow)
                .Select(o => new { o.Date, o.TotalAmount })
                .ToListAsync(ct);

            for (int i = 0; i < 7; i++)
            {
                var day = weekStart.AddDays(i);
                var dayOrders = weekOrders.Where(o => o.Date.Date == day).ToList();
                summary.SalesLast7.Add(new DailySalesPoint
                {
                    Day = day,
                    Sales = dayOrders.Sum(o => o.TotalAmount),
                    Orders = dayOrders.Count
                });
            }

            var salesByMonth = await _dbContext.Orders.AsNoTracking()
                .Where(o => !o.IsDeleted && o.Date >= chartStart && o.Date < tomorrow)
                .GroupBy(o => new { o.Date.Year, o.Date.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(o => o.TotalAmount)
                })
                .ToListAsync(ct);

            var dailyExpensesByMonth = await _dbContext.DailyExpenses.AsNoTracking()
                .Where(e => !e.IsDeleted && e.Date >= chartStart && e.Date < tomorrow)
                .GroupBy(e => new { e.Date.Year, e.Date.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(e => e.Amount)
                })
                .ToListAsync(ct);

            var otherExpensesByMonth = await _dbContext.Expenses.AsNoTracking()
                .Where(e => !e.IsDeleted && e.ExpenseDate >= chartStart && e.ExpenseDate < tomorrow)
                .GroupBy(e => new { e.ExpenseDate.Year, e.ExpenseDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(e => e.Amount)
                })
                .ToListAsync(ct);

            for (int i = 0; i < 6; i++)
            {
                var month = monthStart.AddMonths(i - 5);
                double sales = salesByMonth
                    .Where(x => x.Year == month.Year && x.Month == month.Month)
                    .Sum(x => x.Amount);

                double expenses =
                    dailyExpensesByMonth.Where(x => x.Year == month.Year && x.Month == month.Month).Sum(x => x.Amount) +
                    otherExpensesByMonth.Where(x => x.Year == month.Year && x.Month == month.Month).Sum(x => x.Amount);

                summary.MonthlySalesExpense.Add(new MonthlySalesExpensePoint
                {
                    Year = month.Year,
                    Month = month.Month,
                    Label = month.ToString("MMM", CultureInfo.InvariantCulture),
                    Sales = sales,
                    Expenses = expenses
                });
            }
        }

        #endregion
    }
}
