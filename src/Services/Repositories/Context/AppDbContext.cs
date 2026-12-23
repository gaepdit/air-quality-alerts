using Microsoft.EntityFrameworkCore;
using Services.Repositories.Alerts;
using Services.Repositories.MailRetrieval;

namespace Services.Repositories.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AlertMessageRecord> AlertMessageRecords { get; set; } = null!;
    public DbSet<AlertRecord> AlertRecords { get; set; } = null!;
    public DbSet<RetrievalRecord> RetrievalRecords { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AlertMessageRecord>(r => r.ComplexProperty(e => e.AlertMessage, e => e.ToJson()));
        modelBuilder.Entity<AlertRecord>(r => r.ComplexProperty(e => e.Bulletin, e => e.ToJson()));
    }
}
