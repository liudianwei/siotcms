using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Lang;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public static class ActionExecutorHelper
{
	public static string? GetError<TType>(ILanguageRoot _languageRoot, IVariableTypeDeterminer _variableTypeDeterminer, ReadWriteResult<TType>? writeResult, string name, DataQuality? dq)
	{
		string result = null;
		switch (dq)
		{
		case DataQuality.NotInited:
			result = _languageRoot["RuntimeVariable:Errors:NotInited", Array.Empty<object>()];
			break;
		case DataQuality.NotExist:
			result = _languageRoot["RuntimeVariable:Errors:NotExist", Array.Empty<object>()];
			break;
		case DataQuality.NotFormat:
		{
			object obj = null;
			object obj2 = null;
			if (writeResult?.CheckResults != null && writeResult.CheckResults.TryGetValue(name, out var value))
			{
				obj = value.Min;
				obj2 = value.Max;
			}
			result = SiotWriterError.GetErrorString(_languageRoot, _variableTypeDeterminer.GetTag(name).DataType, obj?.ToString(), obj2?.ToString());
			break;
		}
		case DataQuality.DeviceDisconnect:
			result = _languageRoot["RuntimeVariable:Errors:DeviceDisconnect", Array.Empty<object>()];
			break;
		default:
			result = _languageRoot["RuntimeVariable:Errors:WriteVariable", Array.Empty<object>()];
			break;
		case DataQuality.Good:
			break;
		}
		return result;
	}

	public static object GetWriteTagResult(ActionExecutorTrack track, string key, object? value, ILanguageRoot _languageRoot, IVariableTypeDeterminer _variableTypeDeterminer, ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? writeResult)
	{
		DataQuality? value2 = null;
		writeResult?.Content?.TryGetValue(key, out value2);
		var anon = new
		{
			value = value,
			quality = (value2 ?? DataQuality.NotExist),
			errorMsg = GetError(_languageRoot, _variableTypeDeterminer, writeResult, key, value2)
		};
		if (anon.quality != DataQuality.Good)
		{
			track.SetException(key + ":" + anon.errorMsg);
		}
		return anon;
	}

	public static object GetReadTagResult(ActionExecutorTrack track, string key, ILanguageRoot _languageRoot, IVariableTypeDeterminer _variableTypeDeterminer, ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? readResult)
	{
		IVariableValue value = null;
		readResult?.Content?.TryGetValue(key, out value);
		var anon = new
		{
			value = value?.Value,
			quality = (value?.DataQuality ?? DataQuality.NotExist),
			errorMsg = GetError(_languageRoot, _variableTypeDeterminer, readResult, key, value?.DataQuality)
		};
		if (anon.quality != DataQuality.Good)
		{
			track.SetException(key + ":" + anon.errorMsg);
		}
		return anon;
	}

	public static bool Successed<TType>(ReadWriteResult<TType>? result)
	{
		if (result != null && result.Code == ReadWriteCodeResult.Success)
		{
			if (result == null)
			{
				return false;
			}
			Dictionary<string, VarValueCheckResult>? checkResults = result.CheckResults;
			return ((checkResults != null) ? new bool?(checkResults.All((KeyValuePair<string, VarValueCheckResult> e) => e.Value.Succeed)) : ((bool?)null)) == true;
		}
		return false;
	}
}
