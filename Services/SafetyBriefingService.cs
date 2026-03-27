using BuildFactory.Models.DatabaseModels;
using BuildFactory.Utility;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BuildFactory.Services
{
    public class SafetyBriefingService : ISafetyBriefingService
    {
        private readonly BuildFactoryDbContext _db;
        private readonly ClaimHelper claimHelper;
        public SafetyBriefingService(BuildFactoryDbContext db, ClaimHelper claimHelper)
        {
            _db = db;
            this.claimHelper = claimHelper;
        }

        public async Task<bool> AddWorkerOnBriefing(int briefingId, long workerId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO safety_briefing_workers(safety_briefing_id, worker_id)
                       VALUES({briefingId}, {workerId})"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public Task<bool> CanChangeParticipantsList(int briefingId, long workerId)
        {
            return _db.SafetyBriefings.FromSqlInterpolated
                (
                    $@"SELECT sb.* FROM safety_briefing sb
                        INNER JOIN safety_briefing_workers sbw ON sbw.safety_briefing_id = sb.safety_briefing_id
                        INNER JOIN worker w ON w.worker_id = sbw.worker_id
                        INNER JOIN worker_position wp ON wp.worker_position_id = w.worker_position_id
                        WHERE sb.safety_briefing_id = {briefingId} AND sbw.worker_id = {workerId} AND wp.worker_position_name = 'Foreman'"
                ).AnyAsync();
        }

        public async Task<bool> CreateSafetyBriefing(SafetyBriefing briefing)
        {
            try
            {
                long employeeId = Convert.ToInt64(claimHelper.GetClaimValue(ClaimTypes.Sid));
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"SELECT create_safety_briefing({briefing.Topic}, {employeeId}, {briefing.DateOfBriefing})"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public Task<IQueryable<SafetyBriefing>> GetForemanBriefings(long foremanId)
        {
            return Task.FromResult
                (
                _db.SafetyBriefings.FromSqlInterpolated
                    (
                    $@"SELECT sb.* FROM safety_briefing sb
                        INNER JOIN safety_briefing_workers sbw ON sb.safety_briefing_id = sbw.safety_briefing_id
                        INNER JOIN worker w ON sbw.worker_id = w.worker_id
                        INNER JOIN worker_position wp ON wp.worker_position_id = w.worker_position_id
                        WHERE wp.worker_position_name = 'Foreman' AND w.worker_id = {foremanId}"
                    ).AsQueryable()
                );
        }

        public Task<SafetyBriefing?> GetSafetyBriefing(int briefingId)
        {
            return _db.SafetyBriefings.FromSqlInterpolated
                (
                $@"SELECT sb.* FROM safety_briefing sb
                   WHERE sb.safety_briefing_id = {briefingId}"
                ).Include(sb => sb.SafetyBriefingWorkers)
                .Include(sb => sb.WorkersOnBriefing)
                .ThenInclude(w => w.WorkerPosition)
                .FirstOrDefaultAsync();
        }

        public Task<bool> IsWorkerOnBriefing(int briefingId, long workerId)
        {
            return _db.SafetyBriefingWorkers.FromSqlInterpolated
                (
                $@"	SELECT sbw.* FROM safety_briefing_workers sbw
                	WHERE sbw.worker_id = {workerId} AND sbw.safety_briefing_id = {briefingId}"
                ).AnyAsync();
        }

        public async Task<bool> RemoveWorkerFromBriefing(int briefingId, long workerId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM safety_briefing_workers
                     WHERE worker_id = {workerId} AND safety_briefing_id = {briefingId}"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }
    }
}
