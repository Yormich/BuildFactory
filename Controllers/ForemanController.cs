using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text.Json;

namespace BuildFactory.Controllers
{

    [Route("[controller]")]
    public class ForemanController : Controller
    {
        private readonly IMemoryCache cache;
        private readonly ClaimHelper claimHelper;
        private readonly IConstructionApplicationService constructionApplicationService;
        private readonly IEmployeeService employeeService;
        private readonly ISafetyBriefingService safetyBriefingService;
        private readonly IWorkerService workerService;

        public ForemanController(IMemoryCache cache, ClaimHelper claimHelper, 
            IConstructionApplicationService constructionApplicationService, IEmployeeService employeeService,
            ISafetyBriefingService safetyBriefingService, IWorkerService workerService)
        {
            this.cache = cache;
            this.claimHelper = claimHelper;
            this.constructionApplicationService = constructionApplicationService;
            this.employeeService = employeeService;
            this.safetyBriefingService = safetyBriefingService;
            this.workerService = workerService;
        }

        [HttpGet("PendingApplications")]
        [Authorize(Roles = "Foreman")]
        [ActionMapper("PendingApplications", "Foreman", "Pending Applications")]
        public async Task<IActionResult> PendingApplications()
        {
            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));

            foreman.ConstructionApplications = (await constructionApplicationService.GetApplicationsByStatus(ApplicationStatus.AGREED))
                .Where(ca => ca.Workers.Count == 0).ToList();
            foreman.ActiveAction = "PendingApplications";
            return View("PendingApplications", foreman);
        }

        [HttpGet("AcceptApplication")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> AcceptApplication(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.AGREED)
            {
                return Forbid();
            }

            Response.StatusCode = await constructionApplicationService.AddWorkerToConstructionApplication(applicationId, 
                Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid))) ? 200 : 500;

            return RedirectToAction("PendingApplications", "Foreman");
        }

        [HttpGet("OngoingApplications")]
        [Authorize(Roles = "Foreman")]
        [ActionMapper("OngoingApplications", "Foreman", "Accepted Applications")]
        public async Task<IActionResult> OngoingApplications()
        {
            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));

            foreman.ConstructionApplications = (await constructionApplicationService.GetForemanRelatedApplications(foreman.EmployeeData!.WorkerId)).ToList();
            foreman.ActiveAction = "OngoingApplications";
            return View("OngoingApplications", foreman);
        }

        [HttpGet("ForemanConstructionApplication")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> GetConstructionApplicationData(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            foreman.ConstructionApplication = application;
            
            TempData["ConstructionApplicationId"] = applicationId;

            return View("ConstructionApplication", foreman);
        }

        [HttpGet("AddEmployeeToApplication")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> AddNewApplicationConstructionWorker(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            TempData["ConstructionApplicationId"] = applicationId;
            foreman.Workers = (await workerService.GetWorkersWithoutApplicationInProgress()).ToList();
            foreman.ConstructionApplicationWorker = new();
            return View("AddWorkerToApplication", foreman);
        }

        [HttpPost("AddEmployeeToApplication")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> AddNewWorker(ForemanDataViewModel model)
        {
            int applicationId = (int)(TempData["ConstructionApplicationId"] ?? -1);

            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.IN_PROGRESS)
            {
                return Forbid();
            }

            Response.StatusCode = await constructionApplicationService
                .AddWorkerToConstructionApplication(applicationId, model.ConstructionApplicationWorker!.WorkerId) ? 200 : 500;
            return RedirectToAction("GetConstructionApplicationData", "Foreman", new { applicationId });
        }

        [HttpGet("RemoveWorkerFromApplication")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> RemoveWorkerFromApplication(long workerId)
        {
            int applicationId = (int)(TempData["ConstructionApplicationId"] ?? -1);

            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }

            if (application.ApplicationStatus != ApplicationStatus.IN_PROGRESS)
            {
                return Forbid();
            }

            Response.StatusCode = await constructionApplicationService
                .RemoveWorkerFromConstructionApplication(applicationId, workerId) ? 200 : 500;
            return RedirectToAction("GetConstructionApplicationData", "Foreman", new { applicationId });
        }

        [HttpGet("UpdateApplicationStatus")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> GetStatusPage(int applicationId)
        {
            ConstructionApplication? application = await constructionApplicationService
                .GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }
            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            foreman.ConstructionApplicationStatus = new();
            TempData["ConstructionApplicationId"] = applicationId;
            return View("AddStatusToApplication", foreman);
        }

        [HttpPost("UpdateApplicationStatus")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> UpdateStatus(ForemanDataViewModel model)
        {
            int applicationId = (int)(TempData["ConstructionApplicationId"] ?? -1);
            ConstructionApplication? application = await constructionApplicationService.GetShallowConstructionApplicationById(applicationId);

            if (application == null)
            {
                return NotFound();
            }
            ConstructionApplicationStatus status = model.ConstructionApplicationStatus!;

            (bool ok, string error) = await constructionApplicationService.UpdateConstructionStatus(applicationId, status);

            if (!ok)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            if (!ModelState.IsValid)
            {
                ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                foreman.ConstructionApplicationStatus = status;
                TempData["ConstructionApplicationId"] = applicationId;
                return View("AddStatusToApplication", foreman);
            }

            return RedirectToAction("GetConstructionApplicationData", "Foreman", new { applicationId });
        }

        [HttpGet("SafetyBriefings")]
        [Authorize(Roles = "Foreman")]
        [ActionMapper("SafetyBriefings", "Foreman", "Safety Briefings")]
        public async Task<IActionResult> SafetyBriefings()
        {
            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            
            foreman.SafetyBriefings = (await safetyBriefingService.GetForemanBriefings(foreman.EmployeeData!.WorkerId)).ToList();

            foreman.ActiveAction = "SafetyBriefings";

            return View("SafetyBriefings", foreman);
        }

        [HttpGet("CreateSafetyBriefing")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> CreateSafetyBriefing()
        {
            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            foreman.SafetyBriefing = new();

            return View("AddBriefing", foreman);
        }

        [HttpPost("CreateSafetyBriefing")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> AddSafetyBriefing(ForemanDataViewModel model)
        {
            SafetyBriefing? briefing = model.SafetyBriefing!;
            if (!ModelState.IsValid)
            {
                ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                foreman.SafetyBriefing = briefing;
                return View("AddBriefing", foreman);
            }

            Response.StatusCode = await safetyBriefingService.CreateSafetyBriefing(briefing) ? 200 : 500;
            return RedirectToAction("SafetyBriefings", "Foreman");
        }

        [HttpGet("SafetyBriefing")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> GetSafetyBriefing(int briefingId)
        {
            SafetyBriefing? briefing = await safetyBriefingService.GetSafetyBriefing(briefingId);

            if (briefing == null)
            {
                return NotFound();
            }

            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            foreman.SafetyBriefing = briefing;
            TempData["SafetyBriefingId"] = briefingId;

            return View("SafetyBriefing", foreman);
        }

        [HttpGet("AddWorkerToBriefing")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> GetAddWorkerForm(int briefingId)
        {
            SafetyBriefing? briefing = await safetyBriefingService.GetSafetyBriefing(briefingId);

            if (briefing == null)
            {
                return NotFound();
            }

            ForemanDataViewModel foreman = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            foreman.Workers = (await workerService.GetWorkersThatAreNotOnBriefing(briefingId)).ToList();
            foreman.SafetyBriefingWorker = new();
            TempData["SafetyBriefingId"] = briefingId;

            return View("AddWorkerToBriefing", foreman);
        }

        [HttpGet("RemoveWorkerFromBriefing")]
        [Authorize(Roles ="Foreman")]
        public async Task<IActionResult> RemoveWorkerFromBriefing(long workerId)
        {
            int safetyBriefingId = (int)(TempData["SafetyBriefingId"] ?? -1);

            SafetyBriefing? briefing = await safetyBriefingService.GetSafetyBriefing(safetyBriefingId);

            if (briefing == null)
            {
                return NotFound();
            }

            if (!(await safetyBriefingService.CanChangeParticipantsList(safetyBriefingId, Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid))))
                || workerId == Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid)))
            {
                return Forbid();
            }


            Response.StatusCode = await safetyBriefingService.RemoveWorkerFromBriefing(safetyBriefingId, workerId) ? 200 : 500;
            return RedirectToAction("GetSafetyBriefing", "Foreman", new { briefingId = safetyBriefingId });
        }

        [HttpPost("AddWorkerToBriefing")]
        [Authorize(Roles = "Foreman")]
        public async Task<IActionResult> AddWorkerToBriefing(ForemanDataViewModel foreman)
        {

            int safetyBriefingId = (int)(TempData["SafetyBriefingId"] ?? -1);

            SafetyBriefing? briefing = await safetyBriefingService.GetSafetyBriefing(safetyBriefingId);

            if (briefing == null)
            {
                return NotFound();
            }

            if (!(await safetyBriefingService.CanChangeParticipantsList(safetyBriefingId, Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid)))))
            {
                return Forbid();
            }

            Response.StatusCode = await safetyBriefingService.AddWorkerOnBriefing(safetyBriefingId, foreman.SafetyBriefingWorker!.WorkerId) ? 200 : 500;
            return RedirectToAction("GetSafetyBriefing", "Foreman", new { briefingId = safetyBriefingId});
        }
    }
}
