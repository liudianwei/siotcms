using CMS.EventBus.Events;

namespace CMS.EventBus.Abstractions;

public interface IIntegrationEventHandler
{
}

public interface IIntegrationEventHandler<in TIntegrationEvent> : IIntegrationEventHandler
    where TIntegrationEvent : IntegrationEvent
{
}

public interface IIntegrationEventHandlerAsync : IIntegrationEventHandler
{
}

public interface IIntegrationEventHandlerAsync<in TIntegrationEvent> : IIntegrationEventHandler<TIntegrationEvent>, IIntegrationEventHandlerAsync
    where TIntegrationEvent : IntegrationEvent
{
    Task HandleAsync(TIntegrationEvent @event);
}

public interface IIntegrationEventHandlerSync : IIntegrationEventHandler
{
}

public interface IIntegrationEventHandlerSync<in TIntegrationEvent> : IIntegrationEventHandler<TIntegrationEvent>, IIntegrationEventHandlerSync
    where TIntegrationEvent : IntegrationEvent
{
    void HandleSync(TIntegrationEvent @event);
}

public interface IDynamicIntegrationEventHandler
{
    Task Handle(dynamic eventData);
}

public interface IEventBus
{
    void Publish(IntegrationEvent @event);

    void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>;

    void SubscribeDynamic<TH>(string eventName)
        where TH : IDynamicIntegrationEventHandler;

    void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>;

    void UnsubscribeDynamic<TH>(string eventName)
        where TH : IDynamicIntegrationEventHandler;
}
