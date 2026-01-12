using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    public class sendOTPForLoginModel
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")]
        public string email { get; set; } = default!;
        [Required]
        public string userName { get; set; } = default!;
        public string gmail { get; set; } = default!;
    }
}
