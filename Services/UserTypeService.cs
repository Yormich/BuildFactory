using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class UserTypeService : IUserTypeService
    {
        private readonly BuildFactoryDbContext _db;

        public UserTypeService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public Task<UserType> GetUserTypeByUserId(long userId)
        {
            return _db.UserTypes.FromSqlInterpolated(
                $@"SELECT ut.* FROM user_login_info uli
                   INNER JOIN user_type ut ON uli.user_type_id = ut.user_type_id
                   WHERE uli.user_id = {userId}"
                ).FirstAsync();
        }
    }
}
