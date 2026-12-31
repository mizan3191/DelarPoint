using Microsoft.Extensions.DependencyInjection;

namespace DEALER.DataAccess
{
    public class ErrorLogManager : BaseDataManager, IErrorLogManager
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ErrorLogManager(DEALERContext context, IServiceScopeFactory scopeFactory) : base(context)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task EnsureErrorLogTableAsync()
        {
            const string createTableSql = """
                IF OBJECT_ID(N'[dbo].[ErrorLogs]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[ErrorLogs]
                    (
                        [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_ErrorLogs] PRIMARY KEY,
                        [Message] NVARCHAR(2000) NOT NULL,
                        [InnerException] NVARCHAR(4000) NULL,
                        [StackTrace] NVARCHAR(MAX) NULL,
                        [RequestPath] NVARCHAR(500) NULL,
                        [UserName] NVARCHAR(256) NULL,
                        [CreatedAt] DATETIME2 NOT NULL
                    );

                    CREATE INDEX [IX_ErrorLogs_CreatedAt]
                        ON [dbo].[ErrorLogs] ([CreatedAt]);
                END
                """;

            try
            {
                var exists = await _dbContext.Database
                    .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'[dbo].[ErrorLogs]', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]")
                    .FirstOrDefaultAsync() == 1;

                if (!exists)
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(createTableSql);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<List<ErrorLogListDTO>> GetRecentErrorLogsAsync(int take = 300)
        {
            try
            {
                return await _dbContext.ErrorLogs.AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Take(take)
                    .Select(x => new ErrorLogListDTO
                    {
                        Id = x.Id,
                        Message = x.Message,
                        InnerException = x.InnerException,
                        StackTrace = x.StackTrace,
                        RequestPath = x.RequestPath,
                        UserName = x.UserName,
                        CreatedAt = x.CreatedAt
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public void LogError(ErrorLog errorLog)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DEALERContext>();
                db.ErrorLogs.Add(errorLog);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task LogErrorAsync(ErrorLog errorLog)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DEALERContext>();
                db.ErrorLogs.Add(errorLog);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<bool> DeleteErrorLogAsync(int id)
        {
            try
            {
                var entity = await _dbContext.ErrorLogs.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                _dbContext.ErrorLogs.Remove(entity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<int> ClearErrorLogsAsync()
        {
            try
            {
                return await _dbContext.ErrorLogs.ExecuteDeleteAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
