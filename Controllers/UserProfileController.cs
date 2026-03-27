using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace BuildFactory.Controllers
{
    public class UserProfileController : Controller
    {
        private readonly IMemoryCache cache;
        private readonly ClaimHelper claimHelper;
        private readonly IUserLoginInfoService userLoginInfoService;
        private readonly IUserTypeService userTypeService;

        private readonly IEmployeeService employeeService;
        private readonly ICustomerService customerService;

        public UserProfileController(IMemoryCache cache, ClaimHelper helper, IUserLoginInfoService loginService, IUserTypeService typeService,
            IEmployeeService employeeService, ICustomerService customerService)
        {
            this.cache = cache;
            this.claimHelper = helper;
            this.userLoginInfoService = loginService;
            this.userTypeService = typeService;
            this.employeeService = employeeService;
            this.customerService = customerService;
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> UserProfile()
        {
            bool isEmployee = await userLoginInfoService.IsEmployee(claimHelper.GetClaimValue(ClaimTypes.Email));
            return RedirectToAction($"{(isEmployee ? "Employee" : "Customer" )}PersonalData");
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        [ActionMapper("CustomerPersonalData", "UserProfile", "Personal Data")]
        public async Task<IActionResult> CustomerPersonalData()
        {
            CustomerDataViewModel customerData = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);

            customerData.ActiveAction = "CustomerPersonalData";

            return View(customerData);
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateCustomer([FromForm] CustomerDataViewModel model)
        {

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                bool isNewPasswordValid = ModelState.TryGetValue("NewPassword", out var newPasswordState) &&
newPasswordState.ValidationState == ModelValidationState.Valid;
                bool isOldPasswordValid = ModelState.TryGetValue("RepeatedPassword", out var repeatedPasswordState) &&
                    repeatedPasswordState.ValidationState == ModelValidationState.Valid;
                if (!isNewPasswordValid || !isOldPasswordValid)
                {
                    ModelState.AddModelError("RepeatedPassword", ModelState["RepeatedPassword"]?.Errors.FirstOrDefault()?.ErrorMessage ?? string.Empty);
                    ModelState.AddModelError("NewPassword", ModelState["NewPassword"]?.Errors.FirstOrDefault()?.ErrorMessage ?? string.Empty);
                }

                if (!(await userLoginInfoService.IsUserWithLoginAndPasswordExists(Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.PrimarySid)),
claimHelper.GetClaimValue(ClaimTypes.Email),
model.RepeatedPassword)))
                {
                    ModelState.AddModelError("RepeatedPassword", "Password doesn't match with the old one");
                }
            }

            if (await userLoginInfoService.IsUserWithTheSameDataExists(model.LoginInfo!))
            {
                ModelState.AddModelError("LoginInfo.Email", "User with the same username or email already exists");
                ModelState.AddModelError("LoginInfo.UserName", "User with the same username or email already exists");
            }

            if (await customerService.IsCustomerWithPhoneNumberExists(model.CustomerData!.PhoneNumber, model.CustomerData!.CustomerId))
            {
                ModelState.AddModelError("CustomerData.PhoneNumber", "Customer with the same phone number already exists");
            }

            if (!ModelState.IsValid)
            {
                model.Actions = await UtilityFunctions.CreateUserActionsList(ClaimTypes.Role, cache);
                return View("CustomerPersonalData", model);
            }

            Response.StatusCode = await customerService.UpdateClientInfo(model) ? 200 : 500;

            return RedirectToAction("UserProfile", "UserProfile");
        }

        [HttpGet]
        [Authorize(Roles = "Salesman, Foreman, Construction Administrator")]
        [ActionMapper("EmployeePersonalData", "UserProfile", "Personal Data")]
        public async Task<IActionResult> EmployeePersonalData()
        {
            EmployeeDataViewModel employeeData = await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService);

            employeeData.ActiveAction = "EmployeePersonalData";

            return View(employeeData);
        }

        [HttpPost]
        [Authorize(Roles = "Salesman, Foreman, Construction Administrator")]
        public async Task<IActionResult> UpdateEmployeePassword([FromForm] EmployeeDataViewModel model)
        {
            bool isNewPasswordValid = ModelState.TryGetValue("NewPassword", out var newPasswordState) &&
                newPasswordState.ValidationState == ModelValidationState.Valid;
            bool isOldPasswordValid = ModelState.TryGetValue("RepeatedPassword", out var repeatedPasswordState) &&
                repeatedPasswordState.ValidationState == ModelValidationState.Valid;

            if (!isNewPasswordValid || !isOldPasswordValid)
            {
                model = await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService);
                ModelState.AddModelError("RepeatedPassword", ModelState["RepeatedPassword"]?.Errors.FirstOrDefault()?.ErrorMessage ?? string.Empty);
                ModelState.AddModelError("NewPassword", ModelState["NewPassword"]?.Errors.FirstOrDefault()?.ErrorMessage ?? string.Empty);
                return View("EmployeePersonalData", model);
            }

            if (!(await userLoginInfoService.IsUserWithLoginAndPasswordExists(Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.PrimarySid)), 
                claimHelper.GetClaimValue(ClaimTypes.Email), 
                model.RepeatedPassword)))
            {
                model = await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService);
                ModelState.AddModelError("RepeatedPassword", "Password doesn't match with the old one");
                return View("EmployeePersonalData", model);
            }

            Response.StatusCode = await userLoginInfoService.UpdateUserPassword(Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.PrimarySid)),
                model.NewPassword) ? 200 : 500;

            return RedirectToAction("UserProfile", "UserProfile");
        }
    }
}
