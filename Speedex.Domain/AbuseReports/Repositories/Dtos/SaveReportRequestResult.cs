namespace Speedex.Domain.AbuseReports.Repositories.Dtos;

public record SaveReportRequestResult
{
    public SaveStatus Status { get; init; }

    public enum SaveStatus
    {
        Success,
        Failed,
    }
}