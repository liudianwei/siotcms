using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableAdapterGroup : List<IVariableAdapter>, IVariableAdapter, IDisposable, IVariableLookup
{
	public string Name { get; }

	public IReadOnlySet<string> SupportVariables => new HashSet<string>(this.SelectMany((IVariableAdapter x) => x.SupportVariables));

	public IVariableLookup VariableLookup => this;

	public bool Support => true;

	public VariableAdapterGroup(string name)
	{
		Name = name;
	}

	public VariableInfo? GetTag(string name)
	{
		using (List<IVariableAdapter>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IVariableAdapter current = enumerator.Current;
				if (current.SupportVariables.Contains(name))
				{
					return current.GetTag(name);
				}
			}
		}
		return null;
	}

	public async Task<ReadWriteResult<IReadOnlyDictionary<string, TOutValue>>?> RunVariableAsync<TInValue, TOutValue>(IEnumerable<TInValue> values, Func<TInValue, CancellationToken, Task<ReadWriteResult<IReadOnlyDictionary<string, TOutValue>>?>> func, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, TOutValue> resultMap = new Dictionary<string, TOutValue>();
		Dictionary<string, VarValueCheckResult> checkResult = new Dictionary<string, VarValueCheckResult>();
		ReadWriteResult<IReadOnlyDictionary<string, TOutValue>> result = new ReadWriteResult<IReadOnlyDictionary<string, TOutValue>>
		{
			Code = ReadWriteCodeResult.Success,
			Content = resultMap,
			CheckResults = checkResult
		};
		bool allFail = true;
		bool allNoInit = true;
		bool allOther = true;
		foreach (TInValue value in values)
		{
			ReadWriteResult<IReadOnlyDictionary<string, TOutValue>> readWriteResult = await func(value, token);
			if (readWriteResult?.Content != null)
			{
				foreach (KeyValuePair<string, TOutValue> item in readWriteResult.Content)
				{
					resultMap[item.Key] = item.Value;
				}
				if (readWriteResult.Code == ReadWriteCodeResult.Fail || readWriteResult.Code == ReadWriteCodeResult.PartSuccess)
				{
					result.Code = ReadWriteCodeResult.PartSuccess;
				}
				if (readWriteResult.Code != ReadWriteCodeResult.Fail)
				{
					allFail = false;
				}
				if (readWriteResult.Code != ReadWriteCodeResult.NotInited)
				{
					allNoInit = false;
				}
				if (readWriteResult.Code != ReadWriteCodeResult.Other)
				{
					allOther = false;
				}
			}
			if (readWriteResult?.CheckResults == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, VarValueCheckResult> checkResult2 in readWriteResult.CheckResults)
			{
				checkResult[checkResult2.Key] = checkResult2.Value;
				Activity.Current?.SetTag("code." + checkResult2.Key, checkResult2.Value);
			}
		}
		if (allFail)
		{
			result.Code = ReadWriteCodeResult.Fail;
		}
		else if (allNoInit)
		{
			result.Code = ReadWriteCodeResult.NotInited;
		}
		else if (allOther)
		{
			result.Code = ReadWriteCodeResult.Other;
		}
		Activity.Current?.SetTag("total.code", result.Code);
		return result;
	}

	public virtual Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> ReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		Dictionary<IVariableAdapter, List<string>> dictionary = (from x in names
			where this.IsSupports(x)
			group x by this.GetAdapterByVariable(x)).ToDictionary((IGrouping<IVariableAdapter, string> x) => x.Key, (IGrouping<IVariableAdapter, string> x) => x.Select((string y) => y).ToList());
		Activity current = Activity.Current;
		if (current != null)
		{
			foreach (KeyValuePair<IVariableAdapter, List<string>> item in dictionary)
			{
				string name = "Raise(" + item.Key.Name + ")";
				ActivityTagsCollection tags = new ActivityTagsCollection(new KeyValuePair<string, object>[1]
				{
					new KeyValuePair<string, object>("names", item.Value)
				});
				current.AddEvent(new ActivityEvent(name, default, tags));
			}
		}
		return RunVariableAsync(dictionary.AsEnumerable(), (KeyValuePair<IVariableAdapter, List<string>> item, CancellationToken tk) => item.Key.ReadVariableAsync(item.Value, traceId, token), token);
	}

	public Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, CancellationToken token = default(CancellationToken), IEnumerable<string>? notifyVariables = null, Guid? traceId = null)
	{
		return WriteVariableAsync(variables, traceId, notifyVariables, force: false, token);
	}

	public virtual Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, IEnumerable<string>? notifyVariables = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		Dictionary<IVariableAdapter, Dictionary<string, object>> dictionary = (from x in variables
			where this.IsSupports(x.Key)
			group x by this.GetAdapterByVariable(x.Key)).ToDictionary((IGrouping<IVariableAdapter, KeyValuePair<string, object>> x) => x.Key, (IGrouping<IVariableAdapter, KeyValuePair<string, object>> x) => x.ToDictionary((KeyValuePair<string, object> y) => y.Key, (KeyValuePair<string, object> y) => y.Value));
		Activity current = Activity.Current;
		if (current != null)
		{
			foreach (KeyValuePair<IVariableAdapter, Dictionary<string, object>> item in dictionary)
			{
				string name = "Raise" + item.Key.Name;
				ActivityTagsCollection tags = new ActivityTagsCollection(item.Value);
				current.AddEvent(new ActivityEvent(name, default, tags));
			}
		}
		return RunVariableAsync(dictionary.AsEnumerable(), (KeyValuePair<IVariableAdapter, Dictionary<string, object>> item, CancellationToken tk) => item.Key.WriteVariableAsync(item.Value, traceId, notifyVariables, force, token), token);
	}

	public void Dispose()
	{
		using (List<IVariableAdapter>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Dispose();
			}
		}
		GC.SuppressFinalize(this);
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return this.Where((IVariableAdapter x) => x.VariableLookup.Support).SelectMany((IVariableAdapter x) => x.VariableLookup.Lookup());
	}

	public virtual async Task ReceivedTagChangedAsync(object? sender, TagChangedEventArgs args)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			await enumerator.Current.ReceivedTagChangedAsync(sender, args);
		}
	}

	public ReadWriteMode? GetReadWriteMode(string name)
	{
		using (List<IVariableAdapter>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IVariableAdapter current = enumerator.Current;
				if (current.SupportVariables.Contains(name))
				{
					ReadWriteMode? readWriteMode = current.GetReadWriteMode(name);
					if (readWriteMode.HasValue)
					{
						return readWriteMode;
					}
				}
			}
		}
		return null;
	}
}
