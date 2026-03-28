namespace BigONotation.Application.ComplexityReports.Commands;
using BigONotation.Application.DTOs;
using MediatR;

// Команда для создания отчета о сложности алгоритма
public record CreateComplexityReportCommand(string algorithm) : IRequest<ComplexityReportDtoRequest>;