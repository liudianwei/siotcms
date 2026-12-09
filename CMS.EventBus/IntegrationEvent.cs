namespace CMS.EventBus.Events;

public record IntegrationEvent
{
    public Guid Id { get; init; }
    public DateTime CreateTime { get; init; }

    public IntegrationEvent()
    {
        Id = Guid.NewGuid();
        CreateTime = DateTime.UtcNow;
    }

    public IntegrationEvent(Guid id, DateTime createTime)
    {
        Id = id;
        CreateTime = createTime;
    }
}
