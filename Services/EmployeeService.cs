using BuildFactory.Models.DatabaseModels;
using BuildFactory.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly BuildFactoryDbContext _db;
        public EmployeeService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public Task<Employee> GetEmployeeDataByLogin(string login)
        {
            return _db.Employees.FromSqlInterpolated
                (
                $@"SELECT e.* FROM user_login_info uli
                    INNER JOIN employee e ON e.worker_login_id = uli.user_id
                    WHERE uli.email = {login} OR uli.username = {login}"
                ).Include(e => e.Worker)
                .ThenInclude(w => w!.WorkerPosition)
                .Include(e => e.WorkerLoginInfo)
                .ThenInclude(uli => uli!.UserType)
                .FirstAsync();
        }

        //public async Task<bool> RegisterEmployee(AuthenticationViewModel model)
        //{
        //    try
        //    {
        //        await _db.Database.ExecuteSqlInterpolatedAsync(
        //            @$"CALL register_employee(
        //                    {model.UserLoginInfo.UserName}, 
        //                    {model.UserLoginInfo.Email}, 
        //                    {model.NewPassword}, 
        //                    {model.WorkerInfo.FirstName}, 
        //                    {model.WorkerInfo.LastName}, 
        //                    {model.WorkerInfo.PhoneNumber}, 
        //                    {model.WorkerInfo.Salary}, 
        //                    {model.WorkerInfo.WorkerPositionId}::INTEGER, 
        //                    {model.UserLoginInfo.UserTypeId}::SMALLINT
        //                );"
        //            );
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}
    }
}
