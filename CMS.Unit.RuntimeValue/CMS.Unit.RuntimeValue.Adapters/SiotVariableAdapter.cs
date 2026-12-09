using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Internals;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.RuntimeValue.SIOT;
using Microsoft.Extensions.Configuration;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Unit.RuntimeValue.Adapters;

public class SiotVariableAdapter : KnowsVariableAdapter, IVariableLookup
{
	private readonly Dictionary<string, IOVariableConfig?> variableConfigMap = new Dictionary<string, IOVariableConfig>();

	private SiotCommunicationMode _communicationMode = SiotCommunicationMode.Grpc;

	private readonly ISiotClient _siotClient;

	public override string Name => "siot";

	public SiotTagReadTagMode ReadTagMode { get; set; } = SiotTagReadTagMode.DirectByPdu;

	public ISiotRemote SiotRemote { get; }

	public bool Support => true;

	public override IVariableLookup VariableLookup => this;

	public SiotVariableAdapter(IReadOnlyList<VariableInfo> variables, IVariableDataCachePool dataCache, ISiotRemote siotRemote, ISiotClient siotClient, IConfiguration configuration)
		: base(variables, dataCache)
	{
		foreach (VariableInfo variable in variables)
		{
			variableConfigMap[variable.Name] = variable.GetConfig<IOVariableConfig>();
		}
		SiotRemote = siotRemote;
		_siotClient = siotClient;
		InitializeCommunicationMode(configuration);
	}

	public IOVariableConfig? DangerousGetVariableConfig(string name)
	{
		if (!variableConfigMap.TryGetValue(name, out IOVariableConfig value))
		{
			return null;
		}
		return value;
	}

	private IReadOnlyList<string> GetValiableVariables(IEnumerable<string> names, ReadWriteMode mode)
	{
		List<string> list = new List<string>();
		foreach (string name in names)
		{
			if (variableConfigMap.TryGetValue(name, out IOVariableConfig value) && value != null && (value.ReadWriteMode == ReadWriteMode.ReadWrite || value.ReadWriteMode == mode))
			{
				list.Add(name);
			}
		}
		return list;
	}

