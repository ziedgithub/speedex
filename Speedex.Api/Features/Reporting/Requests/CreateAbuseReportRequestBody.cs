using System.ComponentModel.DataAnnotations;

namespace Speedex.Api.Features.Reporting.Requests;

public record CreateAbuseReportRequestBody
{
    [Required]
    public int? Threshold { get; init; }
    
    [Required]
    public DateOnly? StartDate { get; init; }
    
    [Required]
    public DateOnly? EndDate { get; init; }
}