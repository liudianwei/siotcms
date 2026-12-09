using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Expression;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Internals;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Adapters;

public class ExpressionVariableAdapter : KnowsVariableAdapter, IVariableLookup
{
	private readonly ConcurrentDictionary<string, IVariableValue?> valueCache;

	private readonly ImmutableHashSet<string> refVariables;

	public IVariableAdapter RootAdapter { get; }

	public IReadOnlyList<ExpressionMapping> ExpressionVariables { get; }

	public bool Support => true;

	public override string Name => "expression";

	public override IVariableLookup VariableLookup => this;

	public ExpressionVariableAdapter(IReadOnlyList<ExpressionMapping> expressionMappings, IVariableAdapter rootAdapter, IVariableDataCachePool dataCache)
		: base(expressionMappings.Select((ExpressionMapping x) => x.Tag).ToList(), dataCache)
	{
		RootAdapter = rootAdapter;
		ExpressionVariables = expressionMappings;
		refVariables = ImmutableHashSet.CreateRange(expressionMappings.SelectMany((ExpressionMapping x) => x.Variables));
		valueCache = new ConcurrentDictionary<string, IVariableValue>();
	}

	public ExpressionVariableAdapter LoadValues()
	{
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = ReadVariable(ExpressionVariables.Select((ExpressionMapping x) => x.Tag.Name).ToList());
		if (readWriteResult?.Content != null && readWriteResult.Content.Count > 0)
		{
			DataCachePool.Default.WriteAndNotify(readWriteResult.Content.Where((KeyValuePair<string, IVariableValue> x) => x.Value != null).ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value), this, DateTime.Now);
		}
		return this;
	}

	public ExpressionMapping? GetExpressionMapping(string name)
	{
		return ExpressionVariables.FirstOrDefault((ExpressionMapping x) => x.Tag.Name == name);
	}

	public override VariableInfo? GetTag(string name)
	{
		return GetExpressionMapping(name)?.Tag;
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return ExpressionVariables.Select((ExpressionMapping x) => x.Tag);
	}

	public List<string> GetRequiredVariableNames(IReadOnlyList<string> names)
	{
		List<string> list = new List<string>();
		foreach (string name in names)
		{
			ExpressionMapping expressionMapping = GetExpressionMapping(name);
			if (expressionMapping != null)
			{
				list.AddRange(expressionMapping.Variables);
			}
		}
		return list.Distinct().ToList();
	}

	protected override Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		return Task.FromResult(ReadVariable(names, traceId, token));
	}

	public ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? ReadVariable(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		List<string> requiredVariableNames = GetRequiredVariableNames(names);
		Dictionary<string, object?> valueMap = new Dictionary<string, object>();
		foreach (string item in requiredVariableNames)
		{
			if (DataCachePool.Default.Raws.TryGetValue(item, out IVariableValue value))
			{
				valueMap[item] = value?.Value;
			}
			else
			{
				valueMap[item] = null;
			}
		}
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		bool flag = false;
		foreach (string name in names)
		{
			ExpressionMapping expressionMapping = GetExpressionMapping(name);
			if (expressionMapping != null)
			{
				object obj = null;
				DataQuality value2 = DataQuality.Good;
				try
				{
					ExpressionParameter[] parameters = expressionMapping.Variables.Select((string x) => new ExpressionParameter(x, valueMap[x])).ToArray();
					obj = expressionMapping.Expression.Execute(parameters);
					obj = VarValueConverter.FitValueToDataType(obj, expressionMapping.Tag.DataType);
					RuntimeValueActivitySource.ExpressionEvalSucceed(traceId?.ToString(), name, expressionMapping.Expression.Source, obj?.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "ReadVariable", 124);
				}
				catch (Exception ex)
				{
					obj = null;
					value2 = DataQuality.NotFormat;
					RuntimeValueActivitySource.ExpressionEvalFail(traceId?.ToString(), name, expressionMapping.Expression.Source, ex.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "ReadVariable", 133);
				}
				dictionary[name] = new VariableValue
				{
					Tag = expressionMapping.Tag,
					DataQuality = value2,
					Value = obj,
					UpdateTime = DateTime.Now
				};
			}
			else
			{
				dictionary[name] = new VariableValue
				{
					DataQuality = DataQuality.NotExist,
					UpdateTime = DateTime.Now
				};
				flag = true;
				RuntimeValueActivitySource.ExpressionNotFound(traceId?.ToString(), name, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "ReadVariable", 154);
			}
		}
		ReadWriteCodeResult code = ReadWriteCodeResult.Success;
		if (dictionary.Count == 0)
		{
			code = ReadWriteCodeResult.Fail;
		}
		else if ((dictionary.Count != names.Count) & flag)
		{
			code = ReadWriteCodeResult.PartSuccess;
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
		{
			Code = code,
			Content = dictionary
		};
	}

	protected override Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		RuntimeValueActivitySource.ExpressionWrite(traceId?.ToString(), JsonSerializer.Serialize(variables), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "OnWriteVariableAsync", 174);
		return Task.FromResult(new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
		{
			Code = ReadWriteCodeResult.Other
		});
	}

	protected override async Task OnReceivedTagChangedAsync(object? sender, TagChangedEventArgs args)
	{
		if (Activity.Current != null)
		{
			RuntimeValueActivitySource.ExpressionReceivedTagChanged(args.TraceId?.ToString(), JsonSerializer.Serialize(args.Changeds.ToDictionary((TagValueChanged x) => x.Name, (TagValueChanged x) => new
			{
				Old = x.Old?.Value,
				New = x.New?.Value
			})), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "OnReceivedTagChangedAsync", 184);
		}
		IEnumerable<TagValueChanged> affects = args.Changeds.Where((TagValueChanged x) => refVariables.Contains(x.Name));
		if (affects.Any())
		{
			HashSet<string> affectVariables = new HashSet<string>(affects.Select((TagValueChanged x) => x.Name));
			List<string> list = (from x in ExpressionVariables
				where x.Variables.Any((string y) => affectVariables.Contains(y))
				select x.Tag.Name).Distinct().ToList();
			RuntimeValueActivitySource.ExpressionReceivedStartCalcValue(args.TraceId?.ToString(), JsonSerializer.Serialize(list), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "OnReceivedTagChangedAsync", 192);
			ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await ReadVariableAsync(list);
			RuntimeValueActivitySource.ExpressionReceivedCalcComplated(args.TraceId?.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "OnReceivedTagChangedAsync", 194);
			if (readWriteResult?.Content != null && readWriteResult.Content.Count > 0)
			{
				DataCachePool.Default.WriteAndNotify(readWriteResult.Content.Where((KeyValuePair<string, IVariableValue> x) => x.Value != null).ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value), this, DateTime.Now);
			}
			{
				foreach (TagValueChanged item in affects)
				{
					valueCache.AddOrUpdate(item.Name, item.New, (string _, IVariableValue? __) => item.New);
				}
				return;
			}
		}
		RuntimeValueActivitySource.ExpressionReceivedSkip(args.TraceId?.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\ExpressionVariableAdapter.cs", "OnReceivedTagChangedAsync", 209);
	}

	public override ReadWriteMode? GetReadWriteMode(string name)
	{
		return ReadWriteMode.Read;
	}
}
