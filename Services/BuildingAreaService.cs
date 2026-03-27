using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class BuildingAreaService : IBuildingAreaService
    {
        private readonly BuildFactoryDbContext _db;
        public BuildingAreaService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public Task<IQueryable<BuildingArea>> GetVacantBuildingAreas()
        {
            return Task.FromResult
                (
                    _db.BuildingAreas.FromSqlInterpolated
                    (
                        $@"SELECT ba.* FROM building_area ba
                            WHERE ba.status = 'VACANT'::area_status"
                    ).AsQueryable()
                );
        }

        public Task<BuildingArea?> GetBuildingAreaBuildingTypes(int buildingAreaId)
        {
            return _db.BuildingAreas.FromSqlInterpolated
                (
                $@"SELECT ba.* FROM building_area ba
                    WHERE ba.building_area_id = {buildingAreaId}"
                )
                //get all possible to build by now
                .Include(ba => ba.BuildingPermits).ThenInclude(bp => bp.BuildingType)
                //get all listed in system
                .Include(ba => ba.BuildingTypes).FirstOrDefaultAsync();
        }

        public Task<IQueryable<BuildingArea>> GetAllBuildingAreas()
        {
            return Task.FromResult
                (
                    _db.BuildingAreas.FromSqlInterpolated
                    (
                        $@"SELECT ba.* FROM building_area ba"
                    ).AsQueryable()
                );
        }

        public Task<BuildingArea?> GetBuildingAreaById(int buildingAreaId)
        {
            return _db.BuildingAreas.FromSqlInterpolated
                (
                    $@"SELECT ba.* FROM building_area ba
                    WHERE ba.building_area_id = {buildingAreaId}"
                ).Include(ba => ba.AreaBuildingTypes).ThenInclude(abt => abt.BuildingType).FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteBuildingArea(int buildingAreaId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM building_area
                        WHERE building_area_id = {buildingAreaId}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> CreateBuildingArea(BuildingArea buildingArea)
        {
            try
            {
                string statusPgName = UtilityFunctions.GetEnumPgName(buildingArea.AreaStatus);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO building_area (city, address, status) VALUES
                        ({buildingArea.City}, {buildingArea.Address}, {statusPgName}::area_status)"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> UpdateBuildingArea(BuildingArea buildingArea)
        {
            try
            {
                string statusPgName = UtilityFunctions.GetEnumPgName(buildingArea.AreaStatus);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE building_area
                        SET city = {buildingArea.City}, address = {buildingArea.Address}, status = {statusPgName}::area_status
                        WHERE building_area_id = {buildingArea.Id}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public Task<IQueryable<BuildingType>> GetPossibleTypesToAdd(int buildingAreaId)
        {
            return Task.FromResult
                (
                    _db.BuildingTypes.FromSqlInterpolated
                    (
                        $@"SELECT bt.* FROM type_of_building bt
                            WHERE bt.building_type_id NOT IN
                            (
	                            SELECT babt.building_type_id FROM building_area_building_type babt
	                            WHERE babt.building_area_id = {buildingAreaId}
                            )"
                    ).AsQueryable()
                );
        }

        public async Task<bool> DeleteBuildingTypeFromBuildingArea(AreaBuildingType buildingType)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM building_area_building_type
                       WHERE building_area_id = {buildingType.AreaId} AND building_type_id = {buildingType.BuildingTypeId}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> AddBuildingTypeToBuildingArea(AreaBuildingType buildingType)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO building_area_building_type(building_area_id, building_type_id) VALUES
                        ({buildingType.AreaId}, {buildingType.BuildingTypeId})"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public Task<bool> IsAnyApplicationRegisteredForArea(int buildingAreaId)
        {
            return _db.ConstructionApplications.FromSqlInterpolated
                (
                $@"SELECT ca.* FROM construction_application ca
                    INNER JOIN building_permit bp ON bp.building_permit_id = ca.building_permit_id
                    INNER JOIN building_area ba ON ba.building_area_Id = bp.building_area_id
                    WHERE ba.building_area_id = {buildingAreaId}"
                ).AnyAsync();
        }
    }
}
