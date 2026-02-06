namespace NotificationService.Domain.Enums;

public enum NotificationStatus
{
    Pending = 1,
    InQueue = 2,
    Sending = 3,
    Sent = 4,
    Retrying = 5,
    Failed = 6
}