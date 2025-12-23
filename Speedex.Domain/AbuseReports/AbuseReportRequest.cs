namespace Speedex.Domain.AbuseReports;

public record AbuseReportRequest
{
    public required AbuseReportRequestId AbuseReportRequestId { get; init; }
    public required int Threshold { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
}

public record AbuseReportRequestId(string Value);