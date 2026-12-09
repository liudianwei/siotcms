using System;
using System.Collections.Generic;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class TagChangedEventArgs : EventArgs
{
	public object TraceId { get; }

	public IReadOnlyList<TagValueChanged> Changeds { get; }

	public IVariableAdapter? VariableAdapter { get; }

	public DateTime Time { get; }

	public TagChangedEventArgs(object traceId, IReadOnlyList<TagValueChanged> changeds, IVariableAdapter? variableAdapter, DateTime time)
	{
		TraceId = traceId;
		Changeds = changeds;
		VariableAdapter = variableAdapter;
		Time = time;
	}

	public TagChangedEventArgs(IReadOnlyList<TagValueChanged> changeds, IVariableAdapter? variableAdapter, DateTime time, IReadOnlyDictionary<string, object?>? features = null)
	{
		Changeds = changeds;
		VariableAdapter = variableAdapter;
		Time = time;
		TraceId = ((features != null && features.TryGetValue("traceId", out object value) && value is string text && !string.IsNullOrEmpty(text)) ? text : Guid.NewGuid().ToString());
	}
}
