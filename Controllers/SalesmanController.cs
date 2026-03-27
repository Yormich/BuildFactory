using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Security.Claims;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace BuildFactory.Controllers
{
    [Route("[controller]")]
    public class SalesmanController : Controller
    {
        private readonly IMemoryCache cache;
        private readonly ClaimHelper claimHelper;
        private readonly IEmployeeService employeeService;
        private readonly IConstructionApplicationService constructionApplicationService;
        private readonly IPaymentTransactionService paymentTransactionService;
        private readonly ICustomerService customerService;
        private readonly IBuildingPermitService buildingPermitService;

        public SalesmanController(IMemoryCache cache, ClaimHelper claimHelper, IEmployeeService employeeService,
            IConstructionApplicationService constructionApplicationService, IPaymentTransactionService paymentTransactionService,
            ICustomerService customerService, IBuildingPermitService buildingPermitService)
        {
            this.cache = cache;
            this.claimHelper = claimHelper;
            this.employeeService = employeeService;
            this.constructionApplicationService = constructionApplicationService;
            this.paymentTransactionService = paymentTransactionService;
            this.customerService = customerService;
            this.buildingPermitService = buildingPermitService;
        }

        [HttpGet("PendingApplications")]
        [Authorize(Roles = "Salesman")]
        [ActionMapper("PendingApplications", "Salesman", "Pending Applications")]
        public async Task<IActionResult> PendingApplications()
        {
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));

            salesman.ConstructionApplications = (await constructionApplicationService.GetApplicationsByStatus(ApplicationStatus.NOT_AGREED))
                .Where(ca => ca.Workers.Count == 0).ToList();
            salesman.ActiveAction = "PendingApplications";
            return View("PendingApplications", salesman);
        }

        [HttpGet("ApplicationAndMaterialStatus")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> SeeMaterialInformationForApplication(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.NOT_AGREED)
            {
                return Forbid();
            }

            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            salesman.ConstructionApplication = application;
            TempData["ConstructionApplicationId"] = applicationId;
            return View("ConstructionApplicationMaterials", salesman);
        }

        [HttpGet("RejectConstructionApplication")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> RejectApplication(int applicationId)
        {
            int applicationIdTemp = (int)(TempData["ConstructionApplicationId"] ?? -1);

            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.NOT_AGREED || applicationId != applicationIdTemp)
            {
                return Forbid();
            }

            Response.StatusCode = await constructionApplicationService.SetConstructionApplicationStatus(applicationId,
    ApplicationStatus.REJECTED) ? 200 : 500;

            return RedirectToAction("PendingApplications", "Salesman");
        }

        [HttpGet("AcceptConstructionApplication")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> AcceptApplication(int applicationId)
        {
            int applicationIdTemp = (int)(TempData["ConstructionApplicationId"] ?? -1);


            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.NOT_AGREED || applicationId != applicationIdTemp)
            {
                return Forbid();
            }

            Response.StatusCode = await constructionApplicationService.SetConstructionApplicationStatus(applicationId,
                ApplicationStatus.AGREED) ? 200 : 500;

            return RedirectToAction("PendingApplications", "Salesman");
        }

        [HttpGet("CustomersWithApplications")]
        [Authorize(Roles = "Salesman")]
        [ActionMapper("GetCustomers", "Salesman", "Customers")]
        public async Task<IActionResult> GetCustomers()
        {
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            salesman.Customers = (await customerService.GetActiveCustomers()).OrderByDescending(c => c.ConstructionApplications.Count).ToList();

            salesman.ActiveAction = "GetCustomers";

            return View("Customers", salesman);
        }

        [HttpGet("CustomerLookupPage")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> CustomerLookupPage(long customerId)
        {
            Customer? customer = await customerService.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            TempData["CustomerId"] = customerId.ToString();
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            salesman.Customer = customer;
            return View("CustomerApplications", salesman);
        }

        [HttpGet("CustomerApplication")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> CustomerApplicationPage (int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            TempData["ApplicationId"] = applicationId;
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            salesman.ConstructionApplication = application;
            return View("CustomerApplication", salesman);
        }

        [HttpGet("CreateCustomerApplication")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> CreateCustomerApplicationPage(long customerId)
        {
            Customer? customer = await customerService.GetCustomerById(customerId);
            long tempCustomerId = long.TryParse((string)(TempData["CustomerId"] ?? string.Empty), out long parsedCustomerId) ? parsedCustomerId : -1;

            List<BuildingPermit>? availablePermits = (await buildingPermitService.GetAvailableBuildingPermits()).ToList();
            if (customerId != tempCustomerId || customer == null || availablePermits.Count == 0)
            {
                return NotFound();
            }

            TempData["CustomerId"] = customerId.ToString();
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            salesman.ConstructionApplication = new() { CustomerId = customerId };
            salesman.BuildingPermits = availablePermits;
            return View("AddConstructionApplication", salesman);
        }

        [HttpPost("CreateCustomerApplication")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> CreateCustomerApplication(SalesmanDataViewModel model)
        {
            ConstructionApplication application = model.ConstructionApplication!;

            if ((await buildingPermitService.IsBuildingPermitExistsAndAvailable(application.BuildingPermitId)) == null)
            {
                ModelState.AddModelError("BuildingPermitId", "Building permit is no longer available");
            }

            if (!ModelState.IsValid)
            {
                SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                salesman.ConstructionApplication = application;
                salesman.BuildingPermits = (await buildingPermitService.GetAvailableBuildingPermits()).ToList();
                return View("AddConstructionApplication", salesman);
            }

            Response.StatusCode = await constructionApplicationService.CreateConstructionApplication(application) ? 200 : 500;

            return RedirectToAction("CustomerLookupPage", "Salesman", new { customerId = application.CustomerId });
        }

        [HttpGet("CreateTransactionPage")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> CreateTransactionPage(int applicationid)
        {
            int tempId = (int)(TempData["ApplicationId"] ?? 0);

            if (tempId != applicationid)
            {
                return Forbid();
            }

            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationid);

            if (application == null)
            {
                return NotFound();
            }

            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            TempData["ApplicationId"] = applicationid;
            salesman.PaymentTransaction = new() { ConstructionApplicationId = applicationid };
            return View("AddPaymentTransaction", salesman);
        }

        [HttpPost("CreateTransactionPage")]
        [Authorize(Roles = "Salesman")]
        public async Task<IActionResult> AddPaymentTransaction(SalesmanDataViewModel model)
        {
            int applicationId = (int)(TempData["ApplicationId"] ?? 0);
            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                salesman.PaymentTransaction = model.PaymentTransaction;
                TempData["ApplicationId"] = applicationId;
                return View("AddPaymentTransaction", salesman);
            }

            Response.StatusCode = await paymentTransactionService.AddPaymentTransaction(model.PaymentTransaction!) ? 200 : 500;

            return RedirectToAction("CustomerApplicationPage", "Salesman", new { applicationId });
        }

        [HttpGet("PaymentDashboard")]
        [Authorize(Roles = "Salesman")]
        [ActionMapper("PaymentDashboard", "Salesman", "Payment Dashboard")]
        public async Task<IActionResult> PaymentDashboard()
        {
            SalesmanDataViewModel salesman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            var paymentTransactions = await paymentTransactionService.GetPaymentTransactions();

            var groupedTransactions = paymentTransactions
                .Select(pt => new
                {
                    PaymentDate = pt.PaymentDate,
                    PaymentSum = pt.PaymentSum,
                    ConstructionApplicationId = pt.ConstructionApplicationId,
                    CustomerId = pt.ConstructionApplication!.CustomerId,
                    CustomerFirstName = pt.ConstructionApplication!.Customer!.FirstName,
                    CustomerLastName = pt.ConstructionApplication!.Customer!.LastName
                })
                .GroupBy(pt => pt.PaymentDate.Date)
                .Select(group => new
                {
                    Date = group.Key,
                    Transactions = group.Select(pt => new
                    {
                        CustomerName = $"C{pt.CustomerId} - {pt.CustomerFirstName} {pt.CustomerLastName}",
                        Amount = pt.PaymentSum,
                        ApplicationId = pt.ConstructionApplicationId,
                        TimeStamp = pt.PaymentDate
                    }).OrderByDescending(data => data.Amount).ToList()
                })
                .OrderBy(pt => pt.Date)
                .ToList();

            var chartData = new
            {
                DailyData = groupedTransactions.Select(g => new
                {
                    Date = g.Date.ToString("yyyy-MM-dd"),
                    Label = g.Date.ToString("MMM dd"),
                    Transactions = g.Transactions.Select(t => new
                    {
                        Customer = t.CustomerName,
                        Amount = t.Amount.ToString("F2"), // Format as string to avoid serialization issues
                        ApplicationId = t.ApplicationId,
                        Timestamp = t.TimeStamp.ToString("HH:mm")
                    }).ToList()
                }).ToArray()
            };

            // Create a simple list for the model without navigation properties
            salesman.PaymentTransactions = paymentTransactions
                .Select(pt => new PaymentTransaction
                {
                    Id = pt.Id,
                    PaymentDate = pt.PaymentDate,
                    PaymentSum = pt.PaymentSum,
                    ConstructionApplicationId = pt.ConstructionApplicationId
                }).ToList();

            salesman.ActiveAction = "PaymentDashboard";

            // Serialize with proper options to handle potential issues
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };

            ViewBag.ChartData = JsonSerializer.Serialize(chartData, options);

            return View("PaymentDashboard", salesman);
        }
    }
}
