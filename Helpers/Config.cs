namespace ECommerceApp.Helpers
{
    public static class Config
    {
        // Change YOUR_SERVER_NAME to your SQL Server instance
        // e.g. ".\SQLEXPRESS" or "localhost" or "(localdb)\MSSQLLocalDB"
        public const string ConnectionString =
            "Data Source=.;Initial Catalog=phase2DB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
    }
}