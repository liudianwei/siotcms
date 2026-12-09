using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableAdapter : IDisposable
{
	string Name { get; }

	IReadOnlySet<string> SupportVariables { get; }

	IVariableLookup VariableLookup { get; }

	VariableInfo? GetTag(string name);

	ReadWriteMode? GetReadWriteMode(string name);

	[Obsolete]
	Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, CancellationToken token = default(CancellationToken), IEnumerable<string>? notifyVariables = null, Guid? traceId = null);

	Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId, IEnumerable<string>? notifyVariables = null, bool force = false, CancellationToken token = default(CancellationToken));

	Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> ReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken));

	Task ReceivedTagChangedAsync(object? sender, TagChangedEventArgs args);
}
