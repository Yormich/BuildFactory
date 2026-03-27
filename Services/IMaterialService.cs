using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IMaterialService
    {
        public Task<IQueryable<Material>> GetAllMaterials();

        public Task<IQueryable<MaterialUnitType>> GetMaterialUnitTypes();

        public Task<bool> AddNewMaterial(Material material);

        public Task<Material?> GetMaterialById(int materialId);

        public Task<bool> UpdateMaterial(Material material);
        
        public Task<bool> DeleteMaterialById(int materialId);

        public Task<Material?> GetMaterialByNameAndUnitType(Material material); 
    }
}
