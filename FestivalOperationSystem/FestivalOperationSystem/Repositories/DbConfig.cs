namespace FestivalOperationSystem.Repositories
{
    /// <summary>
    /// Database connection settings, kept in one place.
    /// Points at SQL Server running in the Docker container "sqlserver-container" (port 1433),
    /// logging in with the SQL "sa" account because Windows login does not work with a container.
    /// To use LocalDB instead, swap in:
    /// "Server=(localdb)\MSSQLLocalDB;Database=Comp1551Coursework;Integrated Security=true;TrustServerCertificate=true"
    /// </summary>
    public static class DbConfig
    {
        // A constant in a .cs file, because only the .cs files are submitted (no separate config file).
        // TrustServerCertificate=true is needed because the container uses a self-signed certificate.
        public const string ConnectionString =
            @"Server=localhost,1433;Database=Comp1551Coursework;User Id=sa;Password=Phu20012006.;TrustServerCertificate=true";
    }
}
