using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IBuildingAreaService
    {
        public Task<IQueryable<BuildingArea>> GetVacantBuildingAreas();
        public Task<BuildingArea?> GetBuildingAreaBuildingTypes(int buildingAreaId);

        public Task<bool> IsAnyApplicationRegisteredForArea(int buildingAreaId);

        public Task<IQueryable<BuildingArea>> GetAllBuildingAreas();

        public Task<BuildingArea?> GetBuildingAreaById(int buildingAreaId);

        public Task<bool> DeleteBuildingArea(int buildingAreaId);

        public Task<bool> CreateBuildingArea(BuildingArea buildingArea);

        public Task<bool> UpdateBuildingArea(BuildingArea buildingArea);

        public Task<IQueryable<BuildingType>> GetPossibleTypesToAdd(int buildingAreaId);

        public Task<bool> DeleteBuildingTypeFromBuildingArea(AreaBuildingType buildingType);

        public Task<bool> AddBuildingTypeToBuildingArea(AreaBuildingType buildingType);
    }
}
