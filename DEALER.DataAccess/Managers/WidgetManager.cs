using System.Diagnostics;

namespace DEALER.DataAccess
{
    public class WidgetManager : IWidgetManager
    {
        private readonly DEALERContext _db;

        public WidgetManager(DEALERContext db)
        {
            _db = db;
        }

        public async Task EnsureWidgetsTableAsync()
        {
            const string createTableSql = """
                IF OBJECT_ID(N'[dbo].[Widgets]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Widgets]
                    (
                        [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Widgets] PRIMARY KEY,
                        [UserId] INT NOT NULL,
                        [WidgetComponentId] INT NOT NULL,
                        [WidgetType] INT NOT NULL,
                        [WidgetOrder] INT NOT NULL
                    );

                    CREATE UNIQUE INDEX [IX_Widgets_UserId_WidgetComponentId]
                        ON [dbo].[Widgets] ([UserId], [WidgetComponentId]);

                    CREATE INDEX [IX_Widgets_UserId_WidgetOrder]
                        ON [dbo].[Widgets] ([UserId], [WidgetOrder]);
                END
                """;

            var exists = await _db.Database
                .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'[dbo].[Widgets]', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]")
                .FirstOrDefaultAsync() == 1;

            if (!exists)
            {
                await _db.Database.ExecuteSqlRawAsync(createTableSql);
            }

            // First run (table just created) or a completely empty table:
            // make sure every existing user starts with their role defaults.
            if (!exists || !await _db.Widgets.AsNoTracking().AnyAsync())
            {
                await SeedMissingUserWidgetsAsync();
            }
        }

        public async Task<List<Widget>> GetUserWidgetsAsync(int userId)
        {
            return await _db.Widgets.AsNoTracking()
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WidgetOrder)
                .ThenBy(w => w.Id)
                .ToListAsync();
        }

        public Task<bool> IsAssignedAsync(int userId, WidgetComponents component)
        {
            return _db.Widgets.AsNoTracking()
                .AnyAsync(w => w.UserId == userId && w.WidgetComponentId == component);
        }

        public async Task<(Widget Widget, string Error)> AssignAsync(Widget widget)
        {
            if (widget == null)
            {
                return (null, "Widget data is missing.");
            }

            if (widget.UserId <= 0)
            {
                return (null, "Please select a user first.");
            }

            if (!Enum.IsDefined(typeof(WidgetComponents), widget.WidgetComponentId))
            {
                return (null, "The selected widget is not valid.");
            }

            if (!Enum.IsDefined(typeof(WidgetType), widget.WidgetType))
            {
                return (null, "The selected widget type is not valid.");
            }

            if (!await _db.Users.AnyAsync(u => u.Id == widget.UserId))
            {
                return (null, "Selected user was not found.");
            }

            if (await IsAssignedAsync(widget.UserId, widget.WidgetComponentId))
            {
                return (null, "Widget is already assigned to this user.");
            }

            int maxOrder = await _db.Widgets
                .Where(w => w.UserId == widget.UserId)
                .Select(w => (int?)w.WidgetOrder)
                .MaxAsync() ?? 0;

            widget.WidgetOrder = maxOrder + 1;
            _db.Widgets.Add(widget);

            try
            {
                await _db.SaveChangesAsync();
                return (widget, null);
            }
            catch (DbUpdateException ex)
            {
                Debug.WriteLine(ex);
                _db.Entry(widget).State = EntityState.Detached;
                return (null, "Widget could not be assigned. It may already exist for this user.");
            }
        }

        public async Task<bool> RemoveAsync(int id)
        {
            var entity = await _db.Widgets.FirstOrDefaultAsync(w => w.Id == id);
            if (entity == null)
            {
                return false;
            }

            int userId = entity.UserId;
            _db.Widgets.Remove(entity);
            await _db.SaveChangesAsync();
            await NormalizeOrderAsync(userId);
            return true;
        }

        public async Task<bool> MoveAsync(int id, int userId, string direction)
        {
            var items = await _db.Widgets
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WidgetOrder)
                .ThenBy(w => w.Id)
                .ToListAsync();

            int index = items.FindIndex(w => w.Id == id);
            if (index < 0)
            {
                return false;
            }

            bool moveUp = string.Equals(direction, "up", StringComparison.OrdinalIgnoreCase);
            int swapIndex = moveUp ? index - 1 : index + 1;
            if (swapIndex < 0 || swapIndex >= items.Count)
            {
                return false;
            }

            (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
            for (int i = 0; i < items.Count; i++)
            {
                items[i].WidgetOrder = i + 1;
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task ResetUserWidgetsAsync(int userId, string roleName)
        {
            var existing = await _db.Widgets.Where(w => w.UserId == userId).ToListAsync();
            if (existing.Count > 0)
            {
                _db.Widgets.RemoveRange(existing);
            }

            int order = 1;
            foreach (var (component, type) in WidgetExtensions.GetRoleDefaults(roleName))
            {
                _db.Widgets.Add(new Widget
                {
                    UserId = userId,
                    WidgetComponentId = component,
                    WidgetType = type,
                    WidgetOrder = order++
                });
            }

            await _db.SaveChangesAsync();
        }

        private async Task SeedMissingUserWidgetsAsync()
        {
            var users = await _db.Users.AsNoTracking()
                .Select(u => new { u.Id, u.UserRole })
                .ToListAsync();

            var assignedUserIds = await _db.Widgets.AsNoTracking()
                .Select(w => w.UserId)
                .Distinct()
                .ToListAsync();

            var assigned = assignedUserIds.ToHashSet();
            foreach (var user in users.Where(u => !assigned.Contains(u.Id)))
            {
                int order = 1;
                foreach (var (component, type) in WidgetExtensions.GetRoleDefaults(user.UserRole.ToString()))
                {
                    _db.Widgets.Add(new Widget
                    {
                        UserId = user.Id,
                        WidgetComponentId = component,
                        WidgetType = type,
                        WidgetOrder = order++
                    });
                }
            }

            await _db.SaveChangesAsync();
        }

        private async Task NormalizeOrderAsync(int userId)
        {
            var items = await _db.Widgets
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WidgetOrder)
                .ThenBy(w => w.Id)
                .ToListAsync();

            for (int i = 0; i < items.Count; i++)
            {
                items[i].WidgetOrder = i + 1;
            }

            await _db.SaveChangesAsync();
        }
    }
}
