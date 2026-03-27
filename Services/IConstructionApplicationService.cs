using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IConstructionApplicationService
    {
        public Task<IQueryable<ConstructionApplication>> GetConstructionApplicationsByCustomerId(long customerId);

        public Task<ConstructionApplication?> GetConstructionApplicationById(int applicationId);

        public Task<ConstructionApplication?> GetShallowConstructionApplicationById(int applicationId);

        public Task<bool> SetConstructionApplicationStatus(int applicationId, ApplicationStatus status);

        public Task<bool> CreateConstructionApplication(ConstructionApplication application);

        public Task<bool> UpdateConstructionApplicationParameters(ConstructionApplication application);

        public Task<IQueryable<ConstructionApplication>> GetApplicationsByStatus(ApplicationStatus status);

        public Task<bool> AddWorkerToConstructionApplication(int applicationId, long workerId);

        public Task<bool> RemoveWorkerFromConstructionApplication(int applicationId, long workerId);

        public Task<IQueryable<ConstructionApplication>> GetForemanRelatedApplications(long foremanId);

        public Task<(bool isSuccessful, string errorMessage)> UpdateConstructionStatus(int applicationId, ConstructionApplicationStatus status);
    }
}
