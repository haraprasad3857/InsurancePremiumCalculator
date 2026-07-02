using InsurancePremiumCalculator.Interfaces;
using InsurancePremiumCalculator.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsurancePremiumCalculator.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPremiumService _premiumService;
        private readonly IOccupationRepository _occupationRepository;
        private readonly ILogger<HomeController> _logger;
        public HomeController(
            IPremiumService premiumService,
            IOccupationRepository occupationRepository,
            ILogger<HomeController> logger)
        {
            _premiumService = premiumService;
            _occupationRepository = occupationRepository;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Occupations = _occupationRepository.GetOccupations();
            return View(new MemberViewModel());
        }

        [HttpPost]
        public IActionResult Index(MemberViewModel model)
        {
            ViewBag.Occupations = _occupationRepository.GetOccupations();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _logger.LogInformation(
                "Premium calculation requested for occupation: {Occupation}",
                model.Occupation);

            try
            {
                var request = new PremiumRequest
                {
                    Age = model.AgeNextBirthday,
                    DeathCover = model.DeathSumInsured,
                    Occupation = model.Occupation
                };

                model.MonthlyPremium = _premiumService.CalculatePremium(request);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating premium.");

                ModelState.AddModelError("", "Unable to calculate premium.");

                return View(model);
            }
        }
    }
}
