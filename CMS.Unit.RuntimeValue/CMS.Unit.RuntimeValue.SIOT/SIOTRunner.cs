using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Unit.RuntimeValue.SIOT;

public class SIOTRunner
{
	private readonly ILogger<SIOTRunner> _logger;

	private readonly IVariableTypeDeterminer _typeDeterminer;

	private readonly ISiotClient _siotAPI;

	private readonly IServiceScopeFactory _scopeFactory;

	private readonly SemaphoreSlim _semaphoreSlim;

	private readonly ProtocolCache _protocolCache;

	private bool _isNeedSiot;

	private static readonly string format = "0." + new string('#', 100);

	private static readonly DateTime zeroTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);

	public List<SiotTagConfig>? DynamicVariables { get; private set; }

	public SIOTRunner(ISiotClient api, IVariableTypeDeterminer typeDeterminer, IServiceScopeFactory scopeFactory, ILogger<SIOTRunner> logger, ProtocolCache protocolCache)
	{
		_logger = logger;
		_typeDeterminer = typeDeterminer;
		_siotAPI = api;
		_scopeFactory = scopeFactory;
		_semaphoreSlim = new SemaphoreSlim(1);
		_protocolCache = protocolCache;
	}

	public async Task LoadAsync(bool run = true)
	{
		VariableTypeDeterminerLoadParams loadParams = await GetLoadParamsAsync();
		_isNeedSiot = loadParams.Tunnels.Any((VarTunnel x) => x.Type == VariableType.IO);
		bool flag = _semaphoreSlim.CurrentCount == 0;
		if (!flag)
		{
			flag = !(await _semaphoreSlim.WaitAsync(1000));
		}
		if (flag)
		{
			return;
		}
		try
		{
			if (run)
			{
				await _typeDeterminer.LoadAsync(loadParams);
			}
			flag = _isNeedSiot;
			if (flag)
			{
				flag = (await CheckSIOTAsync()).Item1;
			}
			if (!flag)
			{
				return;
			}
			await SendConfig(loadParams);
			if (run)
			{
				await RestartAsync();
				(bool, string) tuple = await CheckSIOTAsync();
				if (tuple.Item1)
				{
					await SendAuth(tuple.Item2 ?? string.Empty);
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Upload config to siot failed");
			throw new Exception("Upload config to siot failed");
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}

	public async Task UnloadAsync()
	{
		if (_isNeedSiot)
		{
			SiotCodeResult siotCodeResult = await _siotAPI.StopVarServiceAsync();
			if (siotCodeResult != SiotCodeResult.Succeed)
			{
				throw new Exception($"SIOT restart failed {siotCodeResult}");
			}
		}
		await _typeDeterminer.UnloadAsync();
	}

	private async Task RestartAsync()
	{
		SiotCodeResult siotCodeResult = await _siotAPI.RestartVarServiceAsync();
		if (siotCodeResult != SiotCodeResult.Succeed)
		{
			throw new Exception($"SIOT restart failed {siotCodeResult}");
		}
	}

	public async Task<(bool, string?)> CheckSIOTAsync(int retry = 5)
	{
		int i = retry;
		while (i-- > 0)
		{
			try
			{
				SiotInfo siotInfo = await _siotAPI.GetInfoAsync();
				_logger.LogInformation("Succeed to connect siot with config");
				return (true, siotInfo.SN);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "Process ({0}/{1})", retry - i, retry);
			}
		}
		return (false, null);
	}

	public async Task SendAuth(string sn)
	{
		string siotPermanentLicense = SIOTAuthHelper.GetSiotPermanentLicense(sn, SIOTAuthHelper.GetFullAuthValue());
		await _siotAPI.AuthorizeAsync(siotPermanentLicense);
	}

	private async Task<VariableTypeDeterminerLoadParams> GetLoadParamsAsync()
	{
		using IServiceScope scope = _scopeFactory.CreateScope();
		IVariableQueryService queryVariableService = scope.ServiceProvider.GetRequiredService<IVariableQueryService>();
		return new VariableTypeDeterminerLoadParams(await queryVariableService.FindTagListAsync(), await queryVariableService.FindGroupListAsync(), await queryVariableService.FindTunnelListAsync(), (await scope.ServiceProvider.GetRequiredService<IVarDataRepository>().GetAllAsync()).ToArray());
	}

	private async Task<SiotCodeResult> SendConfig(VariableTypeDeterminerLoadParams loadParams)
	{
		VarTunnel[] source = loadParams.Tunnels.Where((VarTunnel x) => x.Type == VariableType.IO).ToArray();
		VarTag[] source2 = loadParams.Tags.Where((VarTag x) => x.Type == VariableType.IO).ToArray();
		List<SiotTagDeviceConfig> list = new List<SiotTagDeviceConfig>();
		Dictionary<string, SiotInnerTagConfig> innerCfgs = new Dictionary<string, SiotInnerTagConfig>();
		List<SiotTagConfig> reactiveCfgs = new List<SiotTagConfig>();
		List<SiotTagConfig> onDemandCfgs = new List<SiotTagConfig>();
		Guid arrayId = Guid.NewGuid();
		foreach (VarTunnel tunnel in source.Where((VarTunnel x) => x.Enable))
		{
			VarTunnel varTunnel = null;
			IOTunnelConfig iOTunnelConfig;
			if (tunnel.TypeTag == "SUB")
			{
				varTunnel = source.FirstOrDefault((VarTunnel x) => x.Id == tunnel.ParentId);
				object obj;
				if (varTunnel == null)
				{
					obj = null;
				}
				else
				{
					JsonElement? config = varTunnel.Config;
					obj = (config.HasValue ? config.GetValueOrDefault().Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions) : null);
				}
				iOTunnelConfig = (IOTunnelConfig)obj;
			}
			else
			{
				JsonElement? config = tunnel.Config;
				iOTunnelConfig = (config.HasValue ? config.GetValueOrDefault().Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions) : null);
			}
			if (iOTunnelConfig == null)
			{
				continue;
			}
			Guid guid = TunnelIdToSiotGuid(tunnel.Id);
			string text = tunnel.Name;
			string protocolType = _protocolCache.GetProtocolType(iOTunnelConfig.Protocol);
			List<VarTag> list2 = new List<VarTag>();
			switch (protocolType)
			{
			case "TCP":
				list2.AddRange(source2.Where((VarTag x) => x.TunnelId == tunnel.Id));
				break;
			case "COM":
			{
				if (tunnel.TypeTag != "SUB")
				{
					continue;
				}
				JsonElement? config = tunnel.Config;
				IOSubComTunnelConfig iOSubComTunnelConfig = (config.HasValue ? config.GetValueOrDefault().Deserialize<IOSubComTunnelConfig>(VariableConsts.VariableConfigSerializerOptions) : null);
				if (iOSubComTunnelConfig == null)
				{
					continue;
				}
				iOTunnelConfig.Parameters["Addr_" + iOSubComTunnelConfig.Address] = tunnel.Name;
				foreach (KeyValuePair<string, string> parameter in iOSubComTunnelConfig.Parameters)
				{
					iOTunnelConfig.Parameters[parameter.Key] = parameter.Value;
				}
				IEnumerable<VarTag> collection = source2.Where((VarTag x) => x.TunnelId == tunnel.Id);
				text = varTunnel?.Name ?? tunnel.Name;
				list2.AddRange(collection);
				break;
			}
			case "CNC":
			{
				if (tunnel.TypeTag == "SUB")
				{
					continue;
				}
				VarTunnel[] array = source.Where((VarTunnel x) => x.ParentId == tunnel.Id).ToArray();
				foreach (VarTunnel subTunnel in array)
				{
					list2.AddRange(source2.Where((VarTag x) => x.TunnelId == subTunnel.Id));
				}
				break;
			}
			}
			innerCfgs[text] = new SiotInnerTagConfig
			{
				AddTime = DateTime.Now.Ticks,
				ArrayId = arrayId,
				ArrayName = "系统变量",
				DataType = VariableDataTypeConverter.ToTypeString(VariableDataType.Bool),
				Desc = text + "通道状态",
				Id = guid,
				InitType = "初始设定值",
				Name = VariableConsts.GetTunnelStateSystemTag(text).Name,
				SettingValue = "0"
			};
			SiotTagDeviceConfig siotTagDeviceConfig = new SiotTagDeviceConfig
			{
				Id = guid,
				Name = text,
				Model = iOTunnelConfig.Model,
				Supplier = iOTunnelConfig.Suppiler,
				ProtocolName = iOTunnelConfig.Protocol,
				Params = JObject.Parse(JsonSerializer.Serialize(iOTunnelConfig.Parameters)),
				Variables = new List<SiotTagConfig>()
			};
			list.Add(siotTagDeviceConfig);
			foreach (IGrouping<string, VarTag> groupTags in from x in list2
				group x by $"{x.TunnelId}:{x.GroupId}")
			{
				Guid arrayId2 = Guid.NewGuid();
				string arrayName = arrayId2.ToString();
				if (protocolType == "CNC")
				{
					arrayName = source.First((VarTunnel x) => x.Id == groupTags.First().TunnelId).Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions)?.CncType ?? "CNC";
				}
				foreach (VarTag item2 in groupTags)
				{
					if (!item2.Config.HasValue)
					{
						continue;
					}
					IOVariableConfig iOVariableConfig = item2.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
					if (iOVariableConfig != null)
					{
						string text2 = iOVariableConfig.Digit?.ToString();
						if (string.IsNullOrWhiteSpace(text2) && VariableDataType.IntegerTypes.HasFlag(item2.DataType))
						{
							text2 = (iOVariableConfig.Zoom.HasValue ? GetDecimalPlaces(iOVariableConfig.Zoom.Value).ToString() : "0");
						}
						int mode = iOVariableConfig.ReadWriteMode switch
						{
							ReadWriteMode.ReadWrite => 1, 
							ReadWriteMode.Read => 0, 
							ReadWriteMode.Write => 2, 
							_ => 1, 
						};
						SiotTagConfig item = new SiotTagConfig
						{
							Id = Guid.NewGuid(),
							Name = item2.Name,
							DeviceId = guid,
							AddTime = GetTimeStamp(item2.CreateTime),
							ArrayId = arrayId2,
							ArrayName = arrayName,
							DataType = VariableDataTypeConverter.ToTypeString(item2.DataType),
							Desc = item2.Description,
							Address = iOVariableConfig.Address,
							Digit = text2,
							Rule = (int)iOVariableConfig.ReadWriteRule,
							StringLength = (iOVariableConfig.StringLength?.ToString() ?? string.Empty),
							Zoom = (iOVariableConfig.Zoom?.ToString(format) ?? "1"),
							Interval = iOVariableConfig.Interval,
							CollectPeriod = iOVariableConfig.Interval,
							Mode = mode,
							Site = tunnel.Name
						};
						if (iOVariableConfig.CollectMode == CollectMode.Proactive)
						{
							siotTagDeviceConfig.Variables.Add(item);
						}
						else if (iOVariableConfig.CollectMode == CollectMode.Reactive)
						{
							reactiveCfgs.Add(item);
						}
						else if (iOVariableConfig.CollectMode == CollectMode.OnDemand)
						{
							onDemandCfgs.Add(item);
						}
					}
				}
			}
		}
		SiotCodeResult siotCodeResult = await _siotAPI.WriteTagConfigAsync(list);
		if (siotCodeResult != SiotCodeResult.Succeed)
		{
			return siotCodeResult;
		}
		SiotCodeResult siotCodeResult2 = await _siotAPI.WriteInnerTagConfigAsync(innerCfgs.Values.ToList());
		if (siotCodeResult2 != SiotCodeResult.Succeed)
		{
			return siotCodeResult2;
		}
		SiotCodeResult siotCodeResult3 = await _siotAPI.WriteDynamicTagConfigAsync(reactiveCfgs.Concat(onDemandCfgs).ToList());
		if (siotCodeResult3 != SiotCodeResult.Succeed)
		{
			return siotCodeResult3;
		}
		DynamicVariables = reactiveCfgs;
		return SiotCodeResult.Succeed;
	}

	private static long GetTimeStamp(in DateTime time)
	{
		return (long)(time - zeroTime).TotalMilliseconds;
	}

	public static Guid TunnelIdToSiotGuid(int value)
	{
		byte[] array = new byte[16];
		BitConverter.GetBytes(value).CopyTo(array, 0);
		return new Guid(array);
	}

	private static int GetDecimalPlaces(double value)
	{
		string text = value.ToString(CultureInfo.CurrentCulture);
		string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
		int num = text.IndexOf(numberDecimalSeparator, StringComparison.Ordinal);
		if (num == -1)
		{
			return 0;
		}
		return text.Length - num - numberDecimalSeparator.Length;
	}
}
