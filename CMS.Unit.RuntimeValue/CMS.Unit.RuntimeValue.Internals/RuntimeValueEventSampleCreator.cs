using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using Diagnostics.Helpers;
using Microsoft.Diagnostics.NETCore.Client;

namespace CMS.Unit.RuntimeValue.Internals;

internal class RuntimeValueEventSampleCreator : IEventSampleCreator, IEventCounterProviderCreator, ISampleProviderCreator
{
	private static readonly HashSet<string> providerNames = new HashSet<string> { "CMS.RuntimeValue" };

	public static readonly RuntimeValueEventSampleCreator Instance = new RuntimeValueEventSampleCreator();

	public IEnumerable<string> ProviderNames => providerNames;

	public bool SupportIntervalCounterProvider => true;

	public IEventCounterProvider CreateCounterProvider()
	{
		return new RuntimeValueEventCounter();
	}

	public IEventCounterProvider CreateIntervalCounterProvider(TimeSpan interval)
	{
		return new IntervalRuntimeValueEventCounter(interval);
	}

	public ISampleProvider GetIntervalSample(ICounterResult counterResult, TimeSpan interval)
	{
		return new SampleResult<RuntimeValueEventCounter>(counterResult, (IntervalRuntimeValueEventCounter)CreateIntervalCounterProvider(interval));
	}

	public IEnumerable<EventPipeProvider> GetProviders(Action<IEventPipeProviderBuilder>? builderConfig = null)
	{
		EventPipeProviderBuilder eventPipeProviderBuilder = new EventPipeProviderBuilder("CMS.RuntimeValue");
		eventPipeProviderBuilder.EventLevel = EventLevel.Informational;
		eventPipeProviderBuilder.Arguments = new Dictionary<string, string>(1) { ["EventCounterIntervalSec"] = "1" };
		builderConfig?.Invoke(eventPipeProviderBuilder);
		yield return eventPipeProviderBuilder.Build();
	}

	public ISampleProvider GetSample(ICounterResult counterResult)
	{
		return new SampleResult<RuntimeValueEventCounter>(counterResult, (RuntimeValueEventCounter)CreateCounterProvider());
	}

	public bool IsAcceptProvider(string name)
	{
		return providerNames.Contains(name);
	}
}
