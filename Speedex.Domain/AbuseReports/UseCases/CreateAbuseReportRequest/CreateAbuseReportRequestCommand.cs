using Speedex.Domain.Commons;

namespace Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

public record CreateAbuseReportRequestCommand: ICommand
{
    public required int Threshold { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
}