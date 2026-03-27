using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;

namespace BuildFactory.Services
{
    public interface IUserLoginInfoService
    {
        public Task<bool> RegisterClient(AuthenticationViewModel model);

        public Task<bool> RegisterClient(AdministratorDataViewModel model);

        public Task<UserLoginInfo?> GetCustomerInfoByCustomerId(long customerId);

        public Task<bool> IsUserWithLoginAndPasswordExists(AuthenticationViewModel model);
        public Task<bool> IsUserWithLoginAndPasswordExists(long userId, string login, string password);

        public Task<bool> IsEmployee(long userId);

        public Task<bool> IsUserWithTheSameDataExists(UserLoginInfo model);

        public Task<bool> IsEmployee(string login);

        public Task<bool> UpdateUserPassword(long userId, string newPassword);
    }
}
