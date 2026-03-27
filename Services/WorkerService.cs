using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly BuildFactoryDbContext _db;

        public WorkerService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public Task<IQueryable<Worker>> GetAllWorkers()
        {
            return Task.FromResult
                (
                _db.Workers.FromSqlInterpolated
                (
                    $@"SELECT w.* FROM worker w"
                ).Include(w => w.WorkerPosition).Include(w => w.Employee).AsQueryable()
                );
        }

        public Task<Worker?> GetWorkerById(long workerId)
        {
            return _db.Workers.FromSqlInterpolated
                (
                $@"SELECT w.* FROM worker w 
                    WHERE w.worker_id = {workerId}"
                ).Include(w => w.WorkerPosition).Include(w => w.Employee).FirstOrDefaultAsync();
        }

        public Task<IQueryable<Worker>> GetWorkersThatAreNotOnBriefing(int briefingId)
        {
            return Task.FromResult(_db.Workers.FromSqlInterpolated
                (
                $@"SELECT w.* FROM worker w
                    WHERE w.worker_id NOT IN 
                    (
	                    SELECT sbw.worker_id FROM safety_briefing_workers sbw
	                    WHERE sbw.safety_briefing_id = {briefingId} AND w.status = 'WORKING'"
                ).Include(w => w.WorkerPosition).AsQueryable());
        }

        public Task<IQueryable<Worker>> GetWorkersWithoutApplicationInProgress(string? wantedPosition = null)
        {
            string position = wantedPosition ?? "Construction Worker";
            return Task.FromResult
                (
                    _db.Workers.FromSqlInterpolated
                    (
                        $@"SELECT w.* FROM worker w
                        INNER JOIN worker_position wp ON wp.worker_position_id = w.worker_position_id
                        WHERE wp.worker_position_name = {position} AND w.status = 'WORKING' AND w.worker_id NOT IN
                        (
	                        SELECT wInner.worker_id FROM worker wInner
	                        INNER JOIN construction_application_workers caw ON caw.worker_id = wInner.worker_id
	                        INNER JOIN construction_application ca ON ca.application_id = caw.application_id
	                        WHERE ca.status = 'IN PROGRESS'
                        )"
                    ).Include(w => w.WorkerPosition).AsQueryable()
                );
        }

        public async Task<bool> SetStatusToWorker(long workerId, WorkerStatus status)
        {
            try
            {
                string pgName = UtilityFunctions.GetEnumPgName(status);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE worker
                        SET status = {pgName}::worker_status
                        WHERE worker_id = {workerId}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }
    }
    }
