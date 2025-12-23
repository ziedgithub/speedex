using Speedex.Domain.AbuseReports.Repositories;
using Speedex.Domain.AbuseReports.Repositories.Dtos;
using Speedex.Domain.Commons;

namespace Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

public class CreateAbuseReportRequestCommandHandler: ICommandHandler<CreateAbuseReportRequestCommand, CreateAbuseReportRequestResult>
{
    private readonly IValidator<CreateAbuseReportRequestCommand> _commandValidator;
    private readonly IReportsRepository _reportsRepository;

    public CreateAbuseReportRequestCommandHandler(IReportsRepository reportsRepository ,IValidator<CreateAbuseReportRequestCommand> commandValidator)
    {
        _commandValidator = commandValidator;
        _reportsRepository = reportsRepository;
    }
    
    public CreateAbuseReportRequestResult Handle(CreateAbuseReportRequestCommand command,
        CancellationToken cancellationToken = default)
    {
        return _commandValidator.Validate(command).Match<CreateAbuseReportRequestResult>(valid =>
        {
            var createdAbuseReportRequest = valid.ToAbuseReportRequest();
            var savedAbuseReportRequestResult = _reportsRepository.Save(createdAbuseReportRequest);
            
            return savedAbuseReportRequestResult.Status == SaveReportRequestResult.SaveStatus.Success 
                ? new CreateAbuseReportRequestSuccess(
                    new CreatedAbuseReportRequest()
                    {
                        AbuseReportRequestId = createdAbuseReportRequest.AbuseReportRequestId
                    }
                )
                : new CreateAbuseReportRequestTechnicalError(new TechnicalError
                {
                    Code = "AbuseReportRequestCreationFailed",
                    Message = $"Failed to create abuse report request: {createdAbuseReportRequest.AbuseReportRequestId}"
                });
        }, invalid =>
            new CreateAbuseReportRequestValidationError(invalid.Errors.ToList())
        );
    }
}