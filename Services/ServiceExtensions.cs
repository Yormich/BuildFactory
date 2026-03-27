using BuildFactory.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace BuildFactory.Services
{
    public static class ServiceExtensions
    {
        public static void ConfigureServices(this IServiceCollection services, ConfigurationManager config)
        {
            services.AddControllersWithViews();

            //Authentication and authorization
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateAudience = true,
                        ValidAudience = config["Jwt:Audience"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                        ValidateIssuer = true,
                        ValidIssuer = config["Jwt:Issuer"],
                    };
                });


            services.AddAuthorization();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
            });

            services.AddHttpContextAccessor();

            services.AddMemoryCache();

           // services.AddSingleton<IIFileProvider, BaseFileProvider>();

            services.AddScoped<ClaimHelper>();

            //Database services
            services.AddDbContext<BuildFactoryDbContext>();

            services.AddSingleton<IDBConnectionProvider, PostgreSQLConnectionProvider>();

            services.AddTransient<IUserTypeService, UserTypeService>();
            services.AddTransient<IUserLoginInfoService, UserService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<IEmployeeService, EmployeeService>();
            services.AddTransient<IConstructionApplicationService, ConstructionApplicationService>();
            services.AddTransient<IBuildingAreaService, BuildingAreaService>();
            services.AddTransient<IBuildingPermitService, BuildingPermitService>();
            services.AddTransient<ISafetyBriefingService, SafetyBriefingService>();
            services.AddTransient<IWorkerService, WorkerService>();
            services.AddTransient<IPaymentTransactionService, PaymentTransactionService>();
            services.AddTransient<IMaterialService, MaterialService>();
            services.AddTransient<IBuildingTypeService, BuildingTypeService>();
        }
    }
}
