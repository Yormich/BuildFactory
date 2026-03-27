using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Models.ViewModels
{
    public class SalesmanDataViewModel : EmployeeDataViewModel
    {

        public List<ConstructionApplication>? ConstructionApplications { get; set; }

        public ConstructionApplication? ConstructionApplication { get; set; }

        public List<Customer>? Customers { get; set; } 

        public Customer? Customer { get; set; }

        public List<PaymentTransaction>? PaymentTransactions { get; set; }

        public PaymentTransaction? PaymentTransaction { get; set; }

        public List<BuildingPermit>? BuildingPermits  { get; set; }

        public SalesmanDataViewModel()
        {

        }

        public SalesmanDataViewModel(EmployeeDataViewModel employeeDataViewModel)
        {
            this.ActiveAction = employeeDataViewModel.ActiveAction;
            this.Actions = employeeDataViewModel.Actions;
            this.EmployeeData = employeeDataViewModel.EmployeeData;
            this.LoginInfo = employeeDataViewModel.LoginInfo;
        }
    }
}
