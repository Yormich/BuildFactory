using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IBuildingTypeService
    {
        public Task<IQueryable<BuildingType>> GetBuildingTypes();

        public Task<BuildingType?> GetBuildingTypeById(int buildingTypeId);

        public Task<BuildingType?> IsOtherTypeWithNameExists(string name);

        public Task<bool> DeleteBuildingType(int buildingTypeId);

        public Task<bool> CreateBuilding(BuildingType buildingType);

        public Task<bool> UpdateBuilding(BuildingType buildingType);

        public Task<IQueryable<Material>> GetPossibleForAdditionMaterials(int buildingTypeId);

        public Task<bool> HasAnyConstructionApplication(int buildingTypeId);

        public Task<bool> AddMaterialToBuildingType(BuildingTypeMaterial buildingTypeMaterial);

        public Task<bool> RemoveMaterialFromBuildingType(BuildingTypeMaterial buildingTypeMaterial);
    }
}
