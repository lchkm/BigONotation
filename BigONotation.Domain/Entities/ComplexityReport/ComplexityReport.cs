namespace BigONotation.Domain.Entities.ComplexityReport;
using BigONotation.Domain.Entities.Enums;
public class ComplexityReport
{
    public int Id { get; set; }
    public string Algorithm { get; set; }
    public ComplexityReportEnum TimeComplexity { get; set; }
    public ComplexityReportEnum SpaceComplexity { get; set; }
}