using System.Data;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SafeVault.Tests;

public class WebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(configuration =>
        {
            // configuration.Configuration["ConnectionStrings"]["DefaultConnection"] = "Data Source=:inmemory:";
            // configuration.AddJsonFile("appsettings.json");
        });
    }
}
