using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IBuildingPermitService
    {
        public Task<IQueryable<BuildingPermit>> GetAvailableBuildingPermits();

        public Task<BuildingPermit?> GetBuildingPermitByAreaAndTypeInfo(int areaId, int typeId);

        public Task<BuildingPermit?> IsBuildingPermitExistsAndAvailable(int permitId);

        public Task<IQueryable<BuildingPermit>> GetAllBuildingPermits();

        public Task<BuildingPermit?> GetBuildingPermitById(int permitId);

        public Task<bool> CreateBuildingPermit(BuildingPermit buildingPermit);
        public Task<bool> DeleteBuildingPermit(int buildingPermitId);

        //  public Task<bool> UpdateBuildingPermit - dont think it's needed

        public Task<bool> AddDocumentToBuildingPermit(BuildingPermitDocument document);

        public Task<bool> HasLinkedApplications(int buildingPermitId);

        public Task<bool> IsPermitWithAreaAndTypeExists(int areaId, int typeId);

        public Task<bool> RemoveDocumentFromBuildingPermit(BuildingPermitDocument document);

        public Task<bool> HasDocumentWithSuchNameAndPermit(BuildingPermitDocument document);
    }
}
