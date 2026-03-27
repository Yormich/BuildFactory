namespace BuildFactory.Services
{
    public interface IDBConnectionProvider
    {
        public string GetConnection(HttpContext? context);
    }
}
