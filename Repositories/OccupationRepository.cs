using InsurancePremiumCalculator.Interfaces;
using InsurancePremiumCalculator.Models;
namespace InsurancePremiumCalculator.Repositories
{
    public class OccupationRepository : IOccupationRepository
    {
        private readonly List<Occupation> _occupations = new()
        {
            new Occupation { Name = "Cleaner", Rating = "Light Manual", Factor = 11.50m },
            new Occupation { Name = "Doctor", Rating = "Professional", Factor = 1.50m },
            new Occupation { Name = "Author", Rating = "White Collar", Factor = 2.25m },
            new Occupation { Name = "Farmer", Rating = "Heavy Manual", Factor = 31.75m },
            new Occupation { Name = "Mechanic", Rating = "Heavy Manual", Factor = 31.75m },
            new Occupation { Name = "Florist", Rating = "Light Manual", Factor = 11.50m },
            new Occupation { Name = "Other", Rating = "Heavy Manual", Factor = 31.75m }
        };

        public List<Occupation> GetOccupations()
        {
            return _occupations;
        }

        public Occupation? GetOccupation(string occupationName)
        {
            return _occupations.FirstOrDefault(o =>
                o.Name.Equals(occupationName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
