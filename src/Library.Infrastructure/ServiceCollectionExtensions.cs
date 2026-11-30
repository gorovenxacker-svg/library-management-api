using Library.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLibraryInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Library")
            ?? "Data Source=library.db";

        services.AddDbContext<LibraryDbContext>(options =>
        {
            if (configuration["Database:Host"] is string host)
            {
                var postgres = new Npgsql.NpgsqlConnectionStringBuilder
                {
                    Host = host,
                    Database = configuration["Database:Name"],
                    Username = configuration["Database:User"],
                    Password = configuration["Database:Password"]
                };

                options.UseNpgsql(postgres.ConnectionString);
            }
            else
            {
                options.UseSqlite(connectionString);
            }
        });
        services.AddScoped<ICatalogRepository, EfCatalogRepository>();

        return services;
    }
}
