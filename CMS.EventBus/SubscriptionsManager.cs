using CMS.EventBus.Abstractions;
using CMS.EventBus.Events;

namespace CMS.EventBus;

public class SubscriptionInfo
{
    public bool IsDynamic { get; }
    public Type HandlerType { get; }

    private SubscriptionInfo(bool isDynamic, Type handlerType)
    {
        IsDynamic = isDynamic;
        HandlerType = handlerType;
    }

    public static SubscriptionInfo Dynamic(Type handlerType) => new(true, handlerType);
    public static SubscriptionInfo Typed(Type handlerType) => new(false, handlerType);
}

public interface IEventBusSubscriptionsManager
{
    bool IsEmpty { get; }
    event EventHandler<string>? OnEventRemoved;

    void AddDynamicSubscription<TH>(string eventName) where TH : IDynamicIntegrationEventHandler;
    void AddSubscription<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>;
    void RemoveSubscription<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>;
    void RemoveDynamicSubscription<TH>(string eventName) where TH : IDynamicIntegrationEventHandler;
    bool HasSubscriptionsForEvent<T>() where T : IntegrationEvent;
    bool HasSubscriptionsForEvent(string eventName);
    Type? GetEventTypeByName(string eventName);
    void Clear();
    IEnumerable<SubscriptionInfo> GetHandlersForEvent<T>() where T : IntegrationEvent;
    IEnumerable<SubscriptionInfo> GetHandlersForEvent(string eventName);
    string GetEventKey<T>();
}

public class InMemoryEventBusSubscriptionsManager : IEventBusSubscriptionsManager
{
    private readonly Dictionary<string, List<SubscriptionInfo>> _handlers = new();
    private readonly List<Type> _eventTypes = new();

    public event EventHandler<string>? OnEventRemoved;

    public bool IsEmpty => !_handlers.Keys.Any();

    public void Clear() => _handlers.Clear();

    public void AddDynamicSubscription<TH>(string eventName) where TH : IDynamicIntegrationEventHandler
        => DoAddSubscription(typeof(TH), eventName, isDynamic: true);

    public void AddSubscription<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>
    {
        var eventName = GetEventKey<T>();
        DoAddSubscription(typeof(TH), eventName, isDynamic: false);
        if (!_eventTypes.Contains(typeof(T)))
        {
            _eventTypes.Add(typeof(T));
        }
    }

    private void DoAddSubscription(Type handlerType, string eventName, bool isDynamic)
    {
        if (!HasSubscriptionsForEvent(eventName))
        {
            _handlers.Add(eventName, new List<SubscriptionInfo>());
        }

        if (_handlers[eventName].Any(s => s.HandlerType == handlerType))
        {
            throw new ArgumentException($"Handler Type {handlerType.Name} already registered for '{eventName}'", nameof(handlerType));
        }

        _handlers[eventName].Add(isDynamic ? SubscriptionInfo.Dynamic(handlerType) : SubscriptionInfo.Typed(handlerType));
    }

    public void RemoveDynamicSubscription<TH>(string eventName) where TH : IDynamicIntegrationEventHandler
        => DoRemoveHandler(eventName, FindDynamicSubscriptionToRemove<TH>(eventName));

    public void RemoveSubscription<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>
        => DoRemoveHandler(GetEventKey<T>(), FindSubscriptionToRemove<T, TH>());

    private void DoRemoveHandler(string eventName, SubscriptionInfo? subsToRemove)
    {
        if (subsToRemove is null) return;

        _handlers[eventName].Remove(subsToRemove);
        if (!_handlers[eventName].Any())
        {
            _handlers.Remove(eventName);
            var eventType = _eventTypes.SingleOrDefault(e => e.Name == eventName);
            if (eventType is not null)
            {
                _eventTypes.Remove(eventType);
            }
            RaiseOnEventRemoved(eventName);
        }
    }

    public IEnumerable<SubscriptionInfo> GetHandlersForEvent<T>() where T : IntegrationEvent
        => GetHandlersForEvent(GetEventKey<T>());

    public IEnumerable<SubscriptionInfo> GetHandlersForEvent(string eventName)
        => _handlers[eventName];

    private void RaiseOnEventRemoved(string eventName) => OnEventRemoved?.Invoke(this, eventName);

    private SubscriptionInfo? FindDynamicSubscriptionToRemove<TH>(string eventName) where TH : IDynamicIntegrationEventHandler
        => DoFindSubscriptionToRemove(eventName, typeof(TH));

    private SubscriptionInfo? FindSubscriptionToRemove<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>
        => DoFindSubscriptionToRemove(GetEventKey<T>(), typeof(TH));

    private SubscriptionInfo? DoFindSubscriptionToRemove(string eventName, Type handlerType)
        => HasSubscriptionsForEvent(eventName)
            ? _handlers[eventName].SingleOrDefault(s => s.HandlerType == handlerType)
            : null;

    public bool HasSubscriptionsForEvent<T>() where T : IntegrationEvent
        => HasSubscriptionsForEvent(GetEventKey<T>());

    public bool HasSubscriptionsForEvent(string eventName)
        => _handlers.ContainsKey(eventName);

    public Type? GetEventTypeByName(string eventName)
        => _eventTypes.SingleOrDefault(t => t.Name == eventName);

    public string GetEventKey<T>() => typeof(T).Name;
}
