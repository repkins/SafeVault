using System.Data;
using Dapper;

namespace SafeVault.Database;

public static class Seeder
{
    public static void Seed(IDbConnection dbConnection)
    {
        var userCount = dbConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Users");
        if (userCount == 0)
        {
            var passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword("change_me");
            dbConnection.Execute("INSERT INTO Users (UserID, UserName, Email, PasswordHash, Role) VALUES (1, @UserName, @Email, @PasswordHash, @Role)",
                new { UserName = "admin", Email = "admin@example.com", PasswordHash = passwordHash, Role = "Admin" });
        }
    }
}
