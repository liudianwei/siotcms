using System;
using Diagnostics.Helpers;

namespace CMS.Framework.Diagnostics;

public class EventCounterCreaterIdentity
{
	public string Name { get; }

	public IEventSampleCreator Creator { get; }

	public EventCounterCreaterIdentity(string name, IEventSampleCreator creator)
	{
		Name = name ?? throw new ArgumentNullException("name");
		Creator = creator ?? throw new ArgumentNullException("creator");
	}
}
