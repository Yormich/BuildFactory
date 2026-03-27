
using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly BuildFactoryDbContext _db;

        public CustomerService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public Task<Customer?> GetCustomerById(long customerId)
        {
            return _db.Customers.FromSqlInterpolated
                (
                $@"SELECT c.* FROM customer c
                    WHERE c.customer_id = {customerId}"
                ).Include(c => c.ConstructionApplications)
                .ThenInclude(ca => ca.BuildingPermit)
                .ThenInclude(bp => bp!.BuildingArea)
                
                .Include(c => c.ConstructionApplications)
                .ThenInclude(ca => ca.BuildingPermit)
                .ThenInclude(bp => bp!.BuildingType)

                .FirstOrDefaultAsync();
        }

        public Task<Customer> GetCustomerDataByLogin(string login)
        {
            return _db.Customers.FromSqlInterpolated
                (
                @$"SELECT c.* FROM user_login_info uli
                    INNER JOIN customer c ON c.customer_login_id = uli.user_id
                    WHERE uli.email = {login} OR uli.username = {login}"
                ).Include(c => c.UserLoginInfo).ThenInclude(uli => uli!.UserType).FirstAsync();
        }

        public Task<IQueryable<Customer>> GetActiveCustomers()
        {
            return Task.FromResult
                (
                    _db.Customers.FromSqlInterpolated
                    (
                        $@"SELECT c.* FROM customer c WHERE c.status = 'ACTIVE'::customer_status"
                    ).Include(c => c.ConstructionApplications).AsQueryable()
                );
        }

        public Task<bool> IsCustomerWithPhoneNumberExists(string phoneNumber, long customerId = 0)
        {
            return _db.Customers.FromSqlInterpolated(
                $@"SELECT c.* FROM customer c
                   WHERE c.phone_number = {phoneNumber} AND c.customer_id <> {customerId}"
                ).AnyAsync();
        }

        public async Task<bool> UpdateClientInfo(CustomerDataViewModel model)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"CALL update_client_info(
                        p_user_id := {model.LoginInfo!.UserId}::BIGINT,
                        p_new_username := {model.LoginInfo!.UserName},
                        p_new_email := {model.LoginInfo!.Email},
                        p_first_name := {model.CustomerData!.FirstName},
                        p_last_name := {model.CustomerData!.LastName},
                        p_phone_number := {model.CustomerData!.PhoneNumber},
                        p_postal_code := {model.CustomerData!.PostalCode},
                        p_status := {model.CustomerData.Status},
                        p_new_password := {(string.IsNullOrWhiteSpace(model.NewPassword) ? (string?)null : model.NewPassword)}
                    )"
                    );
                return true;
            }
            catch(Exception)
            {
                return false;
            }
        }

        public Task<IQueryable<Customer>> GetAllCustomers()
        {
            return Task.FromResult
                (
                _db.Customers.FromSqlInterpolated
                    (
                    $@"SELECT c.* FROM customer c"
                    ).AsQueryable()
                );
        }

        public async Task<bool> SetActiveStatusToCustomer(long customerId, CustomerStatus status)
        {
            try
            {
                string pgName = UtilityFunctions.GetEnumPgName(status);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE customer
                        SET status = {pgName}::customer_status
                        WHERE customer_id = {customerId}"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return false;
            }
        }
    }
}
