namespace TestingApp.Services
{
    public class NotificationService
    {
        public event Action<string, string>? OnNotify;

        public void ShowNotification(string message, string type = "info")
        {
            OnNotify?.Invoke(message, type);
        }

        public void ShowSuccess(string message)
        {
            ShowNotification(message, "success");
        }

        public void ShowError(string message)
        {
            ShowNotification(message, "error");
        }

        public void ShowWarning(string message)
        {
            ShowNotification(message, "warning");
        }

        public void ShowInfo(string message)
        {
            ShowNotification(message, "info");
        }
    }
}
