using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableDataCache
{
	string Key { get; }

	ILoggerFactory LoggerFactory { get; }

	IReadOnlyDictionary<string, IVariableValue> Raws { get; }

	IEnumerable<VariableChannel> VariableChannels { get; }

	event EventHandler<TagChangedEventArgs>? TagChanged;

	void UnsafeActionRaw(Action<IDictionary<string, IVariableValue>> rawAction);

	void UnsafeAddOrReplace(string key, IVariableValue value);

	void Clear();

	IVariableValue? GetEntity(string name);

	void RaiseTagChanged(TagChangedEventArgs args);

	void Read(Action<IReadOnlyDictionary<string, IVariableValue>> action);

	Task ReadAsync(Func<IReadOnlyDictionary<string, IVariableValue>, Task> action);

	void Write(Action<IDictionary<string, IVariableValue>> action);

	Task WriteAsync(Func<IDictionary<string, IVariableValue>, Task> action);

	void RegistVariableChannel(VariableChannel channel);

	void UnRegistVariableChannel(VariableChannel channel);

	void ClearVariableChannel();

	IDisposable EntryReadLock();

	IDisposable EntryWriteLock();
}
