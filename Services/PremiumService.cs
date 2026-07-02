using InsurancePremiumCalculator.Interfaces;
using InsurancePremiumCalculator.Models;
namespace InsurancePremiumCalculator.Services
{
    public class PremiumService : IPremiumService
    {
        private readonly IOccupationRepository _occupationRepository;

        public PremiumService(IOccupationRepository occupationRepository)
        {
            _occupationRepository = occupationRepository;
        }

        public decimal CalculatePremium(PremiumRequest request)
        {
            var occupation = _occupationRepository.GetOccupation(request.Occupation);

            if (occupation == null)
                throw new ArgumentException("Invalid occupation selected.");

            return (request.DeathCover * occupation.Factor * request.Age) / 1000;
        }
    }
}
