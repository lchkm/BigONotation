using BigONotation.Domain.Entities.ComplexityReport;
using BigONotation.Domain.Interfaces;
using BigONotation.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BigONotation.Infrastructure.Repositories;
public class ComplexityReportRepository : IComplexityReportRepository
{
    private readonly ComplexityDbContext _context;

    public ComplexityReportRepository(ComplexityDbContext context)
    {
        _context = context;
    }

    public async Task<ComplexityReport?> GetComplexityReportAsync(string algorithm)
    {
        return await _context.ComplexityReports.FirstOrDefaultAsync(r => r.Algorithm == algorithm);
    }

    public async Task CreateComplexityReportAsync(ComplexityReport report)
    {
        _context.ComplexityReports.Add(report);
        await _context.SaveChangesAsync();
    }
}