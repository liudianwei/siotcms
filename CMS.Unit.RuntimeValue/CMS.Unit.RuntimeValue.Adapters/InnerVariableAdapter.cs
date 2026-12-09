using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Internals;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.RuntimeValue.Models.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Adapters;

public class InnerVariableAdapter : KnowsVariableAdapter, IVariableLookup, IDisposable
{
	private class VarDataUpdate
	{
		public int Id { get; set; }

		public string? ExitValue { get; set; }

		public Dictionary<string, string?>? ExitClientValue { get; set; }

		public VariableScopeType ScopeType { get; set; }

		public string? ClientId { get; set; }

		public DateTime UpdateTime { get; set; }
	}

	private readonly ILogger _logger;

	private readonly Channel<VarDataUpdate> _varDataChannel;

	private readonly ChannelWriter<VarDataUpdate> _channelWriter;

	private readonly ChannelReader<VarDataUpdate> _channelReader;

	private readonly CancellationTokenSource _cancellationTokenSource;

	private readonly Task _backgroundTask;

	private readonly ConcurrentDictionary<int, VarDataUpdate> _pendingUpdates;

	private readonly int _flushIntervalMs;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly object locker = new object();

	private readonly Dictionary<string, InnerVariableBox> varableBoxs;

	private const int BatchSize = 500;

	public override string Name => "inner";

	public override IVariableLookup VariableLookup => this;

	public bool Support => true;

