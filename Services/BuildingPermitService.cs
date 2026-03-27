using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class BuildingPermitService : IBuildingPermitService
    {
        private readonly BuildFactoryDbContext _db;

        public BuildingPermitService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddDocumentToBuildingPermit(BuildingPermitDocument document)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO building_permit_documents (building_permit_id, document_name) VALUES
                        ({document.BuildingPermitId}, {document.DocumentName})"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.ToString());
                return false;
            }
        }

        public async Task<bool> CreateBuildingPermit(BuildingPermit buildingPermit)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO building_permit (building_area_id, building_type_id) VALUES
                        ({buildingPermit.BuildingAreaId}, {buildingPermit.BuildingTypeId})"
                    );
                return true;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.ToString());
                return false;
            }
        }

        public async Task<bool> DeleteBuildingPermit(int buildingPermitId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM building_permit
                        WHERE building_permit_id = {buildingPermitId}"
                    );
                return true;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.ToString());
                return false;
            }
        }

        public Task<IQueryable<BuildingPermit>> GetAllBuildingPermits()
        {
            return Task.FromResult
                (
                _db.BuildingPermits.FromSqlInterpolated
                    (
                    $@"SELECT bp.* FROM building_permit bp"
                    ).Include(bp => bp.BuildingArea).Include(bp=> bp.BuildingType).AsQueryable()
                );
        }

        public Task<IQueryable<BuildingPermit>> GetAvailableBuildingPermits()
        {
            return Task.FromResult(
                _db.BuildingPermits.FromSqlInterpolated
                    (
                    $@"SELECT bp.* FROM building_permit bp
                        INNER JOIN building_area ba ON ba.building_area_id = bp.building_area_id
                        WHERE ba.status = 'VACANT'::area_status"
                    ).Include(bp => bp.BuildingArea)
                    .Include(bp => bp.BuildingType).AsQueryable()
                );
        }

        public Task<BuildingPermit?> GetBuildingPermitByAreaAndTypeInfo(int areaId, int typeId)
        {
            return _db.BuildingPermits.FromSqlInterpolated
                (
                $@"SELECT bp.* FROM building_permit bp
                    WHERE bp.building_area_id = {areaId} AND bp.building_type_id = {typeId}"
                ).FirstOrDefaultAsync();
        }

        public Task<BuildingPermit?> GetBuildingPermitById(int permitId)
        {
            return _db.BuildingPermits.FromSqlInterpolated
                (
                $@"SELECT bp.* FROM building_permit bp
                    WHERE bp.building_permit_id = {permitId}"
                ).Include(bp => bp.BuildingArea).Include(bp => bp.BuildingType).Include(bp => bp.BuildingPermitDocuments)
                .FirstOrDefaultAsync();
        }

        public Task<bool> HasDocumentWithSuchNameAndPermit(BuildingPermitDocument document)
        {
            return _db.BuildingPermitDocuments.FromSqlInterpolated
                (
                $@"SELECT bpm.* FROM building_permit_documents bpm
                    WHERE building_permit_id = {document.BuildingPermitId} AND document_name = {document.DocumentName}"
                ).AnyAsync();
        }

        public Task<bool> HasLinkedApplications(int buildingPermitId)
        {
            return _db.ConstructionApplications.FromSqlInterpolated
                (
                $@"SELECT ca.* FROM construction_application ca
                    INNER JOIN building_permit bp ON bp.building_permit_id = ca.building_permit_id
                    WHERE bp.building_permit_id = {buildingPermitId}"
                ).AnyAsync();
        }

        public Task<BuildingPermit?> IsBuildingPermitExistsAndAvailable(int permitId)
        {
            return _db.BuildingPermits.FromSqlInterpolated
                (
                $@"
                    SELECT bp.* FROM building_permit bp
                    INNER JOIN building_area ba ON ba.building_area_id = bp.building_area_id
                    WHERE ba.status = 'VACANT'::area_status AND bp.building_permit_id = {permitId}"
                ).FirstOrDefaultAsync();
        }

        public Task<bool> IsPermitWithAreaAndTypeExists(int areaId, int typeId)
        {
            return _db.BuildingPermits.FromSqlInterpolated
                (
                $@"SELECT bp.* FROM building_permit bp
                    WHERE bp.building_area_id = {areaId} AND bp.building_type_id = {typeId}"
                ).AnyAsync();
        }

        public async Task<bool> RemoveDocumentFromBuildingPermit(BuildingPermitDocument document)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM building_permit_documents
                        WHERE building_permit_id = {document.BuildingPermitId} AND document_name = {document.DocumentName}"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.ToString());
                return false;
            }
        }
    }
}
