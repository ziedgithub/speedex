using Speedex.Domain.AbuseReports.Repositories.Dtos;

namespace Speedex.Domain.AbuseReports.Repositories;

public interface IReportsRepository
{
    public SaveReportRequestResult Save(AbuseReportRequest abuseReportRequest);
}