	public InnerVariableAdapter(IReadOnlyList<VariableInfo> varables, IVariableDataCachePool dataCache, IServiceScopeFactory serviceScopeFactory, ILogger logger)
		: base(varables, dataCache)
	{
		varableBoxs = DicVariables.ToDictionary((KeyValuePair<string, VariableInfo> x) => x.Key, (KeyValuePair<string, VariableInfo> x) => new InnerVariableBox(x.Key, x.Value));
		_serviceScopeFactory = serviceScopeFactory;
		_flushIntervalMs = 10000;
		_logger = logger;
		UnboundedChannelOptions options = new UnboundedChannelOptions
		{
			SingleReader = true,
			SingleWriter = false,
			AllowSynchronousContinuations = false
		};
		_varDataChannel = Channel.CreateUnbounded<VarDataUpdate>(options);
		_channelWriter = _varDataChannel.Writer;
		_channelReader = _varDataChannel.Reader;
		_pendingUpdates = new ConcurrentDictionary<int, VarDataUpdate>();
		_cancellationTokenSource = new CancellationTokenSource();
		_backgroundTask = Task.Factory.StartNew(() => ProcessVarDataUpdatesAsync(_cancellationTokenSource.Token), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
	}

	private async Task ProcessVarDataUpdatesAsync(CancellationToken cancellationToken)
	{
		using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_flushIntervalMs));
		try
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				try
				{
					if (!(await timer.WaitForNextTickAsync(cancellationToken)))
					{
						break;
					}
					await FlushPendingUpdatesAsync();
					continue;
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					_logger.LogError(ex2, "后台处理变量数据更新时发生异常: {message}", ex2.Message);
					continue;
				}
				break;
			}
		}
		finally
		{
			try
			{
				await FlushPendingUpdatesAsync();
			}
			catch (Exception ex3)
			{
				_logger.LogError(ex3, "停止后台任务时刷新变量数据发生异常: {message}", ex3.Message);
			}
		}
	}

	private async Task FlushPendingUpdatesAsync()
	{
		while (true)
		{
			if (!_channelReader.TryRead(out VarDataUpdate update))
			{
				break;
			}
			_pendingUpdates.AddOrUpdate(update.Id, update, (int key, VarDataUpdate existing) => (!(update.UpdateTime > existing.UpdateTime)) ? existing : update);
		}
		if (_pendingUpdates.IsEmpty)
		{
			return;
		}
		List<VarDataUpdate> pendingList = _pendingUpdates.Values.ToList();
		_pendingUpdates.Clear();
		try
		{
			using IServiceScope scope = _serviceScopeFactory.CreateScope();
			IVarDataRepository varDataRepo = scope.ServiceProvider.GetRequiredService<IVarDataRepository>();
			Dictionary<int, VarData> dictionary = await varDataRepo.GetByIdsAsync(pendingList.Select((VarDataUpdate x) => x.Id).ToArray());
			List<VarData> varDataAddList = new List<VarData>();
			List<VarData> varDataUpdateList = new List<VarData>();
			foreach (VarDataUpdate item in pendingList)
			{
				VarData varData = dictionary.GetValueOrDefault(item.Id);
				if (varData == null)
				{
					varData = new VarData
					{
						Id = item.Id
					};
					varDataAddList.Add(varData);
				}
				else
				{
					varDataUpdateList.Add(varData);
				}
				if (item.ScopeType == VariableScopeType.Server)
				{
					varData.ExitValue = item.ExitValue;
				}
				else if (item.ScopeType == VariableScopeType.Client && !string.IsNullOrWhiteSpace(item.ClientId))
				{
					VarData varData2 = varData;
					if (varData2.ExitClientValue == null)
					{
						varData2.ExitClientValue = new Dictionary<string, string>();
					}
					varData.ExitClientValue[item.ClientId] = item.ExitValue;
				}
			}
			if (varDataAddList.Count > 0)
			{
				for (int i = 0; i < varDataAddList.Count; i += 500)
				{
					List<VarData> entities = varDataAddList.Skip(i).Take(500).ToList();
					await varDataRepo.AddRangeAsync(entities);
				}
			}
			if (varDataUpdateList.Count > 0)
			{
				for (int i = 0; i < varDataUpdateList.Count; i += 500)
				{
					List<VarData> entities2 = varDataUpdateList.Skip(i).Take(500).ToList();
					await varDataRepo.UpdateRangeAsync(entities2);
				}
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "刷新变量数据到数据库时发生异常: {message}", ex.Message);
			foreach (VarDataUpdate item2 in pendingList)
			{
				_pendingUpdates.TryAdd(item2.Id, item2);
			}
		}
	}

	private void EnqueueVarDataUpdate(VarDataUpdate update)
	{
		if (!_channelWriter.TryWrite(update))
		{
			Console.WriteLine("Channel已关闭，丢弃变量数据更新");
		}
	}

	public override VariableInfo? GetTag(string name)
	{
		return GetBox(name)?.Tag;
	}

	private InnerVariableBox? GetBox(string name)
	{
		varableBoxs.TryGetValue(name, out InnerVariableBox value);
		return value;
	}

	public Dictionary<string, InnerVariableBox> DangerouGetVariableBox()
	{
		return varableBoxs;
	}

	public InnerVariableAdapter LoadValues(VarData[] data)
	{
		IEnumerable<KeyValuePair<string, InnerVariableBox>> enumerable = varableBoxs.Where((KeyValuePair<string, InnerVariableBox> x) => x.Value.Tag.ScopeType == VariableScopeType.Server);
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (KeyValuePair<string, InnerVariableBox> item in enumerable)
		{
			InnerVariableConfig config = item.Value.Tag.GetConfig<InnerVariableConfig>();
			if (config == null)
			{
				continue;
			}
			object value = null;
			DataQuality value2 = DataQuality.Good;
			try
			{
				if (config.InitType == InitValueType.Set)
				{
					value = VarValueConverter.ToValue(config.SetValue, item.Value.Tag.DataType, truncate: true);
				}
				else if (config.InitType == InitValueType.Exit)
				{
					value = VarValueConverter.ToValue(data.FirstOrDefault((VarData x) => x.Id == item.Value.Tag.Id)?.ExitValue, item.Value.Tag.DataType, truncate: true);
				}
			}
			catch (Exception)
			{
				value2 = DataQuality.NotFormat;
			}
			item.Value.value = new VariableValue
			{
				DataQuality = value2,
				Value = value,
				Tag = item.Value.Tag,
				UpdateTime = DateTime.Now
			};
			dictionary[item.Key] = item.Value.value;
		}
		WriteValueToAutoDataCache(dictionary, DateTime.Now);
		return this;
	}

	public InnerVariableAdapter LoadClientValues(string[] clientIds, VarData[] data)
	{
		clientIds.ToList().ForEach((string x) =>
		{
			LoadClientValues(x, data);
		});
		return this;
	}

	public InnerVariableAdapter LoadClientValues(string clientId, VarData[] data)
	{
		IEnumerable<KeyValuePair<string, InnerVariableBox>> enumerable = varableBoxs.Where((KeyValuePair<string, InnerVariableBox> x) => x.Value.Tag.ScopeType == VariableScopeType.Client);
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (KeyValuePair<string, InnerVariableBox> item in enumerable)
		{
			InnerVariableConfig config = item.Value.Tag.GetConfig<InnerVariableConfig>();
			if (config == null)
			{
				continue;
			}
			object value;
			try
			{
				if (config.InitType == InitValueType.Set)
				{
					value = VarValueConverter.ToValue(config.SetValue, item.Value.Tag.DataType, truncate: true);
					goto IL_00f5;
				}
				if (config.InitType == InitValueType.Exit)
				{
					Dictionary<string, string?>? dictionary2 = data.FirstOrDefault((VarData x) => x.Id == item.Value.Tag.Id)?.ExitClientValue;
					value = VarValueConverter.ToValue((dictionary2 != null) ? dictionary2.GetValueOrDefault(clientId) : null, item.Value.Tag.DataType, truncate: true);
					goto IL_00f5;
				}
			}
			catch
			{
				value = null;
				goto IL_00f5;
			}
			continue;
			IL_00f5:
			item.Value.value = new VariableValue
			{
				DataQuality = DataQuality.Good,
				Value = value,
				Tag = item.Value.Tag,
				UpdateTime = DateTime.Now
			};
			dictionary[item.Key] = item.Value.value;
		}
		WriteValueToDataCache(clientId, dictionary, DateTime.Now);
		return this;
	}

	public virtual ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? WriteVariable(IReadOnlyDictionary<string, object?> variables, string traceId, bool force = false)
	{
		Dictionary<string, DataQuality?> dictionary = new Dictionary<string, DataQuality?>();
		int num = 0;
		RuntimeValueActivitySource.StartGetLock(traceId, JsonSerializer.Serialize(variables), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 355);
		lock (locker)
		{
			RuntimeValueActivitySource.GotLock(traceId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 358);
			foreach (KeyValuePair<string, object> variable in variables)
			{
				if (varableBoxs.TryGetValue(variable.Key, out InnerVariableBox value))
				{
					InnerVariableBox box = GetBox(variable.Key);
					if (!force && box.InnerConfig.ReadWriteMode == ReadWriteMode.Read)
					{
						RuntimeValueActivitySource.InnerVairableNotFoundOrReadWriteonly(traceId, variable.Key, box.InnerConfig.ReadWriteMode, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 366);
						continue;
					}
					string oldValue = box.value?.Value?.ToString();
					try
					{
						value.value = new VariableValue
						{
							DataQuality = DataQuality.Good,
							Tag = box.Tag,
							UpdateTime = DateTime.Now,
							Value = VarValueConverter.ToValueCLR(variable.Value, box.Tag.DataType, numberTypeAutoConvertNumber: false, enableNotZeroIsTrue: false)
						};
						dictionary[variable.Key] = DataQuality.Good;
						num++;
						RuntimeValueActivitySource.InnerSetValue(traceId, box.Tag.Id, box.Tag.Name, oldValue, value.value?.Value?.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 381);
						if (box.InnerConfig.InitType != InitValueType.Exit)
						{
							continue;
						}
						string exitValue = box.Tag.ToDisplayString(value.value?.Value);
						if (box.Tag.ScopeType == VariableScopeType.Server)
						{
							EnqueueVarDataUpdate(new VarDataUpdate
							{
								Id = box.Tag.Id,
								ExitValue = exitValue,
								ScopeType = VariableScopeType.Server,
								UpdateTime = DateTime.Now
							});
							continue;
						}
						string text = DataCachePool.TryGetClientId();
						if (!string.IsNullOrWhiteSpace(text))
						{
							EnqueueVarDataUpdate(new VarDataUpdate
							{
								Id = box.Tag.Id,
								ExitValue = exitValue,
								ScopeType = VariableScopeType.Client,
								ClientId = text,
								UpdateTime = DateTime.Now
							});
						}
					}
					catch (Exception ex)
					{
						dictionary[variable.Key] = DataQuality.NotFormat;
						RuntimeValueActivitySource.InnerSetValueFail(traceId, box.Tag.Id, box.Tag.Name, oldValue, value.value?.Value?.ToString(), ex.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 420);
					}
				}
				else
				{
					dictionary[variable.Key] = DataQuality.NotExist;
					RuntimeValueActivitySource.InnerVairableNotFoundOrReadWriteonly(traceId, variable.Key, ReadWriteMode.ReadWrite, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 426);
				}
			}
		}
		RuntimeValueActivitySource.ReleasedLock(traceId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 430);
		ReadWriteCodeResult readWriteCodeResult = ReadWriteCodeResult.Success;
		if (num != variables.Count)
		{
			readWriteCodeResult = ReadWriteCodeResult.PartSuccess;
		}
		if (num == 0)
		{
			readWriteCodeResult = ReadWriteCodeResult.Fail;
		}
		RuntimeValueActivitySource.InnerSetValueComplated(traceId, num, variables.Count, readWriteCodeResult, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "WriteVariable", 440);
		_logger.LogInformation("Inner set value completed: {result}, {variables},", readWriteCodeResult, variables);
		return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
		{
			Code = readWriteCodeResult,
			Content = dictionary
		};
	}

	protected override void OnWriteAndNotifying(Dictionary<string, IVariableValue> map, ref DateTime now)
	{
		foreach (string item in (from x in map
			where x.Value.DataQuality != DataQuality.Good
			select x.Key).ToList())
		{
			map.Remove(item);
		}
	}

	protected override Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		return Task.FromResult(WriteVariable(variables, traceId?.ToString() ?? string.Empty, force));
	}

	public ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? ReadVariableAsync(IReadOnlyList<string> names, string traceId)
	{
		return ReadVariableAsync(names, traceId, readFromCache: true);
	}

	public ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? ReadVariableAsync(IReadOnlyList<string> names, string traceId, bool readFromCache)
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		int num = 0;
		RuntimeValueActivitySource.StartGetLock(traceId, JsonSerializer.Serialize(names), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "ReadVariableAsync", 468);
		lock (locker)
		{
			RuntimeValueActivitySource.GotLock(traceId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "ReadVariableAsync", 471);
			foreach (string name in names)
			{
				if (varableBoxs.TryGetValue(name, out InnerVariableBox value) && value.InnerConfig.ReadWriteMode != ReadWriteMode.Write)
				{
					if (readFromCache)
					{
						IVariableValue value2 = null;
						if (value.Tag.ScopeType == VariableScopeType.Server && DataCachePool.Default.Raws.TryGetValue(name, out value2))
						{
							dictionary[name] = value2;
							num++;
						}
						else if (value.Tag.ScopeType == VariableScopeType.Client && GetDataCache(VariableScopeType.Client)?.Raws.TryGetValue(name, out value2) == true)
						{
							dictionary[name] = value2;
							num++;
						}
						else
						{
							RuntimeValueActivitySource.InnerVairableNotFoundOrReadWriteonly(traceId, name, value?.InnerConfig.ReadWriteMode ?? ReadWriteMode.ReadWrite, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "ReadVariableAsync", 491);
						}
					}
					else
					{
						dictionary[name] = value.Value;
						num++;
					}
				}
				else
				{
					RuntimeValueActivitySource.InnerVairableNotFoundOrReadWriteonly(traceId, name, value?.InnerConfig.ReadWriteMode ?? ReadWriteMode.ReadWrite, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "ReadVariableAsync", 502);
				}
			}
		}
		RuntimeValueActivitySource.ReleasedLock(traceId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\InnerVariableAdapter.cs", "ReadVariableAsync", 506);
		ReadWriteCodeResult code = ReadWriteCodeResult.Success;
		if (num != names.Count)
		{
			code = ReadWriteCodeResult.PartSuccess;
		}
		if (num == 0)
		{
			code = ReadWriteCodeResult.Fail;
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
		{
			Code = code,
			Content = dictionary
		};
	}

	protected override Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		return Task.FromResult(ReadVariableAsync(names, traceId?.ToString()));
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return varableBoxs.Values.Select((InnerVariableBox box) => box.Tag);
	}

	public override ReadWriteMode? GetReadWriteMode(string name)
	{
		return GetBox(name)?.InnerConfig.ReadWriteMode;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			try
			{
				_channelWriter.Complete();
				_cancellationTokenSource.Cancel();
				if (!_backgroundTask.Wait(TimeSpan.FromSeconds(5.0)))
				{
					Console.WriteLine("后台任务未能在5秒内完成，强制结束");
				}
				_cancellationTokenSource.Dispose();
			}
			catch (Exception value)
			{
				Console.WriteLine($"释放InnerVariableAdapter资源时发生异常: {value}");
			}
		}
		base.Dispose(disposing);
	}
}
