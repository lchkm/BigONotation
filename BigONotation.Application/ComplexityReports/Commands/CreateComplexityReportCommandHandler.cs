using MediatR;

namespace BigONotation.Application.ComplexityReports.Commands;
using BigONotation.Application.DTOs;
using BigONotation.Domain.Interfaces;
using BigONotation.Domain.Entities.ComplexityReport;
using BigONotation.Application.Interfaces;
using Domain.Entities.Enums;

public class CreateComplexityReportCommandHandler : IRequestHandler<CreateComplexityReportCommand, ComplexityReportDtoRequest>
{
    private readonly IComplexityReportRepository _complexityReportRepository;
    private readonly IComplexityAnalyzerService _complexityAnalyzerService;

    public CreateComplexityReportCommandHandler(IComplexityReportRepository complexityReportRepository, 
        IComplexityAnalyzerService complexityAnalyzerService)
    {
        _complexityReportRepository = complexityReportRepository;
        _complexityAnalyzerService = complexityAnalyzerService;
    }

    public async Task<ComplexityReportDtoRequest> Handle(CreateComplexityReportCommand command, CancellationToken token)
    {
        // Логика для создания отчета о сложности алгоритма
        // Например, можно вызвать сервис для анализа алгоритма и получения его сложности
        var complexityReportDto = new ComplexityReportDtoRequest(command.algorithm, "ON", "O1"); // Здесь нужно заменить на реальную логику анализа

        // Сохранение отчета в репозитории
        await _complexityReportRepository.CreateComplexityReportAsync(new ComplexityReport
        {
            Algorithm = complexityReportDto.Algorithm,
            TimeComplexity = Enum.Parse<ComplexityReportEnum>(complexityReportDto.TimeComplexity),
            SpaceComplexity = Enum.Parse<ComplexityReportEnum>(complexityReportDto.SpaceComplexity)
        });

        return complexityReportDto;
    }
}
    