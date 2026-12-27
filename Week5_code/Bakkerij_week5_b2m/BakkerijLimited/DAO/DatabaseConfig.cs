namespace BakkerijLimited.DAO
{
    public static class DatabaseConfig
    {

        // MySQL verbindingstring voorbeeld voor de BakkerijTestDb database
        public const string ConnectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=BakkerijTestDb;" +
            "User Id=bakkerij_app_user;" +
            "Password=AppUser_Strong!Passw0rd;";
    }
}
