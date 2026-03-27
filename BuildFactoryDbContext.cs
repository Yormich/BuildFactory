using BuildFactory.Models.DatabaseModels;
using BuildFactory.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.NameTranslation;

namespace BuildFactory
{
    public class BuildFactoryDbContext : DbContext
    {
        private readonly IHttpContextAccessor contextAccessor;
        private readonly IDBConnectionProvider connectionProvider;


        public DbSet<UserType> UserTypes { get; private set; }

        public DbSet<UserLoginInfo> UserLogins { get; private set; }

        public DbSet<Customer> Customers { get; private set; }

        public DbSet<WorkerPosition> WorkerPositions { get; private set; }

        public DbSet<Worker> Workers { get; private set; }

        public DbSet<BuildingType> BuildingTypes { get; private set; }  

        public DbSet<MaterialUnitType> MaterialUnitTypes { get; private set; }

        public DbSet<Material> Materials { get; private set; }  

        public DbSet<BuildingTypeMaterial> BuildingTypeMaterials { get; private set; }

        public DbSet<BuildingArea> BuildingAreas { get; private set; } 

        public DbSet<AreaBuildingType> AreaBuildingTypes { get; private set; }

        public DbSet<Employee> Employees { get; private set; } 

        public DbSet<BuildingPermit> BuildingPermits { get; private set; }

        public DbSet<BuildingPermitDocument> BuildingPermitDocuments { get; private set; }

        public DbSet<ConstructionApplication> ConstructionApplications { get; private set; }

        public DbSet<PaymentTransaction> PaymentTransactions { get; private set; }

        public DbSet<ConstructionApplicationWorker> ConstructionApplicationWorkers { get; private set; }

        public DbSet<ConstructionApplicationStatus> ConstructionApplicationStatuses { get; private set; }

        public DbSet<SafetyBriefing> SafetyBriefings { get; private set; }

        public DbSet<SafetyBriefingWorker> SafetyBriefingWorkers { get; private set; }

        public DbSet<ConstructionApplicationReview> ConstructionApplicationReviews { get; private set; }

        public BuildFactoryDbContext(IHttpContextAccessor contextAccessor, IDBConnectionProvider connectionProvider) : base()
        {
            this.contextAccessor = contextAccessor;
            this.connectionProvider = connectionProvider;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();

            HttpContext? context = contextAccessor.HttpContext;
            string connectionString = connectionProvider.GetConnection(context);
            Console.WriteLine($"Connection string: {connectionString}");
            optionsBuilder.UseNpgsql(connectionString, (options) =>
            {
                options.UseNodaTime();
                options.MapEnum<CustomerStatus>("customer_status");
                options.MapEnum<WorkerStatus>("worker_status");
                options.MapEnum<AreaStatus>("area_status");
                options.MapEnum<ApplicationStatus>("application_status");
                options.MapEnum<PaymentStatus>("payment_status");
                options.MapEnum<ConstructionStatus>("construction_status");
            });
            optionsBuilder.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
                .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureUserType(modelBuilder.Entity<UserType>());

            ConfigureUserLoginInfo(modelBuilder.Entity<UserLoginInfo>());

            ConfigureCustomer(modelBuilder.Entity<Customer>());

            ConfigureWorkerPosition(modelBuilder.Entity<WorkerPosition>());

            ConfigureWorker(modelBuilder.Entity<Worker>());

            ConfigureBuildingType(modelBuilder.Entity<BuildingType>());

            ConfigureMaterialUnitType(modelBuilder.Entity<MaterialUnitType>());

            ConfigureMaterial(modelBuilder.Entity<Material>());

            ConfigureBuildingTypeMaterial(modelBuilder.Entity<BuildingTypeMaterial>());

            ConfigureBuildingArea(modelBuilder.Entity<BuildingArea>());

            ConfigureAreaBuildingType(modelBuilder.Entity<AreaBuildingType>());

            ConfigureEmployee(modelBuilder.Entity<Employee>());

            ConfigureBuildingPermit(modelBuilder.Entity<BuildingPermit>());

            ConfigureBuildingPermitDocument(modelBuilder.Entity<BuildingPermitDocument>());

            ConfigureConstructionApplication(modelBuilder.Entity<ConstructionApplication>());

            ConfigurePaymentTransaction(modelBuilder.Entity<PaymentTransaction>());

            ConfigureConstructionApplicationWorker(modelBuilder.Entity<ConstructionApplicationWorker>());

            ConfigureConstructionApplicationStatus(modelBuilder.Entity<ConstructionApplicationStatus>());

            ConfigureSafetyBriefing(modelBuilder.Entity<SafetyBriefing>());

            ConfigureSafetyBriefingWorker(modelBuilder.Entity<SafetyBriefingWorker>());

            ConfigureConstructionApplicationReview(modelBuilder.Entity<ConstructionApplicationReview>());
        }

