using InsurancePremiumCalculator.Models;
namespace InsurancePremiumCalculator.Interfaces
{
    public interface IPremiumService
    {
        decimal CalculatePremium(PremiumRequest request);
    }
}
