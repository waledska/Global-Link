using System.ComponentModel.DataAnnotations;

namespace globalLink.vModels
{
    public class VerificationOtp
    {
        public string userEmail { get; set; }
        public string OTP { get; set; }
    }
}