        private void ConfigureConstructionApplicationReview(EntityTypeBuilder<ConstructionApplicationReview> car)
        {
            car.HasOne(car => car.ConstructionApplication).WithOne(ca => ca.ConstructionApplicationReview);            
        }

        private void ConfigureSafetyBriefingWorker(EntityTypeBuilder<SafetyBriefingWorker> sbw)
        {
            sbw.HasOne(sbw => sbw.SafetyBriefing).WithMany(sb => sb.SafetyBriefingWorkers);
            sbw.HasOne(sbw => sbw.Worker).WithMany(w => w.SafetyBriefingWorkers);
        }

        private void ConfigureSafetyBriefing(EntityTypeBuilder<SafetyBriefing> sb)
        {
            sb.HasMany(sb => sb.SafetyBriefingWorkers).WithOne(sbw => sbw.SafetyBriefing);
            sb.HasMany(sb => sb.WorkersOnBriefing).WithMany(w => w.PassedSafetyBriefings).UsingEntity<SafetyBriefingWorker>();
        }

        private void ConfigureConstructionApplicationStatus(EntityTypeBuilder<ConstructionApplicationStatus> cas)
        {
            cas.HasOne(cas => cas.ConstructionApplication).WithMany(ca => ca.ConstructionApplicationStatuses);
        }

        private void ConfigureConstructionApplicationWorker(EntityTypeBuilder<ConstructionApplicationWorker> caw)
        {
            caw.HasOne(caw => caw.ConstructionApplication).WithMany(ca => ca.ConstructionApplicationWorkers);
            caw.HasOne(caw => caw.Worker).WithMany(w => w.ConstructionApplicationWorkers);
        }

        private void ConfigurePaymentTransaction(EntityTypeBuilder<PaymentTransaction> pt)
        {
            pt.HasOne(pt => pt.ConstructionApplication).WithMany(ca => ca.PaymentTransactions);
        }

        private void ConfigureConstructionApplication(EntityTypeBuilder<ConstructionApplication> ca)
        {
            ca.HasOne(ca => ca.Customer).WithMany(c => c.ConstructionApplications);
            ca.HasOne(ca => ca.BuildingPermit).WithOne(bp => bp.ConstructionApplication);
            ca.HasMany(ca => ca.ConstructionApplicationWorkers).WithOne(caw => caw.ConstructionApplication);
            ca.HasMany(ca => ca.Workers).WithMany(w => w.ConstructionApplications).UsingEntity<ConstructionApplicationWorker>();
            ca.HasMany(ca => ca.PaymentTransactions).WithOne(pt => pt.ConstructionApplication);
            ca.HasMany(ca => ca.ConstructionApplicationStatuses).WithOne(cas => cas.ConstructionApplication);
            ca.HasOne(ca => ca.ConstructionApplicationReview).WithOne(car => car.ConstructionApplication);
        }

        private void ConfigureBuildingPermitDocument(EntityTypeBuilder<BuildingPermitDocument> bpm)
        {
            bpm.HasOne(bpm => bpm.BuildingPermit).WithMany(bp => bp.BuildingPermitDocuments);
        }

        private void ConfigureBuildingPermit(EntityTypeBuilder<BuildingPermit> bp)
        {
            bp.HasMany(bp => bp.BuildingPermitDocuments).WithOne(bpd => bpd.BuildingPermit);
            bp.HasOne(bp => bp.BuildingArea).WithMany(ba => ba.BuildingPermits);
            bp.HasOne(bp => bp.BuildingType).WithMany(bt => bt.BuildingPermits);
            bp.HasOne(bp => bp.ConstructionApplication).WithOne(ca => ca.BuildingPermit);
        }

        private void ConfigureEmployee(EntityTypeBuilder<Employee> e)
        {
            e.HasOne(e => e.WorkerLoginInfo).WithOne(uli => uli.Employee);
            e.HasOne(e => e.Worker).WithOne(w => w.Employee);
        }

