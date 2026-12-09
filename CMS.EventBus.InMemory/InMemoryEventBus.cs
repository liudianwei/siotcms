using CMS.EventBus.Abstractions;
using CMS.EventBus.Events;
using CMS.EventBus.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.EventBus.InMemory;

public class InMemoryEventBus : IEventBus, IDisposable
{
    private readonly IServiceScopeFactory _serviceScope;
    private readonly IEventBusSubscriptionsManager _subsManager;
    private readonly ILogger<InMemoryEventBus> _logger;

    public InMemoryEventBus(
        IServiceScopeFactory serviceScope,
        IEventBusSubscriptionsManager subsManager,
        ILogger<InMemoryEventBus> logger)
    {
        _serviceScope = serviceScope;
        _subsManager = subsManager;
        _logger = logger;
    }

    public void Publish(IntegrationEvent @event)
    {
        ProcessEvent(@event);
    }

    public void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>
    {
        _subsManager.AddSubscription<T, TH>();
    }

    public void SubscribeDynamic<TH>(string eventName)
        where TH : IDynamicIntegrationEventHandler
    {
        _subsManager.AddDynamicSubscription<TH>(eventName);
    }

    public void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>
    {
        _subsManager.RemoveSubscription<T, TH>();
    }

    public void UnsubscribeDynamic<TH>(string eventName)
        where TH : IDynamicIntegrationEventHandler
    {
        _subsManager.RemoveDynamicSubscription<TH>(eventName);
    }

    private void ProcessEvent(IntegrationEvent @event)
    {
        var eventName = @event.GetGenericTypeName();
        if (!_subsManager.HasSubscriptionsForEvent(eventName))
        {
            return;
        }

        using var scope = _serviceScope.CreateScope();
        var subscriptions = _subsManager.GetHandlersForEvent(eventName);
        foreach (var sub in subscriptions)
        {
            var handler = scope.ServiceProvider.GetService(sub.HandlerType);
            if (handler is null) continue;

            if (sub.IsDynamic)
            {
                if (handler is IDynamicIntegrationEventHandler dynamicHandler)
                {
                    dynamicHandler.Handle(@event).GetAwaiter().GetResult();
                }
            }
            else if (handler is IIntegrationEventHandlerSync)
            {
                InvokeSync(handler, @event);
            }
            else if (handler is IIntegrationEventHandlerAsync)
            {
                InvokeAsync(sub.HandlerType, handler, @event).GetAwaiter().GetResult();
            }
        }
    }

    private void InvokeSync(object handler, IntegrationEvent @event)
    {
        var method = handler.GetType().GetMethod("HandleSync", new[] { @event.GetType() });
        method?.Invoke(handler, new object[] { @event });
    }

    private Task InvokeAsync(Type handlerType, object handler, IntegrationEvent @event)
    {
        var method = handlerType.GetMethod("HandleAsync", new[] { @event.GetType() });
        if (method?.Invoke(handler, new object[] { @event }) is Task task)
        {
            return task;
        }
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _subsManager.Clear();
        GC.SuppressFinalize(this);
    }
}
