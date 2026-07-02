namespace InsurancePremiumCalculator.Models
{
    public class PremiumRequest
    {
        public int Age { get; set; }

        public decimal DeathCover { get; set; }

        public string Occupation { get; set; } = string.Empty;
    }
}
