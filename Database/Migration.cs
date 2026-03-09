using System.Data;
using Dapper;

namespace SafeVault.Database;

public static class Migration
{
    public static void EnsureMigrated(IDbConnection dbConnection)
    {
        var sql = """
            CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                UserName VARCHAR(100),
                Email VARCHAR(100)
            );
        """;

        dbConnection.Execute(sql);
    }
}