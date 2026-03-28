using BigONotation.Application.DTOs.ComplexityReportDtos;

namespace BigONotation.Application.Interfaces;

public interface IComplexityAnalyzerService
{
    Task<ComplexityReportDtoResponse> AnalyzeComplexityAsync(string algorithm, CancellationToken token);
}