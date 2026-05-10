using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SqlServerVectorSearch.Sample.Data;

public class BloggingContextFactory : IDesignTimeDbContextFactory<BloggingContext>
{
    public BloggingContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .AddUserSecrets<BloggingContextFactory>(optional: true)
            .Build();

        var connectionString =
            configuration.GetConnectionString("SqlServer")
            ?? "Server=localhost;Database=VectorSearchSample;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<BloggingContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new BloggingContext(options);
    }
}
