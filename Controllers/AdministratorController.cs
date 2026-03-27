using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using BuildFactory.Services;
using BuildFactory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Security.Claims;

namespace BuildFactory.Controllers
{
    [Route("[controller]")]
    public class AdministratorController : Controller
    {
        private readonly IMemoryCache cache;
        private readonly ClaimHelper claimHelper;
        private readonly IEmployeeService employeeService;
        private readonly ICustomerService customerService;
        private readonly IBuildingPermitService buildingPermitService;
        private readonly IConstructionApplicationService constructionApplicationService;
        private readonly IMaterialService materialService;
        private readonly IBuildingAreaService buildingAreaService;
        private readonly IBuildingTypeService buildingTypeService;
        private readonly IUserLoginInfoService userService;
        private readonly IWorkerService workerService;

        public AdministratorController(IMemoryCache cache, ClaimHelper claimHelper, IEmployeeService employeeService,
            ICustomerService customerService, IBuildingPermitService buildingPermitService,
            IConstructionApplicationService constructionApplicationService, IMaterialService materialService,
            IBuildingAreaService buildingAreaService, IBuildingTypeService buildingTypeService, IUserLoginInfoService userService,
            IWorkerService workerService)
        {
            this.cache = cache;
            this.claimHelper = claimHelper;
            this.employeeService = employeeService;
            this.customerService = customerService;
            this.buildingPermitService = buildingPermitService;
            this.constructionApplicationService = constructionApplicationService;
            this.materialService = materialService;
            this.buildingAreaService = buildingAreaService;
            this.buildingTypeService = buildingTypeService;
            this.userService = userService;
            this.workerService = workerService;
        }

        [HttpGet("Materials")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetMaterials", "Administrator", "Materials")]
        public async Task<IActionResult> GetMaterials()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.Materials = (await materialService.GetAllMaterials()).ToList();

            administrator.ActiveAction = "GetMaterials";

            return View("Materials", administrator);
        }

        [HttpGet("DeleteMaterial")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> DeleteMaterial(int materialId)
        {
            Material? material = await materialService.GetMaterialById(materialId);

            if (material == null)
            {
                return NotFound();
            }

            Response.StatusCode = await materialService.DeleteMaterialById(materialId) ? 200 : 500;

            return RedirectToAction("GetMaterials");
        }

        [HttpGet("AddMaterial")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddMaterialPage()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService))
            {
                Material = new(),
                MaterialUnitTypes = (await materialService.GetMaterialUnitTypes()).ToList()
            };
            return View("AddMaterial", administrator);
        }

        [HttpPost("AddMaterial")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddMaterial(AdministratorDataViewModel model)
        {
            Material newMaterial = model.Material!;

            if ((await materialService.GetMaterialByNameAndUnitType(newMaterial)) != null)
            {
                ModelState.AddModelError("MaterialProperties", "Material with same name and unit type already exists in system");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService))
                {
                    Material = newMaterial,
                    MaterialUnitTypes = (await materialService.GetMaterialUnitTypes()).ToList()
                };
                return View("AddMaterial", administrator);
            }

            Response.StatusCode = await materialService.AddNewMaterial(newMaterial) ? 200 : 500;

