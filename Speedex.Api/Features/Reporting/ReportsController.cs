using Microsoft.AspNetCore.Mvc;
using Speedex.Api.Features.Commons;
using Speedex.Api.Features.Reporting.Mappers;
using Speedex.Api.Features.Reporting.Requests;
using Speedex.Domain.AbuseReports.UseCases.CreateAbuseReportRequest;
using Speedex.Domain.Commons;

namespace Speedex.Api.Features.Reporting;

[ApiController]
[Route("abuse-detection-reports")]
public class ReportsController: ControllerBase
{
    
    [HttpPost]
    public IActionResult CreateAbuseReportRequest(
        [FromBody] CreateAbuseReportRequestBody request,
        [FromServices] ICommandHandler<CreateAbuseReportRequestCommand, CreateAbuseReportRequestResult> handler)
    {
        var commandResult = handler.Handle(request.ToCommand());
        
        return commandResult.Match<IActionResult>(
            onSuccess: success => Created(
                $"/Reports?AbuseReportRequestId={success.Value.AbuseReportRequestId?.Value}", null),
            onFailure: error => error switch
            {
                CreateAbuseReportRequestValidationError validationError => HandleValidationError(validationError),
                CreateAbuseReportRequestTechnicalError technicalError => HandleTechnicalError(technicalError),
            }
        );
    }
    
    private BadRequestObjectResult HandleValidationError(CreateAbuseReportRequestValidationError validationError)
    {
        var problemDetails = validationError.Errors.ToBadRequest();
        return BadRequest(problemDetails);
    }
    
    private BadRequestObjectResult HandleTechnicalError(CreateAbuseReportRequestTechnicalError validationError)
    {
        var problemDetails = validationError.Error.ToInternalServerError();
        return BadRequest(problemDetails);
    }
}