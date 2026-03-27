using TestingApp.Models;

namespace TestingApp.Services
{
    public class FormValidationService
    {
        public List<ValidationError> ValidateFormData(FormData data)
        {
            var errors = new List<ValidationError>();

            if (string.IsNullOrWhiteSpace(data.FirstName))
                errors.Add(new ValidationError { FieldName = "FirstName", Message = "First name is required" });

            if (string.IsNullOrWhiteSpace(data.LastName))
                errors.Add(new ValidationError { FieldName = "LastName", Message = "Last name is required" });

            if (string.IsNullOrWhiteSpace(data.Email))
                errors.Add(new ValidationError { FieldName = "Email", Message = "Email is required" });
            else if (!IsValidEmail(data.Email))
                errors.Add(new ValidationError { FieldName = "Email", Message = "Email format is invalid" });

            if (string.IsNullOrWhiteSpace(data.Password))
                errors.Add(new ValidationError { FieldName = "Password", Message = "Password is required" });
            else if (data.Password.Length < 6)
                errors.Add(new ValidationError { FieldName = "Password", Message = "Password must be at least 6 characters" });

            if (data.Age < 18 || data.Age > 120)
                errors.Add(new ValidationError { FieldName = "Age", Message = "Age must be between 18 and 120" });

            if (!data.AcceptTerms)
                errors.Add(new ValidationError { FieldName = "AcceptTerms", Message = "You must accept the terms" });

            return errors;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public string GetPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "Very Weak";

            int strength = 0;
            if (password.Length >= 8) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[a-z]")) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]")) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]")) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[^a-zA-Z0-9]")) strength++;

            return strength switch
            {
                0 or 1 => "Very Weak",
                2 => "Weak",
                3 => "Fair",
                4 => "Good",
                5 => "Strong",
                _ => "Very Weak"
            };
        }

        public string GetPasswordStrengthColor(string password)
        {
            var strength = GetPasswordStrength(password);
            return strength switch
            {
                "Very Weak" => "danger",
                "Weak" => "danger",
                "Fair" => "warning",
                "Good" => "info",
                "Strong" => "success",
                _ => "secondary"
            };
        }
    }
}
