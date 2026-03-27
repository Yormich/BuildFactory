using BuildFactory.Models.DatabaseModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace BuildFactory.Models.ViewModels
{
    public class CustomerDataViewModel : UserViewModel
    {
        public List<ConstructionApplication>? ConstructionApplications { get; set; }

        public ConstructionApplication? ConstructionApplication { get; set; }

        public List<BuildingArea>? BuildingAreas { get; set; }

        public BuildingArea? BuildingArea { get; set; }

        public List<BuildingPermit>? BuildingPermits { get; set; }

        public List<PaymentTransaction>? PaymentTransactions { get; set; }

        public Customer? CustomerData { get; set; }

        public static async Task<CustomerDataViewModel> CreateUser(ClaimHelper helper, IMemoryCache cache, ICustomerService customerService)
        {
            var userActionsTask = UtilityFunctions.CreateUserActionsList(helper.GetClaimValue(ClaimTypes.Role), cache);
            var customerDataTask = customerService.GetCustomerDataByLogin(helper.GetClaimValue(ClaimTypes.Email));

            CustomerDataViewModel customer = new()
            {
                Actions = await userActionsTask,
                CustomerData = await customerDataTask
            };
            customer.LoginInfo = customer.CustomerData.UserLoginInfo;
            return customer;
        }
    }
}
