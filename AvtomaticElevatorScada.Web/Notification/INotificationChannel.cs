namespace AvtomaticElevatorScada.Web.Notification
{
    public interface INotificationChannel
    {
        string Name { get; }
        bool IsConfigured { get; }
        Task<bool> SendAsync(string message);
    }
}
