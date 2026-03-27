using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Models.ViewModels
{
    public class AdministratorDataViewModel : EmployeeDataViewModel
    {
        public List<Material>? Materials { get; set; }

        public Material? Material { get; set; }  

        public List<MaterialUnitType>? MaterialUnitTypes { get; set; }

        public List<BuildingPermit>? BuildingPermits { get; set; }

        public BuildingPermit? BuildingPermit { get; set; }

        public List<BuildingArea>? BuildingAreas { get; set; }

        public List<BuildingType>? BuildingTypes { get; set; }

        public BuildingPermitDocument? BuildingPermitDocument { get; set; }

        public BuildingArea? BuildingArea { get; set; }

        public List<AreaBuildingType>? AreaBuildingTypes { get; set; }

        public AreaBuildingType? AreaBuildingType { get; set; }

        public BuildingType? BuildingType { get; set; }

        public List<Customer>? Customers { get; set; }

        public Customer? Customer { get; set; }

        public ConstructionApplication? ConstructionApplication { get; set; }

        public BuildingTypeMaterial? BuildingTypeMaterial { get; set; }

        public List<Worker>? Workers { get; set; }

        //
        public UserLoginInfo? RegisterLoginInfo { get; set; }

        public AdministratorDataViewModel() { }

        public AdministratorDataViewModel(EmployeeDataViewModel employeeDataViewModel)
        {
            this.ActiveAction = employeeDataViewModel.ActiveAction;
            this.Actions = employeeDataViewModel.Actions;
            this.EmployeeData = employeeDataViewModel.EmployeeData;
            this.LoginInfo = employeeDataViewModel.LoginInfo;
        }
    }
}
