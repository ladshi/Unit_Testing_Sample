using Microsoft.AspNetCore.Mvc;
using HiddenChargesAnalyzer.Models;
using HiddenChargesAnalyzer.Services;

namespace HiddenChargesAnalyzer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChargeAnalysisController : ControllerBase
    {
        private readonly IChargeAnalysisService _chargeAnalysisService;

        public ChargeAnalysisController(IChargeAnalysisService chargeAnalysisService)
        {
            _chargeAnalysisService = chargeAnalysisService;
        }

        [HttpPost("analyze")]
        public IActionResult AnalyzeCharges([FromBody] ChargeAnalysisRequest request)
        {
            try
            {
                var result = _chargeAnalysisService.AnalyzeCharges(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred", details = ex.Message });
            }
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
    }
}
