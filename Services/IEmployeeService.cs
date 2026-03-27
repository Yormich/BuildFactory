using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IEmployeeService
    {
        public Task<Employee> GetEmployeeDataByLogin(string login);
    }
}
