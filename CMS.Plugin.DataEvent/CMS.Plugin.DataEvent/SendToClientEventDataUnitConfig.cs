using System;
using CMS.Unit.DataEvent;

namespace CMS.Plugin.DataEvent;

public class SendToClientEventDataUnitConfig : EventDataUnitConfig
{
	public EventIdentity Identity { get; set; }

	public override Type HandlerType => typeof(SendToClientEventDataUnit);
}
