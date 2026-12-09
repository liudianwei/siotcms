using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Extensions.Variable;
using CMS.Framework.Variable;
using CMS.SiotSdk.OpcUaServer;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Unit.Connection.Services.OpcUa;

public class OpcUaService : IOpcUaService, IVariableChannelListener
{
	private IServiceScope? _currentScope;

	private OpcUaProvider? _opcUaProvider;

	private IDisposable? _variableChannel;

	private IDictionary<string, VariableCacheItem> _variableCache = new Dictionary<string, VariableCacheItem>();

	private readonly ILogger<OpcUaService> _logger;

	private readonly IConfiguration _configuration;

	private readonly IVariableDataCache _variableDataCache;

	private readonly VariableService _variableService;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	public OpcUaService(ILogger<OpcUaService> logger, IConfiguration configuration, IVariableDataCache variableDataCache, VariableService variableService, IServiceScopeFactory serviceScopeFactory)
	{
		_logger = logger;
		_configuration = configuration;
		_variableDataCache = variableDataCache;
		_variableService = variableService;
		_serviceScopeFactory = serviceScopeFactory;
	}

	public async Task StartServerAsync()
	{
		_currentScope = _serviceScopeFactory.CreateScope();
		ConnectionItem connectionItem = await _currentScope.ServiceProvider.GetRequiredService<IConnectionItemRepository>().AsQueryable().FirstOrDefaultAsync((ConnectionItem a) => (int)a.ConnectionType == 6)
			.ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			_logger.LogWarning("未找到OpcUa连接配置");
			return;
		}
		if (connectionItem.Status != StatusType.Active)
		{
			_logger.LogInformation("OpcUa连接配置未激活");
			return;
		}
		string initInfo = GetInitInfo();
		string configJson = GenerateConfigJson(connectionItem);
		string variableList = await GenerateVariablesJson(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		ILogger<OpcUaProvider> requiredService = _currentScope.ServiceProvider.GetRequiredService<ILogger<OpcUaProvider>>();
		_opcUaProvider = new OpcUaProvider(requiredService);
		_opcUaProvider.Start(initInfo, configJson, variableList, MessageCallback);
		HashSet<string> hashSet = _variableCache.Values.Select((VariableCacheItem a) => a.Name).ToHashSet();
		OpcUaService opcUaService = this;
		IVariableDataCache variableDataCache = _variableDataCache;
		OpcUaService channelListener = this;
		IReadOnlySet<string> variableFilter = hashSet;
		opcUaService._variableChannel = variableDataCache.CreateChannel("OPCUA", channelListener, null, waitListener: true, null, continueCaptureContext: false, variableFilter);
		try
		{
			string initialVariableValues = GetInitialVariableValues();
			_opcUaProvider.UpdateVariables(initialVariableValues);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "初始化OPCUA变量值失败");
		}
	}

	public void StopServer()
	{
		if (_opcUaProvider != null && !_opcUaProvider.IsDisposed)
		{
			_variableCache.Clear();
			_variableChannel?.Dispose();
			_opcUaProvider.Dispose();
			_currentScope?.Dispose();
		}
	}

	public Task RunAsync(TagChangedEventArgs args, CancellationToken token)
	{
		if (args.Changeds.Count == 0)
		{
			return Task.CompletedTask;
		}
		VariableDatas variableDatas = new VariableDatas();
		foreach (TagValueChanged change in args.Changeds)
		{
			KeyValuePair<string, VariableCacheItem> keyValuePair = _variableCache.FirstOrDefault((KeyValuePair<string, VariableCacheItem> a) => a.Value.Name == change.Name);
			if (keyValuePair.Equals(default(KeyValuePair<string, VariableCacheItem>)))
			{
				_logger.LogWarning("OPCUA Server上报了不存在的变量{0}", change.Name);
			}
			else
			{
				object obj = change.New?.Value;
				string value = obj?.ToString();
				variableDatas.TagDatas[keyValuePair.Key] = VarValueConverter.ToSiotValue(value, obj, keyValuePair.Value.DataType);
			}
		}
		if (variableDatas.TagDatas.Count > 0)
		{
			string data = JsonConvert.SerializeObject(variableDatas);
			_opcUaProvider?.UpdateVariables(data);
		}
		return Task.CompletedTask;
	}

	private void MessageCallback(string message)
	{
		VariableDatas variableDatas = JsonConvert.DeserializeObject<VariableDatas>(message);
		if (variableDatas.TagDatas.Count == 0)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, string> tagData in variableDatas.TagDatas)
		{
			if (!_variableCache.TryGetValue(tagData.Key, out VariableCacheItem value))
			{
				_logger.LogWarning("OPCUA Server上报了不存在的变量{0}", tagData.Key);
			}
			else
			{
				dictionary[value.Name] = VarValueConverter.ToValue(tagData.Value, value.DataType);
			}
		}
		if (dictionary.Count != 0)
		{
			ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> result = _variableService.WriteValueAsync(dictionary).GetAwaiter().GetResult();
			if (result != null && result.Code == ReadWriteCodeResult.Success)
			{
				_logger.LogInformation("OPCUA Server上报的变量值写入成功");
				return;
			}
			_logger.LogWarning("OPCUA Server上报的变量值写入失败，错误码：{0}", result?.Code);
		}
	}

	private static string GenerateConfigJson(ConnectionItem connectionItem)
	{
		OpcUaConfigDto opcUaConfigDto = JsonConvert.DeserializeObject<OpcUaConfigDto>(connectionItem.ConfigParams);
		return JsonConvert.SerializeObject(new OpcUaSdkConfig
		{
			Port = (connectionItem.Port ?? 6900),
			None = opcUaConfigDto.None,
			Basic128Rsa15 = opcUaConfigDto.Basic128Rsa15,
			Basic128Rsa15Mode = opcUaConfigDto.Basic128Rsa15Mode.ToString(),
			Basic256 = opcUaConfigDto.Basic256,
			Basic256Mode = opcUaConfigDto.Basic256Mode.ToString(),
			Basic256Sha256 = opcUaConfigDto.Basic256Sha256,
			Basic256Sha256Mode = opcUaConfigDto.Basic256Sha256Mode.ToString(),
			AnonymousIsEnable = opcUaConfigDto.AnonymousIsEnable,
			Users = 
			{
				new OpcUaUser
				{
					UserName = connectionItem.UserName,
					Password = connectionItem.Password
				}
			}
		});
	}

	private async Task<string> GenerateVariablesJson(ConnectionItem connectionItem)
	{
		IVariableQueryService requiredService = _currentScope.ServiceProvider.GetRequiredService<IVariableQueryService>();
		IConnectionService connectionService = _currentScope.ServiceProvider.GetRequiredService<IConnectionService>();
		VarTag[] variables = await requiredService.FindTagListAsync().ConfigureAwait(continueOnCapturedContext: false);
		OpcUaNodeTree opcUaNodeTree = await connectionService.GetOpcUaNodeTreeAsync(connectionItem.Id).ConfigureAwait(continueOnCapturedContext: false);
		List<OpcUaSdkVariable> list = new List<OpcUaSdkVariable>();
		foreach (OpcUaTreeItem item in opcUaNodeTree.Items)
		{
			CreateSdkVariables(list, variables, new List<OpcUaTreeItem> { item }, opcUaNodeTree.CheckedIds);
		}
		foreach (OpcUaSdkVariable item2 in list)
		{
			_variableCache[item2.NodeName + "." + item2.VarName] = ToCacheItem(item2.VarName, variables);
		}
		return JsonConvert.SerializeObject(new OpcUaSdkSyncConfig
		{
			VarList = list
		});
	}

	private VariableCacheItem ToCacheItem(string name, VarTag[] variables)
	{
		VarTag varTag = variables.First((VarTag a) => a.Name == name);
		return new VariableCacheItem
		{
			Id = varTag.Id,
			Name = varTag.Name,
			DataType = varTag.DataType
		};
	}

	private void CreateSdkVariables(List<OpcUaSdkVariable> sdkVariables, VarTag[] allVariables, List<OpcUaTreeItem> itemLines, List<string> checkedIds)
	{
		OpcUaTreeItem opcUaTreeItem = itemLines[itemLines.Count - 1];
		if (checkedIds.Contains(opcUaTreeItem.Id))
		{
			foreach (VarTag tag in GetTags(opcUaTreeItem.Id, allVariables))
			{
				sdkVariables.Add(ToSdkVariable(tag, itemLines));
			}
		}
		foreach (OpcUaTreeItem child in opcUaTreeItem.Children)
		{
			List<OpcUaTreeItem> list = new List<OpcUaTreeItem>(itemLines);
			list.Add(child);
			CreateSdkVariables(sdkVariables, allVariables, list, checkedIds);
		}
	}

	private static OpcUaSdkVariable ToSdkVariable(VarTag variable, List<OpcUaTreeItem> itemLines)
	{
		string nodeName = string.Join('.', itemLines.Select((OpcUaTreeItem a) => a.Name));
		OpcUaSdkVariable opcUaSdkVariable = new OpcUaSdkVariable
		{
			NodeName = nodeName,
			NodeType = NodeType.Struct,
			VarName = variable.Name,
			VarType = VariableDataTypeConverter.ToSdkDataType(variable.DataType)
		};
		if (variable.Config.HasValue && variable.Config.Value.TryGetProperty("stringLength", out var value) && (value.ValueKind == JsonValueKind.Number || value.ValueKind == JsonValueKind.String) && value.TryGetInt32(out var value2))
		{
			opcUaSdkVariable.VarStringLen = value2;
		}
		return opcUaSdkVariable;
	}

	private static List<VarTag> GetTags(string nodeId, IEnumerable<VarTag> allVariables)
	{
		List<VarTag> list = new List<VarTag>();
		string[] array = nodeId.Split('-');
		Enum.TryParse<OpcUaNodeType>(array[0], out var result);
		int id = int.Parse(array[1]);
		switch (result)
		{
		case OpcUaNodeType.Tunnel:
		{
			List<VarTag> collection2 = allVariables.Where((VarTag a) => a.TunnelId == id && !a.GroupId.HasValue).ToList();
			list.AddRange(collection2);
			break;
		}
		case OpcUaNodeType.Group:
		{
			List<VarTag> collection = allVariables.Where((VarTag a) => a.GroupId == id).ToList();
			list.AddRange(collection);
			break;
		}
		}
		return list;
	}

	private string GetInitInfo()
	{
		OpcUaSdkInitInfo opcUaSdkInitInfo = new OpcUaSdkInitInfo
		{
			SdkLogLevel = 4,
			EnablePressLog = false
		};
		if (int.TryParse(_configuration["OpcUaServer:LogLevel"], out var result))
		{
			opcUaSdkInitInfo.SdkLogLevel = result;
		}
		if (bool.TryParse(_configuration["OpcUaServer:EnablePressLog"], out var result2))
		{
			opcUaSdkInitInfo.EnablePressLog = result2;
		}
		return JsonConvert.SerializeObject(opcUaSdkInitInfo);
	}

	private string GetInitialVariableValues()
	{
		VariableDatas variableDatas = new VariableDatas();
		foreach (KeyValuePair<string, VariableCacheItem> item in _variableCache)
		{
			string text = null;
			object valueObject = null;
			IVariableValue entity = _variableDataCache.GetEntity(item.Value.Name);
			if (entity != null && entity.Value != null)
			{
				text = entity.Value?.ToString();
				valueObject = entity.Value;
			}
			try
			{
				variableDatas.TagDatas[item.Key] = VarValueConverter.ToSiotValue(text, valueObject, item.Value.DataType);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "变量{0}的值{1}转换为SIOT值失败", item.Value.Name, text);
			}
		}
		return JsonConvert.SerializeObject(variableDatas);
	}
}
