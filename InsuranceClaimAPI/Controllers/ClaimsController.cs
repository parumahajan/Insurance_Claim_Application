using InsuranceClaimAPI.Services;
using InsuranceClaimAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceClaimAPI.Controllers
    {
    [ApiController]
    [Route("api/claims")]
    public class ClaimsController : ControllerBase
        {
        private readonly IClaimService _service;
        private readonly ILogger<ClaimsController> _logger;

        public ClaimsController(IClaimService service, ILogger<ClaimsController> logger)
            {
            _service = service;
            _logger = logger;
            }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitClaim(SubmitClaimRequest request)
            {
            try
                {
                var claimId = await _service.SubmitClaimAsync(request);
                return Ok(new { Message = "Claim submitted successfully", ClaimId = claimId });
                }
            catch (ArgumentException ex)
                {
                _logger.LogWarning(ex, "Invalid claim submission request. ClaimId: {ClaimId}", request?.ClaimId);
                return BadRequest(ex.Message);
                }
            catch (Exception ex)
                {
                var correlationId = Guid.NewGuid();
                _logger.LogError(ex, "Error processing claim submission. CorrelationId: {CorrelationId}", correlationId);
                return StatusCode(500, new { Message = "An error occurred while processing your claim", CorrelationId = correlationId });
                }
            }

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveClaim(ApproveClaimRequest request)
            {
            try
                {
                await _service.ApproveClaimAsync(request.ClaimId);
                return Ok(new { Message = "Claim approved", ClaimId = request.ClaimId });
                }
            catch (ArgumentException ex)
                {
                _logger.LogWarning(ex, "Invalid claim approval request. ClaimId: {ClaimId}", request?.ClaimId);
                return BadRequest(ex.Message);
                }
            catch (InvalidOperationException ex)
                {
                _logger.LogWarning(ex, "Claim approval conflict. ClaimId: {ClaimId}", request?.ClaimId);
                return Conflict(ex.Message);
                }
            catch (Exception ex)
                {
                var correlationId = Guid.NewGuid();
                _logger.LogError(ex, "Error approving claim. CorrelationId: {CorrelationId}, ClaimId: {ClaimId}", correlationId, request?.ClaimId);
                return StatusCode(500, new { Message = "An error occurred while approving the claim", CorrelationId = correlationId });
                }
            }
        }
    }
