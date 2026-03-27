using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text.Json;

namespace BuildFactory.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IMemoryCache cache;
        private readonly ClaimHelper claimHelper;
        private readonly IConstructionApplicationService constructionApplicationService;
        private readonly ICustomerService customerService;
        private readonly IBuildingAreaService buildingAreaService;
        private readonly IPaymentTransactionService paymentTransactionService;
        private readonly IBuildingPermitService buildingPermitService;

        public CustomerController(IMemoryCache cache, ClaimHelper helper, IConstructionApplicationService constructionApplicationService,
            ICustomerService customerService, IBuildingAreaService buildingAreaService, IPaymentTransactionService paymentService,
            IBuildingPermitService buildingPermitService)
        {
            this.cache = cache;
            this.claimHelper = helper;
            this.constructionApplicationService = constructionApplicationService;
            this.customerService = customerService;
            this.buildingAreaService = buildingAreaService;
            this.paymentTransactionService = paymentService;
            this.buildingPermitService = buildingPermitService;
        }

        [HttpGet("Applications")]
        [Authorize(Roles = "Customer")]
        [ActionMapper("CustomerApplications", "Customer", "Applications")]
        public async Task<IActionResult> CustomerApplications()
        {
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
            Task<IQueryable<ConstructionApplication>> applicationsTask = constructionApplicationService
                .GetConstructionApplicationsByCustomerId(Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid)));

            customer.ConstructionApplications = (await applicationsTask).ToList();
            customer.ActiveAction = "CustomerApplications";
            return View("ConstructionApplications", customer);
        }

        [HttpGet("ApplicationDetailed")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ApplicationDetailed(int applicationId)
        {
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
            Task<ConstructionApplication?> applicationTask = constructionApplicationService.GetConstructionApplicationById(applicationId);

            customer.ConstructionApplication = await applicationTask;
            TempData["ApplicationId"] = applicationId;
            if (customer.ConstructionApplication == null)
            {
                return NotFound();
            }

            //order transactions and statuses
            customer.ConstructionApplication!.ConstructionApplicationStatuses =
                customer.ConstructionApplication!.ConstructionApplicationStatuses.OrderBy(cas => cas.DateOfStatusChange).ToList();
            customer.ConstructionApplication!.PaymentTransactions =
                customer.ConstructionApplication!.PaymentTransactions.OrderBy(pt => pt.PaymentDate).ToList();
            return View("ConstructionApplication", customer);
        }

        [HttpGet("CreateApplication")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateApplicationPage()
        {
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);

            customer.BuildingPermits = (await buildingPermitService.GetAvailableBuildingPermits()).OrderBy(bp => bp.BuildingArea!.City)
                .ThenBy(bp => bp.BuildingArea!.Address).ToList();
            customer.ConstructionApplication = new();
            return View("CreateApplication", customer);
        }

        [HttpPost("CreateApplication")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateApplication([FromForm] ConstructionApplication application)
        {
            int buildingPermitId = application.BuildingPermitId;

            BuildingPermit? permit = await buildingPermitService.IsBuildingPermitExistsAndAvailable(application.BuildingPermitId);

            if (permit == null)
            {
                ModelState.AddModelError("BuildingPermitId", "Building permit is no longer available or exists");
            }

            if (!ModelState.IsValid)
            {
                CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
                customer.BuildingPermits = (await buildingPermitService.GetAvailableBuildingPermits()).OrderBy(bp => bp.BuildingArea!.City)
                .ThenBy(bp => bp.BuildingArea!.Address).ToList();
                return View("CreateApplication", customer);
            }

            application.CustomerId = Convert.ToInt32(claimHelper.GetClaimValue(ClaimTypes.Sid));
            Response.StatusCode = await constructionApplicationService.CreateConstructionApplication(application) ? 200 : 500;

            return RedirectToAction("CustomerApplications", "Customer");
        }

        [HttpGet("RejectApplication")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RejectApplication(int applicationId)
        {
            ConstructionApplication? ca = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);
            int savedId = (int)(TempData["ApplicationId"] ?? -1);

            if (ca == null)
            {
                return NotFound();
            }

            if (savedId == applicationId && (
                ca.ApplicationStatus == ApplicationStatus.NOT_AGREED || ca.ApplicationStatus == ApplicationStatus.AGREED))
            {
                Response.StatusCode = await constructionApplicationService.SetConstructionApplicationStatus(applicationId,
                    ApplicationStatus.REJECTED) ? 200 : 500;
            }

            return RedirectToAction("ApplicationDetailed", "Customer", new { applicationId });
        }

        [HttpGet("EditApplication")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> EditApplication(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);
            if (application == null)
            {
                return NotFound();
            }

            long currentCustomerId = Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid));
            if (application.CustomerId != currentCustomerId)
            {
                return Forbid();
            }

            if (application.ApplicationStatus != ApplicationStatus.NOT_AGREED)
            {
                TempData["ErrorMessage"] = "Application cannot be edited in its current status.";
                return RedirectToAction("ApplicationDetailed", "Customer", new { applicationId });
            }

            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
            customer.BuildingPermits = (await buildingPermitService.GetAvailableBuildingPermits())
                .OrderBy(bp => bp.BuildingArea!.City)
                .ThenBy(bp => bp.BuildingArea!.Address)
                .ToList();

            customer.ConstructionApplication = application;
            TempData["ApplicationId"] = applicationId;

            return View("EditApplication", customer);
        }

        [HttpPost("EditApplication")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> EditApplication([FromForm] ConstructionApplication application)
        {
            int applicationId = (int)(TempData["ApplicationId"] ?? -1);

            if (applicationId == -1)
            {
                return BadRequest("Invalid application ID");
            }

            ConstructionApplication? existingApplication =
                await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (existingApplication == null)
            {
                return NotFound();
            }

            long currentCustomerId = Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid));
            if (existingApplication.CustomerId != currentCustomerId)
            {
                return Forbid();
            }
            if (existingApplication.ApplicationStatus != ApplicationStatus.NOT_AGREED)
            {
                ModelState.AddModelError("", "Application cannot be edited in its current status.");
            }

            BuildingPermit? permit = await buildingPermitService.IsBuildingPermitExistsAndAvailable(application.BuildingPermitId);
            if (permit == null)
            {
                ModelState.AddModelError("BuildingPermitId", "Building permit is no longer available or does not exist");
            }

            if (!ModelState.IsValid)
            {
                CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
                customer.BuildingPermits = (await buildingPermitService.GetAvailableBuildingPermits())
                    .OrderBy(bp => bp.BuildingArea!.City)
                    .ThenBy(bp => bp.BuildingArea!.Address)
                    .ToList();
                customer.ConstructionApplication = application;
                customer.ConstructionApplication.Id = applicationId; // Preserve the ID
                return View("EditApplication", customer);
            }

            application.Id = applicationId;
            application.CustomerId = currentCustomerId;

            Response.StatusCode = await constructionApplicationService
                .UpdateConstructionApplicationParameters(application) ? 200 : 500;
            return RedirectToAction("ApplicationDetailed", "Customer", new { applicationId });
        }

        [HttpGet("BuildingAreas")]
        [Authorize(Roles = "Customer")]
        [ActionMapper("GetVacantBuildingAreas", "Customer", "Building Areas")]
        public async Task<IActionResult> GetVacantBuildingAreas()
        {
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
            IQueryable<BuildingArea> areas = await buildingAreaService.GetVacantBuildingAreas();
            customer.BuildingAreas = areas.OrderBy(a => a.City).ThenBy(a => a.Address).ToList();
            customer.ActiveAction = "GetVacantBuildingAreas";
            return View("BuildingAreas", customer);
        }

        [HttpGet("AreaAccessibleBuildings")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetBuildingAreaBuildings(int buildingAreaId)
        {
            BuildingArea? searchedArea = await buildingAreaService.GetBuildingAreaBuildingTypes(buildingAreaId);

            if (searchedArea == null)
            {
                return NotFound();
            }

            if (searchedArea.AreaStatus != AreaStatus.VACANT)
            {
                return BadRequest();
            }
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);
            customer.BuildingArea = searchedArea;

            return View("AreaBuildings", customer);
        }

        [HttpGet("PaymentTransactions")]
        [Authorize(Roles = "Customer")]
        [ActionMapper("PaymentTransactions", "Customer", "Payment Transactions")]
        public async Task<IActionResult> PaymentTransactions()
        {
            CustomerDataViewModel customer = await CustomerDataViewModel.CreateUser(claimHelper, cache, customerService);

            customer.PaymentTransactions = (await paymentTransactionService
                .GetCustomerPaymentTransactions(customer.CustomerData!.CustomerId)).ToList();

            var chartData = new
            {
                Labels = customer.PaymentTransactions.Select(pt => pt.PaymentDate.ToString("MMM dd, yyyy")).ToArray(),
                Data = customer.PaymentTransactions.Select(pt => pt.PaymentSum).ToArray(),
                ApplicationdIds = customer.PaymentTransactions.Select(pt => pt.ConstructionApplicationId).ToArray()
            };

            customer.ActiveAction = "PaymentTransactions";
            ViewBag.ChartData = JsonSerializer.Serialize(chartData);

            return View("PaymentTransactions", customer);
        }
    }
}
