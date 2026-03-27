using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class BuildingTypeService : IBuildingTypeService
    {
        private readonly BuildFactoryDbContext _db;

        public BuildingTypeService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddMaterialToBuildingType(BuildingTypeMaterial buildingTypeMaterial)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO building_type_materials (building_type_id, material_id, amount) VALUES
                        ({buildingTypeMaterial.BuildingTypeId}, {buildingTypeMaterial.MaterialId}, {buildingTypeMaterial.Amount})"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return false;
            }
        }

        public async Task<bool> CreateBuilding(BuildingType bt)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO type_of_building(type_name, appointment, cost, construction_period, number_of_floors, quadrature) VALUES
                        ({bt.Name}, {bt.Appointment}, {bt.Cost}, {bt.ConstructionPeriod}, {bt.NumberOfFloors}, {bt.Quadrature})"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return false;
            }
        }

        public async Task<bool> DeleteBuildingType(int buildingTypeId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM type_of_building bt
                        WHERE bt.building_type_id = {buildingTypeId}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return false;
            }
        }

        public Task<BuildingType?> GetBuildingTypeById(int buildingTypeId)
        {
            return _db.BuildingTypes.FromSqlInterpolated
                (
                $@"SELECT bt.* FROM type_of_building bt
                    WHERE bt.building_type_id = {buildingTypeId}"
                ).Include(bt => bt.BuildingTypeMaterials).ThenInclude(btm => btm.Material)
                .ThenInclude(m => m.UnitType).FirstOrDefaultAsync();
        }

        public Task<IQueryable<BuildingType>> GetBuildingTypes()
        {
            return Task.FromResult(_db.BuildingTypes.FromSqlInterpolated
                (
                $@"SELECT bt.* FROM type_of_building bt"
                ));
        }

        public Task<IQueryable<Material>> GetPossibleForAdditionMaterials(int buildingTypeId)
        {
            return Task.FromResult
                (
                    _db.Materials.FromSqlInterpolated
                    (
                        $@"SELECT m.* FROM material m
                            WHERE m.material_id NOT IN
                            (
	                            SELECT btm.material_id FROM building_type_materials btm
	                            WHERE btm.building_type_id = {buildingTypeId}
                            )"
                    ).Include(m => m.UnitType).AsQueryable()
                );
        }

        public Task<bool> HasAnyConstructionApplication(int buildingTypeId)
        {
            return _db.BuildingTypes.FromSqlInterpolated
                (
                $@"SELECT DISTINCT bt.* FROM type_of_building bt
                    INNER JOIN building_permit bp ON bp.building_type_id = bt.building_type_id
                    INNER JOIN construction_application ca ON ca.building_permit_id = bp.building_permit_id
                    WHERE bt.building_type_id = {buildingTypeId}"
                ).AnyAsync();
        }

        public Task<BuildingType?> IsOtherTypeWithNameExists(string name)
        {
            return _db.BuildingTypes.FromSqlInterpolated
                (
                $@"SELECT bt.* FROM type_of_building bt
                    WHERE type_name = {name}"
                ).FirstOrDefaultAsync();
        }

        public async Task<bool> RemoveMaterialFromBuildingType(BuildingTypeMaterial buildingTypeMaterial)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM building_type_materials
                        WHERE building_type_id = {buildingTypeMaterial.BuildingTypeId} AND material_id = {buildingTypeMaterial.MaterialId}"
                    );
                return true;
            }
            catch(Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return false;
            }
        }

        public async Task<bool> UpdateBuilding(BuildingType buildingType)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE type_of_building bt
                    SET type_name = {buildingType.Name}, appointment = {buildingType.Appointment}, cost = {buildingType.Cost}, 
                        construction_period = {buildingType.ConstructionPeriod}, 
                    number_of_floors = {buildingType.NumberOfFloors}, quadrature = {buildingType.Quadrature}
                    WHERE building_type_id = {buildingType.Id}"
                    );
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return false;
            }
        }
    }
}
