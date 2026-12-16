using KycAggregation.Api.Exceptions;
using KycAggregation.Api.Models;
using KycAggregation.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace KycAggregation.Api.Controllers;

[ApiController]
[Route("kyc-data")]
public class KycController : ControllerBase
{
    public const string CustomerNotFoundMessage = "Customer data not found for the provided SSN.";
    public const string UnexpectedErrorMessage = "An unexpected error occurred while processing the request.";

    private readonly IKycAggregationService _kycAggregationService;
    private readonly ILogger<KycController> _logger;

    public KycController(IKycAggregationService kycAggregationService, ILogger<KycController> logger)
    {
        _kycAggregationService = kycAggregationService;
        _logger = logger;
    }

    [HttpGet("{ssn}")]
    public async Task<IActionResult> Get(string ssn, CancellationToken cancellationToken)
    {
        try
        {
            var data = await _kycAggregationService.GetBySsnAsync(ssn, cancellationToken);
            return Ok(data);
        }
        catch (CustomerNotFoundException exception)
        {
            _logger.LogWarning(exception, "KYC data was not found for {Ssn}.", ssn);
            return NotFound(new ApiError(CustomerNotFoundMessage));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogError(exception, "Failed to aggregate KYC data for {Ssn}.", ssn);
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiError(UnexpectedErrorMessage));
        }
    }
}
