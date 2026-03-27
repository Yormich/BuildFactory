using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Models.ViewModels
{
    public class ForemanDataViewModel : EmployeeDataViewModel
    {
        public List<ConstructionApplication>? ConstructionApplications { get; set; }

        public ConstructionApplication? ConstructionApplication { get; set; }

        public ConstructionApplicationStatus? ConstructionApplicationStatus { get; set; }

        public List<SafetyBriefing>? SafetyBriefings { get; set; }

        public SafetyBriefing? SafetyBriefing { get; set; }

        public List<Worker>? Workers { get; set; }

        public SafetyBriefingWorker? SafetyBriefingWorker { get; set; }

        public ConstructionApplicationWorker? ConstructionApplicationWorker { get; set; }

        public ForemanDataViewModel()
        {

        }

        public ForemanDataViewModel(EmployeeDataViewModel employeeDataViewModel)
        {
            this.ActiveAction = employeeDataViewModel.ActiveAction;
            this.Actions = employeeDataViewModel.Actions;
            this.EmployeeData = employeeDataViewModel.EmployeeData;
            this.LoginInfo = employeeDataViewModel.LoginInfo;
        }
    }
}
