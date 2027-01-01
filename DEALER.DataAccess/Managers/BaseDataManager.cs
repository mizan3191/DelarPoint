using System.Security.Cryptography;
using System.Text;

namespace DEALER.DataAccess
{
    public abstract class BaseDataManager
    {
        protected DEALERContext _dbContext;

        public BaseDataManager(DEALERContext model)
        {
            _dbContext = model;
        }


        #region APIs

        protected T FindEntity<T>(int primaryKey) where T : class
        {
            try
            {
                return _dbContext.Set<T>().Find(primaryKey);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected T GetEntityFirstRowData<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            try
            {
                return _dbContext.Set<T>().Where(predicate).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected T GetEntityLastRowData<T>(Func<T, bool> predicate) where T : class
        {
            try
            {
                return _dbContext.Set<T>().LastOrDefault(predicate);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected bool GetEntityAny<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            try
            {
                return _dbContext.Set<T>().Where(predicate).Any();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected IList<T> GetEntityListData<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            try
            {
                return _dbContext.Set<T>().Where(predicate).ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected IList<T> GetEntityListData<T>() where T : class
        {
            try
            {
                return _dbContext.Set<T>().ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected T GetRowData<T>(string interpolatedStoredProc) where T : class
        {
            try
            {
                return _dbContext.Set<T>().FromSqlRaw(interpolatedStoredProc).AsEnumerable().FirstOrDefault();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected IList<T> GetLookupCollection<T>() where T : class
        {
            try
            {
                return _dbContext.Set<T>().AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected IList<T> GetListData<T>(string interpolatedStoredProc) where T : class
        {
            try
            {
                return _dbContext.Set<T>().FromSqlRaw(interpolatedStoredProc).AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                throw;
            }
        }

        protected async Task<bool> ExecuteSqlAsync(string interpolatedStoredProc)
        {
            try
            {
                await _dbContext.Database.ExecuteSqlRawAsync(interpolatedStoredProc);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected bool MarkedForDelete(string interpolatedStoredProc)
        {
            try
            {
                _dbContext.Database.ExecuteSqlRaw(interpolatedStoredProc);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected bool RemoveEntity<T>(int id) where T : class
        {
            try
            {
                var entity = _dbContext.Set<T>().Find(id);
                _dbContext.Remove<T>(entity);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected async Task<bool> AddUpdateEntityAsync<T>(T entity, bool keepDettached = true) where T : class
        {
            try
            {
                if (_dbContext.Entry<T>(entity).IsKeySet)
                    _dbContext.Update<T>(entity);
                else
                    _dbContext.Add<T>(entity);

                await _dbContext.SaveChangesAsync();

                if (keepDettached)
                {
                    _dbContext.Entry<T>(entity).State = EntityState.Detached;
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected bool AddUpdateEntity<T>(T entity, bool keepDettached = true) where T : class
        {
            try
            {
                if (_dbContext.Entry<T>(entity).IsKeySet)
                    _dbContext.Update<T>(entity);
                else
                    _dbContext.Add<T>(entity);

                _dbContext.SaveChanges();

                if (keepDettached)
                {
                    _dbContext.Entry<T>(entity).State = EntityState.Detached;
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        protected bool AddUpdateRange<T>(List<T> entities, bool keepDettached = true) where T : class
        {
            try
            {
                _dbContext.AddRange(entities);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }
        #endregion

        public void BalanceInTransactionHistories(int id, double amount)
        {
            if (amount == 0 || id <= 0)
                return;

            var subsequentTransactions = _dbContext.TransactionHistories
                .Where(p => p.Id > id)
                .OrderBy(p => p.Id)
                .ToList();

            foreach (var transaction in subsequentTransactions)
            {
                transaction.CurrentBalance += amount;
            }

            _dbContext.SaveChanges();
        }

        public void BalanceOutTransactionHistories(int id, double amount)
        {
            if (amount == 0 || id <= 0)
                return;

            var subsequentTransactions = _dbContext.TransactionHistories
                .Where(p => p.Id > id)
                .OrderBy(p => p.Id)
                .ToList();

            foreach (var transaction in subsequentTransactions)
            {
                transaction.CurrentBalance -= amount;
            }

            _dbContext.SaveChanges();
        }

        // ---------------------------------------------------------------------------------
        // Password hashing
        //
        // Legacy hashes: Base64(SHA256(password + Base64("BeratenSoftware"))) — every user
        // shares the same global salt, so a leaked hash is cheap to crack. New hashes use
        // PBKDF2-HMAC-SHA256 with a random per-user salt, stored as:
        //     pbkdf2$<iterations>$<base64 salt>$<base64 hash>
        // VerifyPassword accepts both formats, so existing users keep working and are
        // upgraded transparently on their next successful login (see AccountManager).
        // ---------------------------------------------------------------------------------

        private const string Pbkdf2Prefix = "pbkdf2$";
        private const int Pbkdf2Iterations = 100_000;
        private const int Pbkdf2SaltSize = 16;
        private const int Pbkdf2HashSize = 32;

        public string EncryptPassword(string password)
        {
            if (password == null)
            {
                password = string.Empty;
            }

            byte[] salt = RandomNumberGenerator.GetBytes(Pbkdf2SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Pbkdf2Iterations,
                HashAlgorithmName.SHA256,
                Pbkdf2HashSize);

            return Pbkdf2Prefix + Pbkdf2Iterations + "$"
                 + Convert.ToBase64String(salt) + "$"
                 + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Returns true when <paramref name="password"/> matches a stored hash. Supports both
        /// the new PBKDF2 format and the legacy salted-SHA256 format.
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            password ??= string.Empty;

            if (storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
            {
                try
                {
                    var parts = storedHash.Split('$');
                    if (parts.Length != 4)
                    {
                        return false;
                    }

                    int iterations = int.Parse(parts[1]);
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expected = Convert.FromBase64String(parts[3]);

                    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                        Encoding.UTF8.GetBytes(password),
                        salt,
                        iterations,
                        HashAlgorithmName.SHA256,
                        expected.Length);

                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch
                {
                    return false;
                }
            }

            // Legacy format (global salt + SHA256).
            return string.Equals(EncryptPasswordLegacy(password), storedHash, StringComparison.Ordinal);
        }

        /// <summary>True when the stored hash still uses the weak legacy format.</summary>
        public bool IsLegacyPasswordHash(string storedHash)
        {
            return !string.IsNullOrEmpty(storedHash)
                && !storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal);
        }

        /// <summary>The original global-salt SHA256 scheme, kept only for verifying old hashes.</summary>
        public string EncryptPasswordLegacy(string password)
        {
            byte[] userBytes = ASCIIEncoding.ASCII.GetBytes("BeratenSoftware");
            string salt = Convert.ToBase64String(userBytes);
            string saltAndPwd = string.Concat(password, salt);

            using SHA256 sha256hasher = SHA256.Create();
            byte[] hashedDataBytes = sha256hasher.ComputeHash(Encoding.UTF8.GetBytes(saltAndPwd));
            return Convert.ToBase64String(hashedDataBytes);
        }
    }
}
