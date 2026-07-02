using InsurancePremiumCalculator.Interfaces;
using InsurancePremiumCalculator.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsurancePremiumCalculator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PremiumApiController : ControllerBase
    {
        private readonly IPremiumService _premiumService;
        private readonly IOccupationRepository _occupationRepository;

        public PremiumApiController(
            IPremiumService premiumService,
            IOccupationRepository occupationRepository)
        {
            _premiumService = premiumService;
            _occupationRepository = occupationRepository;
        }

        // GET: api/PremiumApi/occupations
        [HttpGet("occupations")]
        public IActionResult GetOccupations()
        {
            var occupations = _occupationRepository.GetOccupations();

            return Ok(occupations);
        }

        // POST: api/PremiumApi/calculate
        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] PremiumRequest request)
        {
            try
            {
                decimal premium = _premiumService.CalculatePremium(request);

                return Ok(new PremiumResponse
                {
                    Premium = premium
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
