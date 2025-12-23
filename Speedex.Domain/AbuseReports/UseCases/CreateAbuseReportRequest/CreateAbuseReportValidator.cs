using Speedex.Domain.Commons;

namespace Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;

public class CreateAbuseReportRequestValidator : IValidator<CreateAbuseReportRequestCommand>
{
    public ValidationResult<CreateAbuseReportRequestCommand> Validate(CreateAbuseReportRequestCommand command)
    {
        var validationErrors = new List<ValidationError>();
        if (command.Threshold < 0)
        {
            validationErrors.Add(new ValidationError()
            {
                Code = "INVALID_THRESHOLD",
                Message = "Threshold must be non-negative."
            });
        }
        
        if (command.EndDate < command.StartDate)
        {
            validationErrors.Add(new ValidationError()
            {
                Code = "INVALID_DATE_RANGE",
                Message = "EndDate must be greater than or equal to StartDate."
            });
        }
        
        var now = DateTime.UtcNow;
        if (command.EndDate > new DateOnly(now.Year, now.Month, now.Day))
        {
            validationErrors.Add(new ValidationError()
            {
                Code = "INVALID_END_DATE",
                Message = "EndDate cannot be in the future."
            });
        }
        
        return validationErrors.Count != 0
            ? Invalid<CreateAbuseReportRequestCommand>.Create(validationErrors.ToArray())
            : Valid<CreateAbuseReportRequestCommand>.Create(command);
    }
}