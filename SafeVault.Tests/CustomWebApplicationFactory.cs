using System.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace SafeVault.Tests;

public class CustomWebApplicationFactory<TProgram>
    : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var dbConnectionDescriptor = services.Single(d => d.ServiceType == typeof(IDbConnection));
            services.Remove(dbConnectionDescriptor);

            services.AddSingleton<IDbConnection>(sp =>
            {
                var conn = new SqliteConnection("Data Source=:memory:");
                conn.Open();
                return conn;
            });
        });
        
        builder.UseEnvironment("Development");
    }
}
