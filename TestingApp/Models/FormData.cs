namespace TestingApp.Models
{
    public class FormData
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = "male";
        public string Country { get; set; } = "US";
        public DateTime DateOfBirth { get; set; } = DateTime.Today;
        public string Comments { get; set; } = string.Empty;
        public bool AcceptTerms { get; set; }
        public bool SubscribeNewsletter { get; set; }
    }
}
