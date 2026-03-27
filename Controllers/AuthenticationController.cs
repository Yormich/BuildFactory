using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BuildFactory.Controllers
{
    [Route("Authentication")]
    public class AuthenticationController : Controller
    {
        private IConfiguration configuration;
        private IUserTypeService userTypeService;
        private IUserLoginInfoService userLoginInfoService;
        private ICustomerService customerService;
        private IEmployeeService employeeService;
        public AuthenticationController(IUserLoginInfoService loginInfoService, IUserTypeService typeService, ICustomerService customerService,
            IConfiguration configuration, IEmployeeService employeeService)
        {
            userTypeService = typeService;
            userLoginInfoService = loginInfoService;
            this.configuration = configuration;
            this.customerService = customerService;
            this.employeeService = employeeService;
        }

        [HttpGet("Login")]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToAction("UserProfile", "UserProfile");
            }

            AuthenticationViewModel model = new AuthenticationViewModel();
            return View(model);
        }

        [HttpGet("Register")]
        public IActionResult Register()
        {
            AuthenticationViewModel model = new AuthenticationViewModel()
            {
                CustomerInfo = new(),
                UserLoginInfo = new()
            };
            return View(model);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> ConfirmClientRegistration([FromForm] AuthenticationViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View("Register", model);
            }
            
            if ((await userLoginInfoService.IsUserWithTheSameDataExists(model.UserLoginInfo!)))
            {
                ModelState.AddModelError("CustomerInfo.Email", "User with the same email or username already exists");
                ModelState.AddModelError("UserLoginInfo.UserName", "User with the same email or username already exists");
                return View("Register", model);
            }

            if ((await customerService.IsCustomerWithPhoneNumberExists(model.CustomerInfo!.PhoneNumber)))
            {
                ModelState.AddModelError("CustomerInfo.PhoneNumber", "Customer with the same phone number already exists");
                return View("Register", model);
            }

            Response.StatusCode = (await userLoginInfoService.RegisterClient(model)) ? 200 : 500;

            return RedirectToAction("Index");
        }

        [HttpPost("ConfirmLogin")]
        public async Task<IActionResult> Login([FromForm] AuthenticationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            bool isExists = await userLoginInfoService.IsUserWithLoginAndPasswordExists(model);

            if (!isExists)
            {
                ModelState.AddModelError("Login", "There isn't any user with such login or password");
                return View("Index", model);
            }


            return await HandleSuccessfulLogin(model);
        }

        
        private async Task<IActionResult> HandleSuccessfulLogin(AuthenticationViewModel model)
        {
            string token = await CreateJWTToken(model.Login);

            HttpContext.Session.SetString("access_token", token);

            //redirect to profile action
            return RedirectToAction("UserProfile", "UserProfile");
        }

        public async Task<string> CreateJWTToken(string userLogin)
        {
            List<Claim> claims = new List<Claim>();
            if (await userLoginInfoService.IsEmployee(userLogin))
            {
                Employee employeeData = await employeeService.GetEmployeeDataByLogin(userLogin);
                claims.Add(new Claim(ClaimTypes.PrimarySid, Convert.ToString(employeeData.WorkerLoginInfo!.UserId)));
                claims.Add(new Claim(ClaimTypes.Sid, Convert.ToString(employeeData.Worker!.WorkerId)));
                claims.Add(new Claim(ClaimTypes.Email, employeeData.WorkerLoginInfo.Email));
                claims.Add(new Claim("UserName", employeeData.WorkerLoginInfo.UserName));
                claims.Add(new Claim(ClaimTypes.Name, $"{employeeData.Worker.FirstName} {employeeData.Worker.LastName}"));
                claims.Add(new Claim(ClaimTypes.MobilePhone, employeeData.Worker.PhoneNumber));
                claims.Add(new Claim("HiredSince", employeeData.Worker.HiredSince.ToString()));
                claims.Add(new Claim("Salary", Convert.ToString(employeeData.Worker.Salary)));
                claims.Add(new Claim(ClaimTypes.Role, employeeData.WorkerLoginInfo!.UserType!.TypeName));
                claims.Add(new Claim("WorkerPosition", employeeData.Worker!.WorkerPosition!.PositionName));
            }
            else
            {
                Customer customerData = await customerService.GetCustomerDataByLogin(userLogin);
                claims.Add(new Claim(ClaimTypes.PrimarySid, Convert.ToString(customerData.UserLoginInfo!.UserId)));
                claims.Add(new Claim(ClaimTypes.Sid, Convert.ToString(customerData.CustomerId)));
                claims.Add(new Claim(ClaimTypes.Email, customerData.UserLoginInfo.Email));
                claims.Add(new Claim("UserName", customerData.UserLoginInfo.UserName));
                claims.Add(new Claim(ClaimTypes.Name, $"{customerData.FirstName} {customerData.LastName}"));
                claims.Add(new Claim(ClaimTypes.MobilePhone, customerData.PhoneNumber));
                claims.Add(new Claim("PostalCode", customerData.PostalCode));
                claims.Add(new Claim(ClaimTypes.Role, customerData.UserLoginInfo!.UserType!.TypeName));
            }
            var token = new JwtSecurityToken
                (
                    issuer: configuration["Jwt:Issuer"],
                    audience: configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: new SigningCredentials(
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                        SecurityAlgorithms.HmacSha256)
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
