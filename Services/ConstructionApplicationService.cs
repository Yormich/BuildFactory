using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;
using System;

namespace BuildFactory.Services
{
    public class ConstructionApplicationService : IConstructionApplicationService
    {
        private readonly BuildFactoryDbContext _db;
        public ConstructionApplicationService(BuildFactoryDbContext db)
        {
            this._db = db;
        }

        public async Task<bool> AddWorkerToConstructionApplication(int applicationId, long workerId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO construction_application_workers(application_id, worker_id)
                        VALUES({applicationId}, {workerId});"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public async Task<bool> CreateConstructionApplication(ConstructionApplication application)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO construction_application (customer_id, building_permit_id)
                        VALUES 
                        ({application.CustomerId}, {application.BuildingPermitId})"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public Task<IQueryable<ConstructionApplication>> GetApplicationsByStatus(ApplicationStatus status)
        {
            string pgStatusName = UtilityFunctions.GetEnumPgName(status);
            return Task.FromResult
                (
                    _db.ConstructionApplications.FromSqlInterpolated
                    (
                        $@"SELECT ca.* FROM construction_application ca
                            WHERE ca.status = {pgStatusName}::application_status"
                    ).Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingArea)
                    .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp.BuildingType)
                    .Include(ca => ca.Workers)
                    .AsQueryable()
                );
        }

        public async Task<ConstructionApplication?> GetConstructionApplicationById(int applicationId)
        {
            return await _db.ConstructionApplications

                // Building permit and area information
                .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingArea)

                // Building type and materials
                .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingType)
                .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingType)
                        .ThenInclude(bt => bt!.BuildingTypeMaterials)
                            .ThenInclude(btm => btm.Material)
                .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingType)
                        .ThenInclude(bt => bt!.BuildingTypeMaterials)
                            .ThenInclude(btm => btm.Material)
                                .ThenInclude(m => m!.UnitType)

                // Permit documents
                .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingPermitDocuments)

                // Payment transactions
                .Include(ca => ca.PaymentTransactions)
                // Status history
                .Include(ca => ca.ConstructionApplicationStatuses)

                // Workers assigned to the application
                .Include(ca => ca.ConstructionApplicationWorkers)
                    .ThenInclude(caw => caw.Worker)
                .Include(ca => ca.ConstructionApplicationWorkers)
                    .ThenInclude(caw => caw.Worker)
                        .ThenInclude(w => w!.WorkerPosition)

                .Include(ca => ca.ConstructionApplicationReview)
                .AsQueryable()
                .FirstOrDefaultAsync(ca => ca.Id == applicationId);
        }

        public Task<IQueryable<ConstructionApplication>> GetConstructionApplicationsByCustomerId(long customerId)
        {
            return Task.FromResult(
                    _db.ConstructionApplications.FromSqlInterpolated
                    (
                    $@"SELECT ca.* FROM construction_application ca
                        WHERE ca.customer_id = {customerId}
                        ORDER BY ca.application_date, ca.status, ca.payment_status DESC"
                    ).Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingArea)
                    .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingType).AsQueryable()
                );
        }

        public Task<IQueryable<ConstructionApplication>> GetForemanRelatedApplications(long foremanId)
        {
            return Task.FromResult
                (
                _db.ConstructionApplications.FromSqlInterpolated
                (
                    $@"SELECT ca.* FROM construction_application ca
                        INNER JOIN construction_application_workers caw ON caw.application_id = ca.application_id
                        INNER JOIN worker w ON w.worker_id = caw.worker_id
                        INNER JOIN worker_position wp ON wp.worker_position_id = w.worker_position_id
                        WHERE w.worker_id = {foremanId} AND wp.worker_position_name = 'Foreman' AND ca.status <> 'REJECTED'
                        ORDER BY ca.status"
                ).Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingArea)
                    .Include(ca => ca.BuildingPermit)
                    .ThenInclude(bp => bp!.BuildingType).AsQueryable()
                );
        }

        public Task<ConstructionApplication?> GetShallowConstructionApplicationById(int applicationId)
        {
            return _db.ConstructionApplications.AsQueryable().FirstOrDefaultAsync(ca => ca.Id == applicationId);
        }

        public async Task<bool> RemoveWorkerFromConstructionApplication(int applicationId, long workerId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM construction_application_workers
                        WHERE worker_id = {workerId} AND application_id = {applicationId}"
                    ); 
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public async Task<bool> SetConstructionApplicationStatus(int applicationId, ApplicationStatus status)
        {
            try
            {
                string attributePgName = UtilityFunctions.GetEnumPgName(status);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE construction_application
                        SET status = {attributePgName}::application_status
                        WHERE application_id = {applicationId}"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public async Task<bool> UpdateConstructionApplicationParameters(ConstructionApplication application)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE construction_application
                        SET building_permit_id = {application.BuildingPermitId}
                        WHERE application_id = {application.Id}"
                    );
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<(bool isSuccessful, string errorMessage)> UpdateConstructionStatus(int applicationId, ConstructionApplicationStatus status)
        {
            try
            {
                string statusPgName = UtilityFunctions.GetEnumPgName(status.ConstructionStatus);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"CALL update_construction_status
                        (
                        {applicationId},
                        {statusPgName}::CONSTRUCTION_STATUS,
                        {status.DateOfStatusChange}
                        )"
                    );
                return (true, string.Empty);
            }
            catch(Exception e)
            {
                return (false, e.Message);
            }
        }
    }
}
