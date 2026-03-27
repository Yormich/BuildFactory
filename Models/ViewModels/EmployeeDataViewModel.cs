using BuildFactory.Models.DatabaseModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace BuildFactory.Models.ViewModels
{
    public class EmployeeDataViewModel : UserViewModel
    {
        public Employee? EmployeeData { get; set; }

        public static async Task<EmployeeDataViewModel> CreateUser(ClaimHelper helper, IMemoryCache cache, IEmployeeService employeeService)
        {
            var userActionsTask = UtilityFunctions.CreateUserActionsList(helper.GetClaimValue(ClaimTypes.Role), cache);
            var employeeDataTask = employeeService.GetEmployeeDataByLogin(helper.GetClaimValue(ClaimTypes.Email));

            EmployeeDataViewModel employee = new()
            {
                Actions = await userActionsTask,
                EmployeeData = await employeeDataTask
            };
            employee.LoginInfo = employee.EmployeeData.WorkerLoginInfo;
            return employee;
        }
    }
}
