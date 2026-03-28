namespace BigONotation.Api.Controllers;
using BigONotation.Application.ComplexityReports.Commands;
using BigONotation.Application.ComplexityReports.Queries;
using BigONotation.Domain.Entities.ComplexityReport;
using BigONotation.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class ComplexityReportsControllers : ControllerBase
{

    private readonly IMediator _mediator;

    public ComplexityReportsControllers(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetComplexityReport([FromQuery] GetComplexityReportQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateComplexityReport([FromBody] CreateComplexityReportCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }
}