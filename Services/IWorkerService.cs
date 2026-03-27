using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IWorkerService
    {
        public Task<IQueryable<Worker>> GetWorkersThatAreNotOnBriefing(int briefingId);

        public Task<IQueryable<Worker>> GetWorkersWithoutApplicationInProgress(string? wantedPosition = null);

        public Task<IQueryable<Worker>> GetAllWorkers();

        public Task<bool> SetStatusToWorker(long workerId, WorkerStatus status);

        public Task<Worker?> GetWorkerById(long workerId);
    }
}
