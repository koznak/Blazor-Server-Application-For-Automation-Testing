using System.ComponentModel.DataAnnotations;

namespace TestingApp.Models;

public class WizardFormData
{
    // Step 1: Personal Info
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    public string Phone { get; set; } = string.Empty;

    // Step 2: Preferences
    public string NotificationPreference { get; set; } = "email"; // email, sms, none
    public bool InterestSports { get; set; }
    public bool InterestMusic { get; set; }
    public bool InterestTech { get; set; }
    public bool InterestTravel { get; set; }
    public string Language { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty; // beginner, intermediate, advanced

    // Step 3 is review only — no additional fields
}
