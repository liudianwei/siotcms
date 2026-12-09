using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Adapters;

public class IoMappingVariableAdapter : KnowsVariableAdapter, IVariableLookup
{
	private readonly ImmutableHashSet<string> refVariables;

	public override string Name => "iomap";

	public IReadOnlyList<IoMapping> Mappings { get; }

	public override IVariableLookup VariableLookup => this;

	public IVariableAdapter RootAdapter { get; }

	public bool Support => true;

	public IoMappingVariableAdapter(IReadOnlyList<IoMapping> mappings, IVariableAdapter rootAdapter, IVariableDataCachePool dataCache)
		: base(mappings.Select((IoMapping x) => x.Tag).ToList(), dataCache)
	{
		Mappings = mappings;
		RootAdapter = rootAdapter;
		refVariables = ImmutableHashSet.CreateRange(mappings.Select((IoMapping x) => x.MappedTag.Name));
	}

	public IoMapping? GetIoMapping(string name)
	{
		return Mappings.FirstOrDefault((IoMapping x) => x.Tag.Name == name);
	}

	public override VariableInfo? GetTag(string name)
	{
		return GetIoMapping(name)?.Tag;
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return Mappings.Select((IoMapping x) => x.Tag);
	}

	public Dictionary<string, string> GetReplaceNames(IReadOnlyList<string> names, ReadWriteMode? mode = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(names.Count);
		for (int i = 0; i < names.Count; i++)
		{
			string text = names[i];
			IoMapping ioMapping = GetIoMapping(text);
			if (ioMapping != null && mode.HasValue && (ioMapping.Mode == ReadWriteMode.ReadWrite || mode == ioMapping.Mode))
			{
				dictionary[text] = ioMapping.MappedTag.Name;
			}
		}
		return dictionary;
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, string> mapMap = GetReplaceNames(names, ReadWriteMode.Read);
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await RootAdapter.ReadVariableAsync(mapMap.Values.Distinct().ToList(), traceId, token);
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		if (readWriteResult?.Content != null)
		{
			foreach (KeyValuePair<string, IVariableValue> item in readWriteResult.Content)
			{
				KeyValuePair<string, string> keyValuePair = mapMap.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == item.Key);
				if (keyValuePair.Key != null)
				{
					dictionary[keyValuePair.Key] = item.Value;
				}
			}
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
		{
			Code = (readWriteResult?.Code ?? ReadWriteCodeResult.Fail),
			Content = dictionary
		};
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, string> mapMap = GetReplaceNames(variables.Keys.ToList(), ReadWriteMode.Write);
		Dictionary<string, DataQuality?> retMap = new Dictionary<string, DataQuality?>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> variable in variables)
		{
			if (mapMap.TryGetValue(variable.Key, out string value))
			{
				dictionary[value] = variable.Value;
			}
			else
			{
				retMap[variable.Key] = null;
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, string> item2 in mapMap)
		{
			IoMapping ioMapping = GetIoMapping(item2.Key);
			if (ioMapping != null && ioMapping.Mode != ReadWriteMode.Write)
			{
				hashSet.Add(item2.Key);
			}
		}
		if (dictionary.Count == 0)
		{
			return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
			{
				Code = ReadWriteCodeResult.Success,
				Content = new Dictionary<string, DataQuality?>(0)
			};
		}
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await RootAdapter.WriteVariableAsync(dictionary, token, hashSet);
		if (readWriteResult?.Content != null)
		{
			foreach (KeyValuePair<string, DataQuality?> item in readWriteResult.Content)
			{
				KeyValuePair<string, string> keyValuePair = mapMap.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == item.Key);
				if (keyValuePair.Key != null)
				{
					retMap[keyValuePair.Key] = item.Value;
					if (readWriteResult?.CheckResults != null && readWriteResult.CheckResults.TryGetValue(item.Key, out var value2))
					{
						readWriteResult.CheckResults[keyValuePair.Key] = value2;
					}
				}
			}
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
		{
			Code = (readWriteResult?.Code ?? ReadWriteCodeResult.Fail),
			Content = retMap,
			CheckResults = readWriteResult?.CheckResults
		};
	}

	protected override Task OnReceivedTagChangedAsync(object? sender, TagChangedEventArgs args)
	{
		IEnumerable<TagValueChanged> enumerable = args.Changeds.Where((TagValueChanged x) => refVariables.Contains(x.Name));
		if (enumerable.Any())
		{
			Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
			foreach (TagValueChanged item in enumerable)
			{
				foreach (IoMapping item2 in Mappings.Where((IoMapping x) => x.MappedTag.Name == item.Name))
				{
					IoMapping ioMapping = GetIoMapping(item2.Tag.Name);
					if (ioMapping != null && ioMapping.Mode == ReadWriteMode.Write)
					{
						dictionary[item2.Tag.Name] = new VariableValue
						{
							DataQuality = (item.New?.DataQuality ?? DataQuality.Other),
							Tag = item2.Tag,
							UpdateTime = (item.New?.UpdateTime ?? DateTime.Now)
						};
					}
					else
					{
						dictionary[item2.Tag.Name] = item.New;
					}
				}
			}
			if (dictionary.Count != 0)
			{
				DataCachePool.Default.WriteAndNotify(dictionary, this, DateTime.Now);
			}
		}
		return Task.CompletedTask;
	}

	public override ReadWriteMode? GetReadWriteMode(string name)
	{
		return GetIoMapping(name)?.Mode;
	}

	protected override bool NeedCacheWriteAndNotify(IReadOnlyDictionary<string, object?> variables, ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? result)
	{
		return false;
	}
}
