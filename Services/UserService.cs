using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class UserService : IUserLoginInfoService
    {
        private readonly BuildFactoryDbContext _db;
        private readonly IUserTypeService userTypeService;        
        public UserService(BuildFactoryDbContext db, IUserTypeService userTypeService)
        {
            _db = db;
            this.userTypeService = userTypeService;
        }

        public Task<UserLoginInfo?> GetCustomerInfoByCustomerId(long customerId)
        {
            return _db.UserLogins.FromSqlInterpolated
                (
                $@"SELECT uli.* FROM user_login_info uli
                    INNER JOIN customer c ON c.customer_login_id = uli.user_id
                    WHERE c.customer_id = {customerId}"
                ).Include(uli => uli.Customer).FirstOrDefaultAsync();
        }

        public async Task<bool> IsEmployee(long userId)
        {
            UserType userType = await userTypeService.GetUserTypeByUserId(userId);

            return await _db.UserTypes.FromSqlInterpolated(
                @$"SELECT ut.* FROM user_type ut
                    WHERE ut.user_type_name = 'Customer' AND ut.user_type_id = {userType.Id}"
                ).AnyAsync();
        }

        public async Task<bool> IsEmployee(string login)
        {
            UserLoginInfo loginInfo = await _db.UserLogins.FromSqlInterpolated(
                $@"SELECT uli.* FROM user_login_info uli
                    WHERE uli.email = {login} OR uli.username = {login}"
                ).Include(uli => uli.UserType).FirstAsync();
            return string.Compare(loginInfo.UserType!.TypeName, "Customer", StringComparison.OrdinalIgnoreCase) != 0;
        }

        public Task<bool> IsUserWithLoginAndPasswordExists(AuthenticationViewModel model)
        {
            return _db.UserLogins.FromSqlInterpolated(
                @$"SELECT * FROM user_login_info uli
                   WHERE uli.hashed_password = digest({model.Password}::bytea::text, 'sha256') AND (uli.username = {model.Login} OR uli.email = {model.Login})"
                ).AnyAsync();
        }

        public Task<bool> IsUserWithLoginAndPasswordExists(long userId, string login, string password)
        {
            return _db.UserLogins.FromSqlInterpolated(
                @$"SELECT * FROM user_login_info uli
                               WHERE uli.hashed_password = digest({password}::bytea::text, 'sha256') AND (uli.username = {login} OR uli.email = {login})
                    AND uli.user_id = {userId}"
                ).AnyAsync();
        }


        public Task<bool> IsUserWithTheSameDataExists(UserLoginInfo model)
        {
            return _db.UserLogins.FromSqlInterpolated(
                $@"SELECT uli.* FROM user_login_info uli
                   WHERE (uli.email = {model.Email} OR uli.username = {model.UserName}) AND uli.user_id <> {model.UserId}"
                ).AnyAsync();   
        }
        public async Task<bool> RegisterClient(AuthenticationViewModel model)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $@"CALL register_client(
                            {model.UserLoginInfo!.UserName}, 
                             {model.UserLoginInfo.Email}, 
                            {model.NewPassword}, 
                            {model.CustomerInfo!.FirstName}, 
                            {model.CustomerInfo.LastName}, 
                            {model.CustomerInfo.PhoneNumber}, 
                            {model.CustomerInfo.PostalCode}
                        )"
                    );
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> RegisterClient(AdministratorDataViewModel model)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $@"CALL register_client(
                            {model.RegisterLoginInfo!.UserName}, 
                             {model.RegisterLoginInfo!.Email}, 
                            {model.NewPassword}, 
                            {model.Customer!.FirstName}, 
                            {model.Customer!.LastName}, 
                            {model.Customer!.PhoneNumber}, 
                            {model.Customer!.PostalCode}
                        )"
                    );
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateUserPassword(long userId, string newPassword)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE user_login_info
                        SET hashed_password = {newPassword}::bytea
                        WHERE user_id = {userId}"
                    );
                return true;
            }
            catch(Exception)
            {
                return false;
            }
        }
    }
}
