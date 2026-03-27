using TestingApp.Models;

namespace TestingApp.Services;

public class FormSubmissionStateService
{
    public FormSubmissionData? LastSubmission { get; private set; }

    public void Save(FormSubmissionData data)
    {
        LastSubmission = new FormSubmissionData
        {
            FirstName = data.FirstName,
            LastName = data.LastName,
            Email = data.Email,
            Password = data.Password,
            Age = data.Age,
            Gender = data.Gender,
            Country = data.Country,
            Comments = data.Comments,
            Agree = data.Agree
        };
    }
}
