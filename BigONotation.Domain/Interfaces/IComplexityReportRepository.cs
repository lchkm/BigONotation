namespace BigONotation.Domain.Interfaces;
using BigONotation.Domain.Entities.ComplexityReport;

// Интерфейс репозитория для работы с отчетами о сложности алгоритмов
public interface IComplexityReportRepository
{
    Task<ComplexityReport?> GetComplexityReportAsync(string algorithm);
    Task CreateComplexityReportAsync(ComplexityReport report);
}