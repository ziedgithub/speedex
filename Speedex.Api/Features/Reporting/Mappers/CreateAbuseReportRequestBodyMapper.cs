using Speedex.Api.Features.Reporting.Requests;
using Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

namespace Speedex.Api.Features.Reporting.Mappers;

public static class CreateAbuseReportRequestBodyMapper
{
    public static CreateAbuseReportRequestCommand ToCommand(this CreateAbuseReportRequestBody bodyRequest)
    {
        return new CreateAbuseReportRequestCommand
        {
            Threshold = bodyRequest.Threshold!.Value,
            StartDate = bodyRequest.StartDate!.Value,
            EndDate = bodyRequest.EndDate!.Value
        };
    }
}