        private void ConfigureAreaBuildingType(EntityTypeBuilder<AreaBuildingType> abt)
        {
            abt.HasOne(abt => abt.BuildingArea).WithMany(ba => ba.AreaBuildingTypes);
            abt.HasOne(abt => abt.BuildingType).WithMany(bt => bt.AreaBuildingTypes);
        }

        private void ConfigureBuildingArea(EntityTypeBuilder<BuildingArea> ba)
        {
            ba.HasMany(ba => ba.BuildingPermits).WithOne(bp => bp.BuildingArea);
            ba.HasMany(ba => ba.AreaBuildingTypes).WithOne(abt => abt.BuildingArea);
            ba.HasMany(ba => ba.BuildingTypes).WithMany(bt => bt.BuildingAreas).UsingEntity<AreaBuildingType>();
        }

        private void ConfigureBuildingTypeMaterial(EntityTypeBuilder<BuildingTypeMaterial> btm)
        {
            btm.HasOne(btm => btm.Material).WithMany(m => m.BuildingTypeMaterials);
            btm.HasOne(btm => btm.BuildingType).WithMany(bt => bt.BuildingTypeMaterials);
        }

        private void ConfigureMaterial(EntityTypeBuilder<Material> m)
        {
            m.HasOne(m => m.UnitType).WithMany(mut => mut.Materials);
            m.HasMany(m => m.BuildingTypeMaterials).WithOne(btm => btm.Material);
            m.HasMany(m => m.BuildingTypes).WithMany(bt => bt.Materials).UsingEntity<BuildingTypeMaterial>();
        }

        private void ConfigureMaterialUnitType(EntityTypeBuilder<MaterialUnitType> entityTypeBuilder)
        {
            entityTypeBuilder.HasMany(mut => mut.Materials).WithOne(m => m.UnitType);
        }

        private void ConfigureUserType(EntityTypeBuilder<UserType> userType)
        {
            userType.HasMany(ut => ut.UserLogins).WithOne(uli => uli.UserType);
        }

        private void ConfigureUserLoginInfo(EntityTypeBuilder<UserLoginInfo> userLoginInfo)
        {
            userLoginInfo.HasOne(uli => uli.UserType).WithMany(ut => ut.UserLogins);
            userLoginInfo.HasOne(uli => uli.Customer).WithOne(c => c.UserLoginInfo);
            userLoginInfo.HasOne(uli => uli.Employee).WithOne(e => e.WorkerLoginInfo);
        }

        private void ConfigureCustomer(EntityTypeBuilder<Customer> customer)
        {
            customer.HasOne(c => c.UserLoginInfo).WithOne(uli => uli.Customer);
            customer.HasMany(c => c.ConstructionApplications).WithOne(ca => ca.Customer);
        }
        
        private void ConfigureWorkerPosition(EntityTypeBuilder<WorkerPosition> workerPosition)
        {
            workerPosition.HasMany(wp => wp.Workers).WithOne(w => w.WorkerPosition);
        }

        private void ConfigureWorker(EntityTypeBuilder<Worker> worker)
        {
            worker.HasOne(w => w.WorkerPosition).WithMany(wp => wp.Workers);
            worker.HasMany(w => w.ConstructionApplicationWorkers).WithOne(caw => caw.Worker);
            worker.HasMany(w => w.SafetyBriefingWorkers).WithOne(saw => saw.Worker);

            worker.HasMany(w => w.ConstructionApplications).WithMany(ca => ca.Workers).UsingEntity<ConstructionApplicationWorker>();
            worker.HasMany(w => w.PassedSafetyBriefings).WithMany(sb => sb.WorkersOnBriefing).UsingEntity<SafetyBriefingWorker>();
        }

        private void ConfigureBuildingType(EntityTypeBuilder<BuildingType> buildingType)
        {
            buildingType.HasMany(bt => bt.BuildingPermits).WithOne(bp => bp.BuildingType);
            buildingType.HasMany(bt => bt.AreaBuildingTypes).WithOne(bat => bat.BuildingType);
            buildingType.HasMany(bt => bt.BuildingAreas).WithMany(ba => ba.BuildingTypes).UsingEntity<AreaBuildingType>();
            buildingType.HasMany(bt => bt.BuildingTypeMaterials).WithOne(btm => btm.BuildingType);
            buildingType.HasMany(bt => bt.Materials).WithMany(m => m.BuildingTypes).UsingEntity<BuildingTypeMaterial>();
        }
    }
}
