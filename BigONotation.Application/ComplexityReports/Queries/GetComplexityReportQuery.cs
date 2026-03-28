using MediatR;
using BigONotation.Application.DTOs.ComplexityReportDtos;

namespace BigONotation.Application.ComplexityReports.Queries;

// Команда для получения отчета о сложности алгоритма
public record GetComplexityReportQuery(string spaceComplexity, string timeComplexity) 
    : IRequest<ComplexityReportDtoResponse>;