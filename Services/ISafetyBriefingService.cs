using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface ISafetyBriefingService
    {
        public Task<IQueryable<SafetyBriefing>> GetForemanBriefings(long foremanId);

        public Task<SafetyBriefing?> GetSafetyBriefing(int briefingId);

        public Task<bool> IsWorkerOnBriefing(int briefingId, long workerId);

        public Task<bool> AddWorkerOnBriefing(int briefingId, long workerId);

        public Task<bool> RemoveWorkerFromBriefing(int briefingId, long workerId);

        public Task<bool> CanChangeParticipantsList(int briefingId, long workerId);

        public Task<bool> CreateSafetyBriefing(SafetyBriefing briefing);
    }
}
