namespace DEALER.DataAccess
{
    public class AccountManager : BaseDataManager, IAccount
    {
        public AccountManager(DEALERContext model) : base(model)
        {
        }

        public int CreateUser(User user)
        {
            user.Password = EncryptPassword(user.Password);
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            // Give every new login account the default dashboard widgets for its role.
            try
            {
                int order = 1;
                foreach (var (component, type) in WidgetExtensions.GetRoleDefaults(user.UserRole.ToString()))
                {
                    _dbContext.Widgets.Add(new Widget
                    {
                        UserId = user.Id,
                        WidgetComponentId = component,
                        WidgetType = type,
                        WidgetOrder = order++
                    });
                }

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            return user.Id;

        }

        public bool UpdateUser(User appUserData)
        {
            return AddUpdateEntity(appUserData);
        }

        public bool DeleteUser(int id)
        {
            return RemoveEntity<User>(id);
        }

        public User GetLoginUser(LoginModel loginModel)
        {
            if (loginModel == null || string.IsNullOrWhiteSpace(loginModel.UserName))
            {
                return null;
            }

            // Look the user up by name first, then verify the password in constant time.
            // (The old code compared hashes inside the SQL WHERE clause and used "==".)
            var entity = _dbContext.Users
                .FirstOrDefault(x => x.UserName == loginModel.UserName && x.IsDisable == false);

            if (entity == null || !VerifyPassword(loginModel.Password, entity.Password))
            {
                return null;
            }

            // Transparent upgrade: a legacy global-salt hash is replaced with a per-user
            // PBKDF2 hash the first time the user logs in successfully.
            if (IsLegacyPasswordHash(entity.Password))
            {
                try
                {
                    entity.Password = EncryptPassword(loginModel.Password);
                    _dbContext.SaveChanges();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                }
            }

            return entity;
        }

        public User GetUser(int id)
        {
            return FindEntity<User>(id);
        }

        public IList<AppUsersDTO> GetUsers()
        {

            return (from A in _dbContext.Users
                    select new AppUsersDTO
                    {
                        Id = A.Id,
                        UserName = A.UserName,
                        Name = A.Name,
                        Email = A.Email,
                        Role = A.UserRole
                    }).ToList();
        }

        public User CheckForExistingAppUserId(string loginId)
        {
            return GetEntityFirstRowData<User>(x => x.UserName.ToUpper() == loginId.ToUpper());
        }
    }
}