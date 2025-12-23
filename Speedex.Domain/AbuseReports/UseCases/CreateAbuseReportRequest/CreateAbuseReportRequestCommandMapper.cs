using Speedex.Domain.Commons;

namespace Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

public static class CreateAbuseReportRequestCommandMapper
{
    public static AbuseReportRequest ToAbuseReportRequest(this Valid<CreateAbuseReportRequestCommand> command)
    {
        var createdAbuseReportRequest = new AbuseReportRequest
        {
            AbuseReportRequestId = new AbuseReportRequestId(Guid.NewGuid().ToString()),
            Threshold = command.Value.Threshold,
            StartDate = command.Value.StartDate,
            EndDate = command.Value.EndDate,
        };
        return createdAbuseReportRequest;
    }
}