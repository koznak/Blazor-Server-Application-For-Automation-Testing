namespace TestingApp.Services;

public class LoginStateService
{
    public string? LoggedInUser { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(LoggedInUser);

    public bool Login(string username, string password)
    {
        if (username == "testuser" && password == "password123")
        {
            LoggedInUser = username;
            return true;
        }
        return false;
    }

    public void Logout()
    {
        LoggedInUser = null;
    }
}
