using static System.Net.Mime.MediaTypeNames;
using System.Drawing;

namespace globalLink.EmailForms
{
    public class GenerateMail
    {
        // Correctly defined constructor
        public string ResetPassOTP(string otp)
        {
            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4; color: #444; }}
        .container {{ max-width: 600px; margin: 20px auto; padding: 20px; background-color: #ffffff; border: 1px solid #ddd; border-radius: 5px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .otp {{ font-weight: bold; margin: 20px 0; color: #007bff; font-size: 20px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #888; }}
    </style>
</head>
<body>
    <div class=""container"">
        <h1>OTP Request</h1>
        <p>Hi,</p>
        <p>You requested to reset your password or Confirm Email. Here's your One-Time Password (OTP) to complete the process:</p>
        <p class=""otp"">OTP: {otp}</p>
        <p>This code is valid for 5 minutes. If you didn't request this, please ignore this email or contact support if you feel something is wrong.</p>
        <div class=""footer"">
            Thanks,<br>
            [GlobalLink]
        </div>
    </div>
</body>
</html>";
        }

        // Generate OTP email for various purposes (registration, password reset, etc.)
        public static string GenerateOtpEmail(string otp, string purpose = "verification")
        {
            var purposeText = purpose.ToLower() switch
            {
                "registration" => "complete your registration",
                "password" => "reset your password",
                "login" => "complete your login",
                _ => "complete the verification process"
            };

            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 0; background-color: #f4f4f4; color: #444; }}
        .container {{ max-width: 600px; margin: 20px auto; padding: 20px; background-color: #ffffff; border: 1px solid #ddd; border-radius: 5px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
        .otp {{ font-weight: bold; margin: 20px 0; color: #007bff; font-size: 24px; text-align: center; padding: 15px; background-color: #f8f9fa; border-radius: 5px; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #888; }}
        .warning {{ color: #dc3545; font-weight: bold; }}
    </style>
</head>
<body>
    <div class=""container"">
        <h1>GlobalLink Verification Code</h1>
        <p>Hi,</p>
        <p>You requested to {purposeText}. Here's your One-Time Password (OTP) to complete the process:</p>
        <div class=""otp"">{otp}</div>
        <p class=""warning"">This code is valid for 5 minutes only.</p>
        <p>If you didn't request this, please ignore this email or contact support if you feel something is wrong.</p>
        <div class=""footer"">
            Thanks,<br>
            GlobalLink Team
        </div>
    </div>
</body>
</html>";
        }

    }
}
