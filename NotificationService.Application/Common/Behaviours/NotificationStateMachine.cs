using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using Stateless;

namespace NotificationService.Application.Common.Behaviours;

public class NotificationStateMachine
{
    private readonly Notification _notification;
    private readonly StateMachine<NotificationStatus, NotificationTrigger> _machine;
        
        
    public enum NotificationTrigger
    {
        Submit,      // API -> Queue
        StartSending, // Worker starts
        Deliver,     // Provider says OK
        Fail,        // Provider says Error
        Retry        // Logic decides to try again
    }

    public NotificationStateMachine(Notification notification)
    {
        _notification = notification;
        _machine = new StateMachine<NotificationStatus, NotificationTrigger>(
        () => _notification.Status,
        s=> _notification.UpdateStatus(s)
        );
        
        ConfigureMachine();
    }

    private void ConfigureMachine()
    {
        _machine.Configure(NotificationStatus.Pending).Permit(NotificationTrigger.Submit,NotificationStatus.InQueue);

        _machine.Configure(NotificationStatus.InQueue)
            .Permit(NotificationTrigger.StartSending, NotificationStatus.Sending);

        _machine.Configure(NotificationStatus.Sending)
            .Permit(NotificationTrigger.StartSending, NotificationStatus.Sending);
        
        _machine.Configure(NotificationStatus.Retrying)
            .Permit(NotificationTrigger.Retry, NotificationStatus.Sending)
            .Permit(NotificationTrigger.Fail, NotificationStatus.Failed);
    }

    public async Task FireAsync(NotificationTrigger trigger)
    {
        await _machine.FireAsync(trigger);
    }
}