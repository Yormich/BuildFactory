using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IUserTypeService
    {
        public Task<UserType> GetUserTypeByUserId(long userId);
    }
}
