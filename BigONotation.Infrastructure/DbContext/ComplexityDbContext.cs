using BigONotation.Domain.Entities.ComplexityReport;
using Microsoft.EntityFrameworkCore;

namespace BigONotation.Infrastructure.Data.Contexts;

public class ComplexityDbContext : DbContext
{

    public ComplexityDbContext(DbContextOptions<ComplexityDbContext> options) : base(options) { }

    public DbSet<ComplexityReport> ComplexityReports => Set<ComplexityReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Рекомендуемая практика: разнести таблицы разных контекстов по разным схемам в БД
        modelBuilder.HasDefaultSchema("analytics"); 

        modelBuilder.Entity<ComplexityReport>().HasKey(u => u.Id);
        modelBuilder.Entity<ComplexityReport>().Property(u => u.Algorithm).IsRequired();
        modelBuilder.Entity<ComplexityReport>().Property(u => u.TimeComplexity).IsRequired();
        modelBuilder.Entity<ComplexityReport>().Property(u => u.SpaceComplexity).IsRequired();

        base.OnModelCreating(modelBuilder);
    }
}