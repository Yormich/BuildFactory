using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class MaterialService : IMaterialService
    {
        private readonly BuildFactoryDbContext _db;
        public MaterialService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddNewMaterial(Material material)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO material(name, unit_type_id, cost_per_unit, amount_available) VALUES
                        ({material.MaterialName}, {material.UnitTypeId}, {material.CostPerUnit}, {material.AmountAvailable})"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return false;
            }
        }

        public async Task<bool> DeleteMaterialById(int materialId)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"DELETE FROM material
                       WHERE material_id = {materialId}"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return false;
            }
        }
        public Task<IQueryable<Material>> GetAllMaterials()
        {
            return Task.FromResult
                (
                    _db.Materials.FromSqlInterpolated
                    (
                        $@"SELECT m.* FROM material m"
                    ).Include(m => m.UnitType).AsQueryable()
                );
        }

        public Task<Material?> GetMaterialById(int materialId)
        {
            return _db.Materials.FromSqlInterpolated
                (
                $@"SELECT m.* FROM material m
                    WHERE m.material_id = {materialId}"
                ).FirstOrDefaultAsync();
        }

        public Task<Material?> GetMaterialByNameAndUnitType(Material material)
        {
            return _db.Materials.FromSqlInterpolated
                (
                $@"SELECT m.* FROM material m
                    WHERE m.name = {material.MaterialName} AND unit_type_id = {material.UnitTypeId} AND m.material_id <> {material.Id}"
                ).FirstOrDefaultAsync();
        }

        public Task<IQueryable<MaterialUnitType>> GetMaterialUnitTypes()
        {
            return Task.FromResult(
                    _db.MaterialUnitTypes.FromSqlInterpolated
                    (
                        $@"SELECT mut.* FROM material_unit_type mut"
                    ).AsQueryable()
                );
        }

        public async Task<bool> UpdateMaterial(Material material)
        {
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"UPDATE material
                        SET cost_per_unit = {material.CostPerUnit}, name = {material.MaterialName}, amount_available = {material.AmountAvailable},
                        unit_type_id = {material.UnitTypeId}
                        WHERE material_id = {material.Id}"
                    );
                return true;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return false;
            }
        }   
    }
}