	protected override IReadOnlyList<string> NeedCacheRead(IReadOnlyList<string> names, ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? result)
	{
		List<string> list = new List<string>();
		foreach (string name in names)
		{
			if (variableConfigMap.TryGetValue(name, out IOVariableConfig value) && value != null && value.CollectMode == CollectMode.OnDemand)
			{
				list.Add(name);
			}
		}
		return list;
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		names = GetValiableVariables(names, ReadWriteMode.Read);
		if (_communicationMode == SiotCommunicationMode.Grpc)
		{
			SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>> siotReadWriteResult = await SiotRemote.ReadTagsAsync(names, ReadTagMode, traceId ?? Guid.NewGuid());
			return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
			{
				Code = (ReadWriteCodeResult)siotReadWriteResult.Code,
				Content = ((IEnumerable<KeyValuePair<string, SiotTagValue>>)siotReadWriteResult.Content).ToDictionary((Func<KeyValuePair<string, SiotTagValue>, string>)((KeyValuePair<string, SiotTagValue> x) => x.Key), (Func<KeyValuePair<string, SiotTagValue>, IVariableValue>)((KeyValuePair<string, SiotTagValue> x) =>
				{
					VariableInfo tag = GetTag(x.Key);
					object value = null;
					try
					{
						value = tag.ToValue(x.Value.Data);
					}
					catch
					{
					}
					return new VariableValue
					{
						Value = value,
						DataQuality = (DataQuality)x.Value.Quality,
						Tag = tag
					};
				}))
			};
		}
		SiotReadWriteResult<IReadOnlyDictionary<string, SYC.SIOT.Client.Model.SiotTagValue>> siotReadWriteResult2 = await _siotClient.ReadTagsAsync(names, ReadTagMode, traceId ?? Guid.NewGuid());
		return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
		{
			Code = (ReadWriteCodeResult)siotReadWriteResult2.Code,
			Content = ((IEnumerable<KeyValuePair<string, SYC.SIOT.Client.Model.SiotTagValue>>)siotReadWriteResult2.Content).ToDictionary((Func<KeyValuePair<string, SYC.SIOT.Client.Model.SiotTagValue>, string>)((KeyValuePair<string, SYC.SIOT.Client.Model.SiotTagValue> x) => x.Key), (Func<KeyValuePair<string, SYC.SIOT.Client.Model.SiotTagValue>, IVariableValue>)((KeyValuePair<string, SYC.SIOT.Client.Model.SiotTagValue> x) =>
			{
				VariableInfo tag = GetTag(x.Key);
				object value = null;
				try
				{
					value = tag.ToValue(x.Value.Data);
				}
				catch
				{
				}
				return new VariableValue
				{
					Value = value,
					DataQuality = (DataQuality)x.Value.Quality,
					Tag = tag
				};
			}))
		};
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		IReadOnlyList<string> avaliableNames = GetValiableVariables(variables.Keys, ReadWriteMode.Write);
		if (avaliableNames.Count == 0)
		{
			return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
			{
				Code = ReadWriteCodeResult.Success,
				Content = new Dictionary<string, DataQuality?>(0)
			};
		}
		Dictionary<string, DataQuality?> map = new Dictionary<string, DataQuality?>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, VarValueCheckResult> checkResult = new Dictionary<string, VarValueCheckResult>();
		foreach (KeyValuePair<string, object> item in variables.Where((KeyValuePair<string, object> x) => avaliableNames.Contains(x.Key)))
		{
			VariableInfo tag = GetTag(item.Key);
			if (tag == null)
			{
				continue;
			}
			try
			{
				VarValueCheckResult? varValueCheckResult = null;
				if (!variableConfigMap.TryGetValue(item.Key, out IOVariableConfig value) || value == null)
				{
					goto IL_0441;
				}
				if ((!value.Zoom.HasValue || value.Zoom == 1.0) && !VarValueConverter.CheckConvert(item.Value?.ToString(), tag.DataType))
				{
					varValueCheckResult = VarValueConverter.Check(item.Value?.ToString(), tag.DataType, value.Zoom);
					varValueCheckResult = new VarValueCheckResult(succeed: false, varValueCheckResult.Value.Value, varValueCheckResult.Value.Max, varValueCheckResult.Value.Min);
				}
				if (!varValueCheckResult.HasValue)
				{
					varValueCheckResult = VarValueConverter.Check(item.Value?.ToString(), tag.DataType, value.Zoom);
					if (varValueCheckResult.HasValue && varValueCheckResult.Value.Succeed && value.Digit.HasValue && (tag.DataType & VariableDataType.DecimalWithoutBoolTypes) != 0)
					{
						VarValueCheckResult value2 = varValueCheckResult.Value;
						decimal num = (decimal)Convert.ChangeType(value2.Value, typeof(decimal));
						if (value.Digit.HasValue)
						{
							num = value.ReadWriteRule switch
							{
								ReadWriteRule.RoundDown => Math.Round(num, value.Digit.Value, MidpointRounding.ToZero), 
								ReadWriteRule.Round => Math.Round(num, value.Digit.Value, MidpointRounding.AwayFromZero), 
								ReadWriteRule.RoundUp => (!(num < 0m)) ? Math.Round(num, value.Digit.Value, MidpointRounding.ToPositiveInfinity) : Math.Round(num, value.Digit.Value, MidpointRounding.ToNegativeInfinity), 
								_ => decimal.Parse(num.ToString($"F{value.Digit}")), 
							};
						}
						if (value.Zoom.HasValue && value.Zoom != 1.0 && VariableDataType.IntegerTypes.HasFlag(tag.DataType))
						{
							num = decimal.Truncate(num / (decimal)value.Zoom.Value) * (decimal)value.Zoom.Value;
						}
						varValueCheckResult = new VarValueCheckResult(value2.Succeed, num, value2.Max, value2.Min);
					}
				}
				checkResult[item.Key] = varValueCheckResult.Value;
				if (varValueCheckResult.Value.Succeed)
				{
					goto IL_0441;
				}
				map[item.Key] = DataQuality.NotFormat;
				continue;
				IL_0441:
				if (varValueCheckResult.HasValue)
				{
					object obj = varValueCheckResult.Value.Value;
					if (obj is bool)
					{
						obj = (((bool)obj) ? "1" : "0");
					}
					VariableDataType variableDataType = tag.DataType;
					if ((variableDataType & VariableDataType.IntegerTypes) != 0 && value != null && value.Zoom.HasValue && value.Zoom != 1.0)
					{
						variableDataType = VariableDataType.Double;
					}
					dictionary[item.Key] = VarValueConverter.ToSiotValue(obj?.ToString(), obj, variableDataType);
				}
				else
				{
					dictionary[item.Key] = VarValueConverter.ToSiotValue(item.Value?.ToString(), item.Value, tag.DataType);
				}
			}
			catch (Exception)
			{
				map[item.Key] = DataQuality.NotFormat;
			}
		}
		if (dictionary.Count == 0)
		{
			RuntimeValueActivitySource.VariableWasNothing(traceId.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\SiotVariableAdapter.cs", "OnWriteVariableAsync", 250);
			return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
			{
				Code = ReadWriteCodeResult.Fail,
				Content = map,
				CheckResults = checkResult
			};
		}
		RuntimeValueActivitySource.PreparedVariables(traceId.ToString(), JsonSerializer.Serialize(dictionary), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\RuntimeValue\\CMS.Unit.RuntimeValue\\Adapters\\SiotVariableAdapter.cs", "OnWriteVariableAsync", 258);
		SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>> siotReadWriteResult = ((_communicationMode != SiotCommunicationMode.Grpc) ? (await _siotClient.WriteTagsAsync(dictionary, traceId.Value)) : (await SiotRemote.WriteTagsAsync(dictionary, traceId.Value)));
		foreach (KeyValuePair<string, SiotTagDataQuality> item2 in siotReadWriteResult.Content)
		{
			map[item2.Key] = (DataQuality)item2.Value;
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
		{
			Code = (ReadWriteCodeResult)siotReadWriteResult.Code,
			Content = map,
			CheckResults = checkResult
		};
	}

	public override VariableInfo? GetTag(string name)
	{
		DicVariables.TryGetValue(name, out VariableInfo value);
		return value;
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return Variables;
	}

	public override ReadWriteMode? GetReadWriteMode(string name)
	{
		if (!variableConfigMap.TryGetValue(name, out IOVariableConfig value))
		{
			return null;
		}
		return value?.ReadWriteMode;
	}

	public SiotVariableAdapter LoadValues()
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (string supportVariable in SupportVariables)
		{
			dictionary[supportVariable] = new VariableValue
			{
				CollectStatus = false,
				DataQuality = DataQuality.DeviceDisconnect,
				Mode = GetReadWriteMode(supportVariable).GetValueOrDefault(),
				UpdateTime = DateTime.Now,
				Tag = GetTag(supportVariable),
				Value = null
			};
		}
		if (dictionary.Count > 0)
		{
			DataCachePool.Default.WriteAndNotify(dictionary, this, DateTime.Now);
		}
		return this;
	}

	private void InitializeCommunicationMode(IConfiguration configuration)
	{
		string text = configuration["SIOT:CommunicationMode"];
		if (text != null && int.TryParse(text, out var result))
		{
			try
			{
				_communicationMode = (SiotCommunicationMode)result;
			}
			catch (Exception)
			{
			}
		}
	}
}
