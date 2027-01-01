using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IO.Compression;

namespace DEALER.DataAccess
{
    /// <summary>
    /// Creates a full SQL Server backup, zips it and returns the zip bytes.
    /// Single implementation used by both the backup modal and GET /api/backup/download.
    /// When BackupSettings:BackupRootPath is configured, a copy of the zip is also kept in
    /// {BackupRootPath}\yyyy-MM-dd\. The temporary .bak is always removed.
    /// </summary>
    public class DatabaseBackupManager : IDatabaseBackupManager
    {
        private readonly string _connectionString;
        private readonly string _dbName;
        private readonly string? _backupRootPath;
        private readonly ILogger<DatabaseBackupManager>? _logger;

        public DatabaseBackupManager(IConfiguration config, ILogger<DatabaseBackupManager>? logger = null)
        {
            _logger = logger;

            // Same connection string key the DbContext uses (appsettings: ConnectionStrings:BoniyadiDb).
            _connectionString = config.GetConnectionString("BoniyadiDb")
                ?? throw new InvalidOperationException("Connection string 'BoniyadiDb' is not configured.");

            _dbName = new SqlConnectionStringBuilder(_connectionString).InitialCatalog;
            if (string.IsNullOrWhiteSpace(_dbName))
            {
                throw new InvalidOperationException("Connection string 'BoniyadiDb' has no database name.");
            }

            _backupRootPath = config["BackupSettings:BackupRootPath"];
        }

        public async Task<byte[]> CreateBackupZipAsync()
        {
            // Unique folder per run: two backups can never overwrite each other's .bak / .zip.
            var tempFolder = Path.Combine(Path.GetTempPath(), "DelarPointBackup", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempFolder);

            try
            {
                var timestamp = DateTime.Now;
                var bakFileName = $"{_dbName}_{timestamp:yyyyMMdd_HHmmss}.bak";
                var bakFilePath = Path.Combine(tempFolder, bakFileName);

                var backupSql = $@"
                BACKUP DATABASE {QuoteIdentifier(_dbName)}
                TO DISK = N'{EscapeSqlLiteral(bakFilePath)}'
                WITH FORMAT, INIT,
                NAME = N'{EscapeSqlLiteral(_dbName)}-Full Backup',
                SKIP, NOREWIND, NOUNLOAD, STATS = 10";

                await using (var conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    await using var cmd = new SqlCommand(backupSql, conn) { CommandTimeout = 600 };
                    await cmd.ExecuteNonQueryAsync();
                }

                var zipFileName = $"{_dbName}_backup_{timestamp:yyyyMMdd_HHmmss}.zip";
                var zipFilePath = Path.Combine(tempFolder, zipFileName);
                using (var zip = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    zip.CreateEntryFromFile(bakFilePath, bakFileName, CompressionLevel.Optimal);
                }

                ArchiveZipCopy(zipFilePath, zipFileName, timestamp);

                return await File.ReadAllBytesAsync(zipFilePath);
            }
            finally
            {
                // Cleanup always runs, even when the backup fails, and never hides the real error.
                TryDeleteDirectory(tempFolder);
            }
        }

        /// <summary>
        /// Keeps a copy of the zip in {BackupRootPath}\yyyy-MM-dd\. A failure here must not break
        /// the download — it is only logged.
        /// </summary>
        private void ArchiveZipCopy(string zipFilePath, string zipFileName, DateTime timestamp)
        {
            if (string.IsNullOrWhiteSpace(_backupRootPath))
            {
                return;
            }

            try
            {
                var dateFolder = Path.Combine(_backupRootPath, timestamp.ToString("yyyy-MM-dd"));
                Directory.CreateDirectory(dateFolder);

                var targetPath = GetUniquePath(Path.Combine(dateFolder, zipFileName));
                File.Copy(zipFilePath, targetPath, overwrite: false);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Backup zip could not be archived to {BackupRootPath}.", _backupRootPath);
            }
        }

        private static string GetUniquePath(string path)
        {
            if (!File.Exists(path))
            {
                return path;
            }

            var directory = Path.GetDirectoryName(path)!;
            var name = Path.GetFileNameWithoutExtension(path);
            var extension = Path.GetExtension(path);

            for (var i = 1; ; i++)
            {
                var candidate = Path.Combine(directory, $"{name}_{i}{extension}");
                if (!File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        private static string QuoteIdentifier(string name) => $"[{name.Replace("]", "]]")}]";

        private static string EscapeSqlLiteral(string value) => value.Replace("'", "''");

        private static void TryDeleteDirectory(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive: true);
                }
            }
            catch
            {
                // Temp cleanup must never mask the result of the backup itself.
            }
        }
    }
}
