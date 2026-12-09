using System;
using System.Threading.Tasks;
using CMS.EventBus.Abstractions;

namespace CMS.Unit.Alarm.Abstractions.Event;

public class VariableAlarmEventHandler : IIntegrationEventHandlerAsync<VariableAlarmEvent>, IIntegrationEventHandlerAsync, IIntegrationEventHandler<VariableAlarmEvent>, IIntegrationEventHandler
{
	public event Action<VariableAlarmEvent> OnVariableAlarmEvent;

	public Task HandleAsync(VariableAlarmEvent @event)
	{
		OnVariableAlarmEvent?.Invoke(@event);
		return Task.CompletedTask;
	}
}
