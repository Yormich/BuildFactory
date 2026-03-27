using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;

namespace BuildFactory.Services
{
    public interface ICustomerService
    {
        public Task<bool> IsCustomerWithPhoneNumberExists(string phoneNumber, long customerId = 0);

        public Task<Customer> GetCustomerDataByLogin(string login);

        public Task<IQueryable<Customer>> GetActiveCustomers();

        public Task<IQueryable<Customer>> GetAllCustomers();

        public Task<bool> SetActiveStatusToCustomer(long customerId, CustomerStatus status);

        public Task<Customer?> GetCustomerById(long customerId);

        public Task<bool> UpdateClientInfo(CustomerDataViewModel model);
    }
}
