using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Entities;

public class Notification
{
    public Guid Id { get; private set; }
    public string Recipient { get; private set; } // Phone or Email
    public string MessageBody { get; private set; }
    public string Provider { get; private set; } // e.g., "Twilio", "SendGrid"
    public NotificationStatus Status { get; private set; }
    public int RetryCount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastAttemptAt { get; private set; }
    
    private Notification(){}
    
    public static Notification Create(string recipient, string body, string provider)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            Recipient = recipient,
            MessageBody = body,
            Provider = provider,
            Status = NotificationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            RetryCount = 0
        };
    }
    
    public void UpdateStatus(NotificationStatus newStatus)
    {
        if (Status == NotificationStatus.Sent) 
            throw new InvalidOperationException("Cannot modify a delivered notification.");
        
        Status = newStatus;
        LastAttemptAt = DateTime.UtcNow;
    }
    
}