namespace BuildingBlocks.Validation;

public abstract class Notifiable
{
    private readonly List<Notification> _notifications = new();
    public IReadOnlyCollection<Notification> Notifications => _notifications.AsReadOnly();
    public bool IsValid => _notifications.Count == 0;

    protected void AddNotification(string key, string message)
        => _notifications.Add(new Notification(key, message));

    protected void AddNotifications(IEnumerable<Notification> notifications)
        => _notifications.AddRange(notifications);

    public void ClearNotifications() => _notifications.Clear();
}
