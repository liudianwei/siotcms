using System;
using System.Collections.Generic;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableDataSnapshotCache
{
	int CountLimit { get; }

	TimeSpan TimeSpanLimit { get; }

	VariableInfo? GetInfo(string name);

	void AddValue(string name, IVariableValue value);

	object? GetValue(string name, DateTime timePoint);

	object? GetValue(string name, int offsetPoint);

	object? GetLastValue(string name);

	List<KeyValuePair<DateTime, object?>> GetValues(string name, TimeSpan relativeTimeSpan);

	List<KeyValuePair<DateTime, object?>> GetValues(string name, int count);

	Dictionary<string, object?> GetSnapshot(DateTime timePoint);

	Dictionary<string, object?> GetLatestSnapshot();

	void Clear();
}
