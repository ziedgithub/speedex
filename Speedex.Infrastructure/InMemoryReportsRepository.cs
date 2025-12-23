using Speedex.Domain.AbuseReports;
using Speedex.Domain.AbuseReports.Repositories;
using Speedex.Domain.AbuseReports.Repositories.Dtos;

namespace Speedex.Infrastructure;

public class InMemoryReportsRepository : IReportsRepository
{
    private readonly Dictionary<AbuseReportRequestId, AbuseReportRequest> _reports = new();

    public SaveReportRequestResult Save(AbuseReportRequest abuseReportRequest)
    {
        if (_reports.TryAdd(abuseReportRequest.AbuseReportRequestId, abuseReportRequest))
        {
            return new SaveReportRequestResult
            {
                Status = SaveReportRequestResult.SaveStatus.Success,
            };
        }

        return new SaveReportRequestResult()
        {
            Status = SaveReportRequestResult.SaveStatus.Failed,
        };
    }
}