using InsurancePremiumCalculator.Models;
namespace InsurancePremiumCalculator.Interfaces
{
    public interface IOccupationRepository
    {
        List<Occupation> GetOccupations();
        Occupation? GetOccupation(string occupationName);
    }
}
