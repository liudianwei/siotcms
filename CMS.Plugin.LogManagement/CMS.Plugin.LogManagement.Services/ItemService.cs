using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Variable;
using CMS.Plugin.LogManagement.Services.Abstractions;
using CMS.Unit.Log.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.LogManagement.Services;

/// <inheritdoc />
public class ItemService : IItemService
{
	private readonly ILanguageRoot _language;

	private readonly IVariableQueryService _variableService;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="language">多语言</param>
	/// <param name="variableService">变量服务</param>
	public ItemService(ILanguageRoot language, IVariableQueryService variableService)
	{
		_language = language;
		_variableService = variableService;
	}

	/// <inheritdoc />
	public async Task<IEnumerable<DeviceItem>> GetDeviceItems()
	{
		List<DeviceItem> list = new List<DeviceItem>();
		Dictionary<string, bool> dic = new Dictionary<string, bool>();
		list.Add(new DeviceItem
		{
			Key = "系统变量",
			Value = _language["SystemVariable", Array.Empty<object>()],
			Type = VariableType.System
		});
		dic["系统变量"] = true;
		VarTunnel[] array = await _variableService.FindTunnelListAsync();
		foreach (VarTunnel varTunnel in array)
		{
			if (!dic.ContainsKey(varTunnel.Name))
			{
				dic[varTunnel.Name] = true;
				list.Add(new DeviceItem
				{
					Key = varTunnel.Name,
					Value = varTunnel.Name,
					Type = varTunnel.Type
				});
			}
		}
		return list;
	}

	/// <inheritdoc />
	public Task<IEnumerable<KeyValuePair<string, string>>> GetModuleItems()
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		list.Add(new KeyValuePair<string, string>("Unlimited", _language["Unlimited", Array.Empty<object>()]));
		foreach (string logModuleKey in LogModuleKey.LogModuleKeyList)
		{
			list.Add(new KeyValuePair<string, string>(logModuleKey, _language[logModuleKey, Array.Empty<object>()] ?? logModuleKey));
		}
		return Task.FromResult((IEnumerable<KeyValuePair<string, string>>)list);
	}
}
