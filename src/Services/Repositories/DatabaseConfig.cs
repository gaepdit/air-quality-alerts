using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services.Repositories.Alerts;
using Services.Repositories.Context;
using Services.Repositories.DevRepositories;
using Services.Repositories.MailRetrieval;

namespace Services.Repositories;

public static class DatabaseConfig
{
    public static void AddDatabase(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(connectionString)) throw new InvalidOperationException("No connection string found.");

        if (builder.Configuration.GetValue<bool>("DevMode"))
        {
            // The database gets built for verification purposes in dev even though the dev repositories don't use it yet.
            // TODO: Seed the dev database and remove the dev repositories.
            BuildDevDatabase(connectionString);
            return;
        }

        // Add Entity Framework DB context as a factory, so that it can be consumed by singleton services.
        // See https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#use-a-dbcontext-factory
        // (No migrations are used so an existing DB is required.)
        builder.Services.AddDbContextFactory<AppDbContext>(db =>
            db.UseSqlServer(connectionString, sqlServerOpts => sqlServerOpts.EnableRetryOnFailure()));
    }

    private static void BuildDevDatabase(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString);
        using var context = new AppDbContext(options.Options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
    }
}