            return RedirectToAction("GetMaterials");
        }

        [HttpGet("EditMaterial")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditMaterialPage(int materialId)
        {
            Material? material = await materialService.GetMaterialById(materialId);

            if (material == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService))
            {
                Material = material,
                MaterialUnitTypes = (await materialService.GetMaterialUnitTypes()).ToList()
            };
            return View("EditMaterial", administrator);
        }

        [HttpPost("EditMaterial")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditMaterial(AdministratorDataViewModel model)
        {
            Material newMaterial = model.Material!;

            if ((await materialService.GetMaterialByNameAndUnitType(newMaterial)) != null)
            {
                ModelState.AddModelError("MaterialProperties", "Material with same name and unit type already exists in system");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService))
                {
                    Material = newMaterial,
                    MaterialUnitTypes = (await materialService.GetMaterialUnitTypes()).ToList()
                };
                return View("EditMaterial", administrator);
            }

            Response.StatusCode = await materialService.UpdateMaterial(newMaterial) ? 200 : 500;

            return RedirectToAction("GetMaterials");
        }



        [HttpGet("BuildingAreas")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetBuildingAreas", "Administrator", "Building Areas")]
        public async Task<IActionResult> GetBuildingAreas()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingAreas = (await buildingAreaService.GetAllBuildingAreas()).ToList();
            administrator.ActiveAction = "GetBuildingAreas";
            return View("BuildingAreas", administrator);
        }

        [HttpGet("CreateBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingArea()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingArea = new();
            return View("AddBuildingArea", administrator);
        }

        [HttpPost("CreateBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> TryAddBuildingArea(AdministratorDataViewModel model)
        {
            BuildingArea area = model.BuildingArea!;
            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingArea = area;
                return View("AddBuildingArea", administrator);
            }

            Response.StatusCode = await buildingAreaService.CreateBuildingArea(area) ? 200 : 500;

            return RedirectToAction("GetBuildingAreas", "Administrator");
        }

        [HttpGet("ManageBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> BuildingAreaPage(int buildingAreaId)
        {
            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingArea = area;
            TempData["BuildingAreaId"] = area.Id;
            return View("BuildingArea", administrator);
        }

        [HttpGet("DeleteBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> DeleteBuildingArea()
        {
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }

            if (await buildingAreaService.IsAnyApplicationRegisteredForArea(buildingAreaId))
            {
                return Forbid();
            }

            Response.StatusCode = await buildingAreaService.DeleteBuildingArea(buildingAreaId) ? 200 : 500;

            return RedirectToAction("GetBuildingAreas", "Administrator");
        }


        [HttpGet("EditBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditBuildingAreaPage()
        {
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }

            TempData["BuildingAreaId"] = area.Id;
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingArea = area;

            return View("EditBuildingArea", administrator);
        }

        [HttpPost("EditBuildingArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditBuildingArea(AdministratorDataViewModel model)
        {
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea area = model.BuildingArea!;

            if (await buildingAreaService.IsAnyApplicationRegisteredForArea(buildingAreaId) || buildingAreaId != area.Id)
            {
                ModelState.AddModelError("ExtraLayer", "You cant modify area which has any application attached");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingArea = area;
                return View("EditBuildingArea", administrator);
            }

            Response.StatusCode = await buildingAreaService.UpdateBuildingArea(area) ? 200 : 500;

            return RedirectToAction("BuildingAreaPage", "Administrator", new { buildingAreaId });
        }

        [HttpGet("RemoveBuildingTypeFromArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> RemoveBuildingTypeFromArea(int buildingTypeId)
        {
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }
            AreaStatus[] restrictedToModify = new AreaStatus[] { AreaStatus.SOLD, AreaStatus.UNDER_CONSTRUCTION,
                AreaStatus.RESERVED, AreaStatus.CONSTRUCTION_COMPLETED};
            if ((restrictedToModify).Contains(area.AreaStatus))
            {
                ModelState.AddModelError("RestrictedToModify", $"Cant change list of building types if status is in {string.Join(',', restrictedToModify)}");
            }

            if ((await buildingPermitService.GetBuildingPermitByAreaAndTypeInfo(area.Id, buildingTypeId)) != null)
            {
                ModelState.AddModelError("CantRemove", "Cant delete building type because there is building permit exists");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingArea = area;
                TempData["BuildingAreaId"] = area.Id;
                return View("BuildingArea", administrator);
            }

            Response.StatusCode = await buildingAreaService
                .DeleteBuildingTypeFromBuildingArea(new() { AreaId = area.Id, BuildingTypeId = buildingTypeId }) ? 200 : 500;

            return RedirectToAction("BuildingAreaPage", "Administrator", new { buildingAreaId = area.Id });
        }


        [HttpGet("AddBuildingTypeToArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingTypeToAreaPage()
        {
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }

            AreaBuildingType abt = new AreaBuildingType() { AreaId = buildingAreaId };
            TempData["BuildingAreaId"] = area.Id;
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.AreaBuildingType = abt;
            administrator.BuildingTypes = (await buildingAreaService.GetPossibleTypesToAdd(buildingAreaId)).ToList();

            return View("AddBuildingTypeToArea", administrator);
        }

        [HttpPost("AddBuildingTypeToArea")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingTypeToArea(AdministratorDataViewModel model)
        {
            AreaBuildingType abt = model.AreaBuildingType!;
            int buildingAreaId = (int)(TempData["BuildingAreaId"] ?? 0);

            BuildingArea? area = await buildingAreaService.GetBuildingAreaById(buildingAreaId);

            if (area == null)
            {
                return NotFound();
            }

            AreaStatus[] restrictedToModify = new AreaStatus[] { AreaStatus.SOLD, AreaStatus.UNDER_CONSTRUCTION,
                AreaStatus.RESERVED, AreaStatus.CONSTRUCTION_COMPLETED};
            if ((restrictedToModify).Contains(area.AreaStatus))
            {
                ModelState.AddModelError("RestrictedToModify", $"Cant change list of building types if status is in {string.Join(',', restrictedToModify)}");
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            if (!ModelState.IsValid)
            {
                administrator.BuildingArea = area;
                administrator.BuildingTypes = (await buildingAreaService.GetPossibleTypesToAdd(buildingAreaId)).ToList();
                TempData["BuildingAreaId"] = area.Id;
                return View("AddBuildingTypeToArea", administrator);
            }

            Response.StatusCode = await buildingAreaService.AddBuildingTypeToBuildingArea(abt) ? 200 : 500;

            return RedirectToAction("BuildingAreaPage", "Administrator", new { buildingAreaId = area.Id });
        }

        [HttpGet("BuildingTypes")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetBuildingTypes", "Administrator", "Building Types")]
        public async Task<IActionResult> GetBuildingTypes()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingTypes = (await buildingTypeService.GetBuildingTypes()).ToList();
            administrator.ActiveAction = "GetBuildingTypes";

            return View("BuildingTypes", administrator);
        }

        [HttpGet("BuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> BuildingTypePage(int buildingTypeId)
        {
            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);

            if (bt == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingType = bt;
            TempData["BuildingTypeId"] = bt.Id;

            return View("BuildingType", administrator);
        }

        [HttpGet("AddBuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingTypePage()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingType = new();

            return View("AddBuildingType", administrator);
        }

        [HttpPost("AddBuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingType(AdministratorDataViewModel model)
        {
            BuildingType bt = model.BuildingType!;
            BuildingType? nameCheck = await buildingTypeService.IsOtherTypeWithNameExists(bt.Name);
            if (nameCheck != null)
            {
                ModelState.AddModelError("Name unique error", "Another building type with this name already exists");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingType = bt;
                return View("AddBuildingType", administrator);
            }

            Response.StatusCode = await buildingTypeService.CreateBuilding(bt) ? 200 : 500;

            return RedirectToAction("GetBuildingTypes", "Administrator");
        }

        [HttpGet("DeleteBuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> DeleteBuildingType()
        {
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);

            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);

            if (bt == null)
            {
                return NotFound();
            }

            if (await buildingTypeService.HasAnyConstructionApplication(buildingTypeId))
            {
                ModelState.AddModelError("CantDelete", "Can not delete building type that has applications");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingType = bt;
                TempData["BuildingTypeId"] = bt.Id;
                return View("BuildingType", administrator);
            }

            Response.StatusCode = await buildingTypeService.DeleteBuildingType(buildingTypeId) ? 200 : 500;

            return RedirectToAction("GetBuildingTypes", "Administrator");
        }

        [HttpGet("EditBuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditBuildingTypePage()
        {
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);

            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);

            if (bt == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingType = bt;
            TempData["BuildingTypeId"] = bt.Id;
            return View("EditBuildingType", administrator);
        }


        [HttpPost("EditBuildingType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> EditBuildingType(AdministratorDataViewModel model)
        {
            BuildingType bt = model.BuildingType!;
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);

            if (buildingTypeId != bt.Id || await buildingTypeService.HasAnyConstructionApplication(bt.Id))
            {
                ModelState.AddModelError("CantEdit", "Cant edit this building type (application created or security id's mismatch)");
            }

            BuildingType? nameCheck = await buildingTypeService.IsOtherTypeWithNameExists(bt.Name);
            if (nameCheck != null && nameCheck.Id == bt.Id)
            {
                ModelState.AddModelError("Name unique error", "Another building type with this name already exists");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingType = bt;
                TempData["BuildingTypeId"] = bt.Id;
                return View("EditBuildingType", administrator);
            }

            Response.StatusCode = await buildingTypeService.UpdateBuilding(bt) ? 200 : 500;

            return RedirectToAction("BuildingTypePage", "Administrator", new { buildingTypeId = bt.Id });
        }

        [HttpGet("DeleteMaterialFromType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> RemoveMaterialFromBuildingType(int materialId)
        {
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);
            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);

            if(bt == null)
            {
                return NotFound();
            }

            Response.StatusCode = await buildingTypeService
                .RemoveMaterialFromBuildingType(new() { BuildingTypeId = bt.Id, MaterialId = materialId }) ? 200 : 500;

            return RedirectToAction("BuildingTypePage", "Administrator", new { buildingTypeId = bt.Id });
        }

        [HttpGet("AddMaterialToType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddMaterialToTypePage()
        {
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);
            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);

            if (bt == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            TempData["BuildingTypeId"] = bt.Id;
            administrator.BuildingTypeMaterial = new() { BuildingTypeId = bt.Id };
            administrator.Materials = (await buildingTypeService.GetPossibleForAdditionMaterials(buildingTypeId)).ToList();

            return View("AddMaterialToType", administrator);
        }

        [HttpPost("AddMaterialToType")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddMaterialToType(AdministratorDataViewModel model)
        {
            int buildingTypeId = (int)(TempData["BuildingTypeId"] ?? 0);
            BuildingType? bt = await buildingTypeService.GetBuildingTypeById(buildingTypeId);
            BuildingTypeMaterial btm = model.BuildingTypeMaterial!;
            if (bt == null)
            {
                return NotFound();
            }

            if(!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                TempData["BuildingTypeId"] = bt.Id;
                administrator.BuildingTypeMaterial = new() { BuildingTypeId = bt.Id };
                administrator.Materials = (await buildingTypeService.GetPossibleForAdditionMaterials(buildingTypeId)).ToList();
                return View("AddMaterialToType", administrator);
            }

            Response.StatusCode = await buildingTypeService.AddMaterialToBuildingType(btm) ? 200 : 500;

            return RedirectToAction("BuildingTypePage", "Administrator", new { buildingTypeId = bt.Id });
        }

        [HttpGet("Customers")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetCustomers", "Administrator", "Customers")]
        public async Task<IActionResult> GetCustomers()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.Customers = (await customerService.GetAllCustomers()).OrderBy(c => c.Status).ToList();
            administrator.ActiveAction = "GetCustomers";

            return View("Customers", administrator);
        }

        [HttpGet("CustomerApplications")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> GetCustomerApplications(long customerId)
        {
            Customer? customer = await customerService.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            TempData["CustomerId"] = customerId.ToString();
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.Customer = customer;
            return View("CustomerApplications", administrator);
        }

        [HttpGet("CustomerApplication")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> GetConstructionApplication(int constructionApplicationId)
        {
            ConstructionApplication? application = await constructionApplicationService.GetConstructionApplicationById(constructionApplicationId);

            if (application == null)
            {
                return NotFound();
            }

            TempData["ApplicationId"] = constructionApplicationId;
            AdministratorDataViewModel administrator= new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.ConstructionApplication = application;
            return View("CustomerApplication", administrator);
        }

        [HttpGet("ToggleActiveStatus")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> ToggleCustomerActiveStatus(long customerId)
        {
            Customer? customer = await customerService.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            Response.StatusCode = await customerService.SetActiveStatusToCustomer(customer.CustomerId, 
                customer.Status == CustomerStatus.ACTIVE ? CustomerStatus.NON_ACTIVE : CustomerStatus.ACTIVE) ? 200 : 500;

            return RedirectToAction("GetCustomers", "Administrator");
        }

        [HttpGet("RegisterCustomer")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> RegisterPage()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService))
            {
                Customer = new(),
                RegisterLoginInfo = new()
            };
            return View("RegisterCustomer", administrator);
        }

        [HttpPost("RegisterCustomer")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> ConfirmCustomerRegistration(AdministratorDataViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("RegisterCustomer", model);
            }

            if ((await userService.IsUserWithTheSameDataExists(model.RegisterLoginInfo!)))
            {
                ModelState.AddModelError("CustomerInfo.Email", "User with the same email or username already exists");
                ModelState.AddModelError("UserLoginInfo.UserName", "User with the same email or username already exists");
                return View("RegisterCustomer", model);
            }

            if ((await customerService.IsCustomerWithPhoneNumberExists(model.Customer!.PhoneNumber)))
            {
                ModelState.AddModelError("CustomerInfo.PhoneNumber", "Customer with the same phone number already exists");
                return View("RegisterCustomer", model);
            }

            Response.StatusCode = (await userService.RegisterClient(model)) ? 200 : 500;

            return RedirectToAction("GetCustomers", "Administrator");
        }

        [HttpGet("UpdateCustomerData")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> UpdateCustomerPage(long customerId)
        {
            Customer? customer = await customerService.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            UserLoginInfo customerData = (await userService.GetCustomerInfoByCustomerId(customerId))!;
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.RegisterLoginInfo = customerData;
            TempData["CustomerId"] = customerId.ToString();
            return View("EditCustomer", administrator);
        }

        [HttpPost("UpdateCustomerData")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> UpdateCustomer(AdministratorDataViewModel model)
        {
            long customerId = Convert.ToInt64(TempData["CustomerId"] ?? 0);

            Customer? c = await customerService.GetCustomerById(customerId);
            if (c == null)
            {
                return NotFound();
            }

            model.RegisterLoginInfo!.Customer!.CustomerId = customerId;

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

                if (!(await userService.IsUserWithLoginAndPasswordExists(model.RegisterLoginInfo.UserId, model.RegisterLoginInfo.Email,
model.RepeatedPassword ?? string.Empty)))
                {
                    ModelState.AddModelError("RepeatedPassword", "Password doesn't match with the old one");
                }
            }

            if (await userService.IsUserWithTheSameDataExists(model.RegisterLoginInfo))
            {
                ModelState.AddModelError("LoginInfo.Email", "User with the same username or email already exists");
                ModelState.AddModelError("LoginInfo.UserName", "User with the same username or email already exists");
            }

            if (await customerService.IsCustomerWithPhoneNumberExists(model.RegisterLoginInfo!.Customer!.PhoneNumber, model.RegisterLoginInfo!.Customer!.CustomerId))
            {
                ModelState.AddModelError("CustomerData.PhoneNumber", "Customer with the same phone number already exists");
            }

            if (!ModelState.IsValid)
            {
                model.Actions = await UtilityFunctions.CreateUserActionsList(ClaimTypes.Role, cache);
                return View("EditCustomer", model);
            }

            Response.StatusCode = await customerService.UpdateClientInfo(new CustomerDataViewModel()
            {
                NewPassword = model.NewPassword,
                LoginInfo = new()
                {
                    UserId = model.RegisterLoginInfo!.UserId,
                    UserName = model.RegisterLoginInfo!.UserName,
                    Email = model.RegisterLoginInfo!.Email
                },
                CustomerData = new()
                {
                    FirstName = model.RegisterLoginInfo!.Customer!.FirstName,
                    LastName = model.RegisterLoginInfo!.Customer.LastName,
                    PhoneNumber = model.RegisterLoginInfo!.Customer!.PhoneNumber,
                    PostalCode = model.RegisterLoginInfo!.Customer!.PostalCode,
                    Status = model.RegisterLoginInfo!.Customer!.Status,
                }
            }) ? 200 : 500;

            return RedirectToAction("GetCustomers", "Administrator");
        }


        [HttpGet("BuildingPermits")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetBuildingPermits", "Administrator", "Building Permits")]
        public async Task<IActionResult> GetBuildingPermits()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.ActiveAction = "GetBuildingPermits";
            administrator.BuildingPermits = (await buildingPermitService.GetAllBuildingPermits()).ToList();
            return View("BuildingPermits", administrator);
        }

        [HttpGet("Workers")]
        [Authorize(Roles = "Construction Administrator")]
        [ActionMapper("GetWorkers", "Administrator", "Workers")]
        public async Task<IActionResult> GetWorkers()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.ActiveAction = "GetWorkers";
            administrator.Workers = (await workerService.GetAllWorkers()).OrderBy(w => w.Status).ToList();
          //  return NotFound();
            return View("Workers", administrator);
        }

        [HttpGet("ToggleWorkerStatus")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> ToggleWorkerStatus(long workerId)
        {
            Worker? worker = await workerService.GetWorkerById(workerId);

            if (worker == null)
            {
                return NotFound();
            }

            Response.StatusCode = await workerService.SetStatusToWorker(worker.WorkerId,
                worker.Status == WorkerStatus.WORKING ? WorkerStatus.NOT_WORKING_IN_COMPANY : WorkerStatus.WORKING) ? 200 : 500;

            return RedirectToAction("GetWorkers", "Administrator");
        }

        [HttpGet("AddBuildingPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingPermitPage()
        {
            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingAreas = (await buildingAreaService.GetAllBuildingAreas())
                .Where(ba => (new AreaStatus[] { AreaStatus.TECHNICAL_RESTRICTIONS,
                    AreaStatus.TEMPORARY_UNAVAILABLE, AreaStatus.VACANT }).Contains(ba.AreaStatus)).ToList();

            administrator.BuildingPermit = new();
            return View("AddBuildingPermit", administrator);
        }

        [HttpPost("AddBuildingPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddBuildingPermit(AdministratorDataViewModel model)
        {

            BuildingPermit bp = model.BuildingPermit!;

            if (await buildingPermitService.IsPermitWithAreaAndTypeExists(bp.BuildingAreaId, bp.BuildingTypeId))
            {
                ModelState.AddModelError("Cant add", "Building permit with this area and type already exists");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel admin = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                // Reload available areas if validation fails
                admin.BuildingAreas = (await buildingAreaService.GetAllBuildingAreas())
    .Where(ba => (new AreaStatus[] { AreaStatus.TECHNICAL_RESTRICTIONS,
                    AreaStatus.TEMPORARY_UNAVAILABLE, AreaStatus.VACANT }).Contains(ba.AreaStatus)).ToList();
                admin.BuildingPermit = model.BuildingPermit;
                // Reload building types for selected area if area is selected
                if (admin.BuildingPermit?.BuildingAreaId > 0)
                {
                    admin.BuildingTypes = (await buildingAreaService.GetBuildingAreaById(model.BuildingPermit!.BuildingAreaId))!
                        .AreaBuildingTypes.Select(abt => abt.BuildingType).ToList()!;
                }

                return View("AddBuildingPermit", admin);
            }

            var result = await buildingPermitService.CreateBuildingPermit(model.BuildingPermit!);

            if (result)
            {
                TempData["SuccessMessage"] = "Building permit created successfully.";
                return RedirectToAction("GetBuildingPermits", "Administrator");
            }
            else
            {
                ModelState.AddModelError("", "Failed to create building permit. Please try again.");

                AdministratorDataViewModel admin = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                // Reload available areas if validation fails
                admin.BuildingAreas = (await buildingAreaService.GetAllBuildingAreas())
    .Where(ba => (new AreaStatus[] { AreaStatus.TECHNICAL_RESTRICTIONS,
                    AreaStatus.TEMPORARY_UNAVAILABLE, AreaStatus.VACANT }).Contains(ba.AreaStatus)).ToList();
                admin.BuildingPermit = model.BuildingPermit;
                // Reload building types for selected area if area is selected
                if (admin.BuildingPermit?.BuildingAreaId > 0)
                {
                    admin.BuildingTypes = (await buildingAreaService.GetBuildingAreaById(model.BuildingPermit!.BuildingAreaId))!
                        .AreaBuildingTypes.Select(abt => abt.BuildingType).ToList()!;
                }

                return View("AddBuildingPermit", admin);
            }
        }


        [HttpGet("GetBuildingTypesByArea/{areaId}")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> GetBuildingTypesByArea(int areaId)
        {
            var buildingTypes = (await buildingAreaService.GetBuildingAreaById(areaId))!
                .AreaBuildingTypes.Select(abt => abt.BuildingType);

            var result = buildingTypes.Select(bt => new
            {
                id = bt!.Id,
                name = bt.Name,
                appointment = bt.Appointment,
                cost = bt.Cost,
                floors = bt.NumberOfFloors,
                quadrature = bt.Quadrature
            });

            return Json(result);
        }

        [HttpGet("BuildingPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> GetBuildingPermitPage(int buildingPermitId)
        {
            BuildingPermit? bp = await buildingPermitService.GetBuildingPermitById(buildingPermitId);
            
            if (bp == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            administrator.BuildingPermit = bp;
            TempData["BuildingPermitId"] = buildingPermitId;
            return View("BuildingPermit", administrator);
        }

        [HttpGet("DeleteBuildingPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> DeleteBuildingPermit(int buildingPermitId)
        {
            int buildingPermitId2 = (int)(TempData["BuildingPermitId"] ?? 0);

            BuildingPermit? bp = await buildingPermitService.GetBuildingPermitById(buildingPermitId2);

            if (buildingPermitId2 != buildingPermitId || bp == null)
            {
                return NotFound();
            }

            if((await buildingPermitService.HasLinkedApplications(buildingPermitId)))
            {
                ModelState.AddModelError("Cant Delete", "Permit has attached construction application so it cant be deleted");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel administrator = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                administrator.BuildingPermit = bp;
                TempData["BuildingPermitId"] = buildingPermitId;
                return View("BuildingPermit", administrator);
            }

            Response.StatusCode = await buildingPermitService.DeleteBuildingPermit(buildingPermitId) ? 200 : 500;

            return RedirectToAction("GetBuildingPermits", "Administrator");
        }

        [HttpGet("DeleteDocumentFromPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> DeleteDocumentFromPermit(string documentName)
        {
            int buildingPermitId = (int)(TempData["BuildingPermitId"] ?? 0);

            BuildingPermit? bp = await buildingPermitService.GetBuildingPermitById(buildingPermitId);

            if (bp == null)
            {
                return NotFound();
            }

            BuildingPermitDocument bpm = new() { BuildingPermitId = buildingPermitId, DocumentName = documentName };

            Response.StatusCode = await buildingPermitService.RemoveDocumentFromBuildingPermit(bpm) ? 200 : 500;

            return RedirectToAction("GetBuildingPermitPage", "Administrator", new {buildingPermitId});
        }

        [HttpGet("AddDocumentToPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddDocumentToPermitPage()
        {
            int buildingPermitId = (int)(TempData["BuildingPermitId"] ?? 0);

            BuildingPermit? bp = await buildingPermitService.GetBuildingPermitById(buildingPermitId);

            if (bp == null)
            {
                return NotFound();
            }

            AdministratorDataViewModel admin = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
            admin.BuildingPermitDocument = new() { BuildingPermitId = buildingPermitId };
            TempData["BuildingPermitId"] = buildingPermitId;
            return View("AddDocumentToPermit", admin);
        }

        [HttpPost("AddDocumentToPermit")]
        [Authorize(Roles = "Construction Administrator")]
        public async Task<IActionResult> AddDocumentToPermit(AdministratorDataViewModel model)
        {
            int buildingPermitId = (int)(TempData["BuildingPermitId"] ?? 0);

            BuildingPermit? bp = await buildingPermitService.GetBuildingPermitById(buildingPermitId);

            if (bp == null)
            {
                return NotFound();
            }

            BuildingPermitDocument bpm = model.BuildingPermitDocument!;

            if (bpm.BuildingPermitId != buildingPermitId)
            {
                return Forbid();
            }

            if ((await buildingPermitService.HasDocumentWithSuchNameAndPermit(bpm)))
            {
                ModelState.AddModelError("CantAdd", "Document with such name already added to permit");
            }

            if (!ModelState.IsValid)
            {
                AdministratorDataViewModel admin = new(await EmployeeDataViewModel.CreateUser(claimHelper, cache, employeeService));
                admin.BuildingPermitDocument = bpm;
                TempData["BuildingPermitId"] = buildingPermitId;
                return View("AddDocumentToPermit", admin);
            }

            Response.StatusCode = await buildingPermitService.AddDocumentToBuildingPermit(bpm) ? 200 : 500;

            return RedirectToAction("GetBuildingPermitPage", "Administrator", new { buildingPermitId });
        }
    }
}