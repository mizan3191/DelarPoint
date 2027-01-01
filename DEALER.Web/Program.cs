using DEALER.DataAccess;
using DEALER.Web;
using DEALER.Web.Components;
using DEALER.Web.Logging;
using DEALER.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using QuestPDF.Infrastructure;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token";
        options.LoginPath = "/login";
        options.Cookie.MaxAge = TimeSpan.FromMinutes(180);
        options.AccessDeniedPath = "/access-denied";
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Blazor Server keeps one scoped DEALERContext per circuit, but several components on the
// same page (the page itself, its header component, the nav menu, ...) run their own queries
// while another one is still enumerating. EF Core rejects that with "A second operation was
// started on this context instance" / "already an open DataReader". Registering a context
// factory lets those components open their own short-lived context instead of sharing the
// circuit-scoped one.
builder.Services.AddDbContextFactory<DEALERContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BoniyadiDb"),
        sql => sql.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(2),
            errorNumbersToAdd: null)));

builder.Services.AddScoped<DEALERContext>(sp =>
    sp.GetRequiredService<IDbContextFactory<DEALERContext>>().CreateDbContext());


builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddRadzenComponents();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

#region Services

builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<IAccount, AccountManager>();
builder.Services.AddScoped<ICustomer, CustomerManager>();
builder.Services.AddScoped<IProduct, ProductManager>();
builder.Services.AddScoped<IOrder, OrderManager>();
builder.Services.AddScoped<IReportServices, ReportServices>();
builder.Services.AddScoped<ICompany, CompanyManager>();
builder.Services.AddScoped<ISupplier, SupplierManager>();
builder.Services.AddScoped<IPurchase, PurchaseManager>();
builder.Services.AddScoped<IChart, ChartManager>();
builder.Services.AddScoped<IProductReturn, ProductReturnManager>();
builder.Services.AddScoped<IProductCategory, ProductCategoryManager>();
builder.Services.AddScoped<IExpense, ExpenseManager>();
builder.Services.AddScoped<IPreOrder, PreOrderManager>();
builder.Services.AddScoped<ILookup, LookupManager>();
builder.Services.AddScoped<IDamageProductReturns, DamageProductReturnsManager>();
builder.Services.AddScoped<ISRDiscount, SRDiscountManager>();
builder.Services.AddScoped<ISRPaymentHistory, SRPaymentHistoryManager>();
builder.Services.AddScoped<IDSRShopDue, DSRShopDueManager>();
builder.Services.AddScoped<IDSRShopPaymentHistory, DSRShopPaymentHistoryManager>();
builder.Services.AddScoped<IDamageProduct, DamageProductManager>();
builder.Services.AddScoped<IDailyExpense, DailyExpenseManager>();
builder.Services.AddScoped<IOrderPaymentHistory, OrderPaymentHistoryManager>();
builder.Services.AddScoped<IDamageProductHandover, DamageProductHandoverManager>();
builder.Services.AddScoped<IDamageProductHandoverPaymentHistory, DamageProductHandoverPaymentHistoryManager>();
builder.Services.AddScoped<IExtraReturnProduct, ExtraReturnProductManager>();



builder.Services.AddScoped<IDashboardManager, DashboardManager>();
builder.Services.AddScoped<IWidgetManager, WidgetManager>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IErrorLogManager, ErrorLogManager>();
builder.Services.AddScoped<IErrorLogger, DbErrorLogger>();

// Persists framework-logged errors (unhandled Blazor circuit / request exceptions)
// into dbo.ErrorLogs automatically.
builder.Services.AddSingleton<ILoggerProvider, DbErrorLogProvider>();

builder.Services.AddScoped<IDatabaseBackupManager, DatabaseBackupManager>();
builder.Services.AddScoped<ILicense, LicenseManager>();

// Shared state for the Database Backup confirmation dialog. The dialog is rendered
// at the layout root (outside the sidebar's scroll container) so it always covers
// the whole viewport — see Services/BackupModalState.cs.
builder.Services.AddScoped<BackupModalState>();
#endregion Services

QuestPDF.Settings.License = LicenseType.Community;
// Bengali text is rendered with the "Nirmala UI" font (see PdfFonts). Do not throw
// if a machine lacks a glyph; fall back gracefully instead of failing the export.
QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;

builder.Services.AddServerSideBlazor().AddCircuitOptions(options => {
    options.DetailedErrors = true;
});

var app = builder.Build();

// DelarPoint has no EF migrations. Make sure the per-user widget table exists
// and seed role defaults the first time the app starts against a database.
using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<IWidgetManager>().EnsureWidgetsTableAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Unable to initialize the dashboard widgets table.");
    }

    try
    {
        await scope.ServiceProvider.GetRequiredService<IErrorLogManager>().EnsureErrorLogTableAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Unable to initialize the error log table.");
    }
}


app.MapGet("/api/backup/download", async (IDatabaseBackupManager backupManager) =>
{
    var zipBytes = await backupManager.CreateBackupZipAsync();
    var fileName = $"database_backup_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
    return Results.File(zipBytes, "application/zip", fileName);
}).RequireAuthorization();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();