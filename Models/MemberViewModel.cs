using System.ComponentModel.DataAnnotations;
namespace InsurancePremiumCalculator.Models
{
    public class MemberViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(1, 120)]
        public int AgeNextBirthday { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Occupation is required.")]
        public string Occupation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Death Sum Insured is required.")]
        [Range(1, double.MaxValue)]
        public decimal DeathSumInsured { get; set; }

        public decimal MonthlyPremium { get; set; }
    }
}
