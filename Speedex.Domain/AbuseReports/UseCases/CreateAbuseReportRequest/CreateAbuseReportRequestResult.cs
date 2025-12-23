using Speedex.Domain.Commons;

namespace Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

public abstract record CreateAbuseReportRequestResult: Result<CreateAbuseReportRequestSuccess, CreateAbuseReportRequestError> {}

public record CreateAbuseReportRequestSuccess(CreatedAbuseReportRequest AbuseReportRequest) : CreateAbuseReportRequestResult
{
    public CreatedAbuseReportRequest Value => AbuseReportRequest;
}

public abstract record CreateAbuseReportRequestError : CreateAbuseReportRequestResult;

public record CreateAbuseReportRequestTechnicalError(TechnicalError Error) : CreateAbuseReportRequestError;
public record CreateAbuseReportRequestValidationError(IReadOnlyList<ValidationError> Errors) : CreateAbuseReportRequestError;


public record CreatedAbuseReportRequest
{
    public required AbuseReportRequestId AbuseReportRequestId { get; init; }
}