
using System.Security.Claims;

namespace BuildFactory.Services
{
    public class PostgreSQLConnectionProvider : IDBConnectionProvider
    {
        private readonly IConfiguration configuration;

        public PostgreSQLConnectionProvider(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GetConnection(HttpContext? context)
        {
            string role = context?.User.FindFirst(ClaimTypes.Role)?.Value ?? "Authenticator";

            string connectionString = configuration[$"PostgreSQLConnectionStrings:{role}"]!;
            return connectionString;
        }
    }
}
