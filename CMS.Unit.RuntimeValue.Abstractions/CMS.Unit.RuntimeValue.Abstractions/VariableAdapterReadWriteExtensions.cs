using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public static class VariableAdapterReadWriteExtensions
{
	public static async Task<ReadWriteResult<IVariableValue?>?> ReadVariableAsync(this IVariableAdapter adapter, string name, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await adapter.ReadVariableAsync(new string[1] { name }, traceId, token);
		if (readWriteResult == null)
		{
			return null;
		}
		return new ReadWriteResult<IVariableValue>
		{
			Code = readWriteResult.Code,
			Content = readWriteResult.Content?.Values.FirstOrDefault()
		};
	}

	public static async Task<ReadWriteResult<DataQuality>?> WriteVariableAsync(this IVariableAdapter adapter, string name, object value, CancellationToken token = default(CancellationToken))
	{
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await adapter.WriteVariableAsync(new Dictionary<string, object>(1) { [name] = value }, token);
		if (readWriteResult == null)
		{
			return null;
		}
		return new ReadWriteResult<DataQuality>
		{
			Code = readWriteResult.Code,
			Content = (readWriteResult.Content?.Values.FirstOrDefault() ?? DataQuality.NotExist)
		};
	}
}
