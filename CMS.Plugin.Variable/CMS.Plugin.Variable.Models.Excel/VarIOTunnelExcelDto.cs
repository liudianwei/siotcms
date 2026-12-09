using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarIOTunnelExcelDto : VarTunnelExcelDto
{
	private JsonSerializerOptions _optionsParameters = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	[ExcelColumn(Name = "驱动名称", Width = 15.0)]
	public string? Protocol { get; set; }

	[ExcelColumn(Name = "驱动厂家", Width = 15.0)]
	public string? Suppiler { get; set; }

	[ExcelColumn(Name = "驱动型号", Width = 15.0)]
	public string? Model { get; set; }

	[ExcelColumn(Name = "驱动配置", Width = 100.0)]
	public string? Parameters { get; set; }

	public VarIOTunnelExcelDto()
	{
	}

	public VarIOTunnelExcelDto(VarTunnel tunnel)
		: base(tunnel)
	{
		if (tunnel.Type != VariableType.IO)
		{
			throw new NotSupportedException();
		}
		IOTunnelConfig iOTunnelConfig = tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		Protocol = iOTunnelConfig.Protocol;
		Suppiler = iOTunnelConfig.Suppiler;
		Model = iOTunnelConfig.Model;
		Parameters = JsonSerializer.Serialize(iOTunnelConfig.Parameters, _optionsParameters);
	}

	public VarTunnel ToEntity(ProtocolCache protocolCache, IEnumerable<VarTunnel> existTunnels)
	{
		VarTunnel varTunnel = base.ToEntity();
		if (varTunnel.Type != VariableType.IO)
		{
			throw new NotSupportedException();
		}
		IOTunnelConfig iOTunnelConfig = new IOTunnelConfig();
		if (string.IsNullOrWhiteSpace(Protocol))
		{
			throw new ArgumentException("驱动名称不能为空");
		}
		ProtocolInfo protocolInfo = protocolCache.Protocols.FirstOrDefault((ProtocolInfo x) => x.Key == Protocol);
		if (protocolInfo == null)
		{
			throw new ArgumentException("驱动名称<" + Protocol + ">不支持");
		}
		iOTunnelConfig.Protocol = Protocol;
		if (string.IsNullOrWhiteSpace(Suppiler))
		{
			throw new ArgumentException("驱动厂家不能为空");
		}
		ProtocolSuppiler? protocolSuppiler = protocolInfo.Suppilers.FirstOrDefault((ProtocolSuppiler x) => x.Key == Suppiler) ?? throw new ArgumentException("驱动厂家<" + Suppiler + ">不支持");
		iOTunnelConfig.Suppiler = Suppiler;
		if (string.IsNullOrWhiteSpace(Model))
		{
			throw new ArgumentException("驱动型号不能为空");
		}
		if (protocolSuppiler.Models.FirstOrDefault((ProtocolSuppilerModel x) => x.Key == Model) == null)
		{
			throw new ArgumentException("驱动型号<" + Model + ">不支持");
		}
		iOTunnelConfig.Model = Model;
		Dictionary<string, string> usedPort = new Dictionary<string, string>();
		if (protocolCache.GetProtocolType(iOTunnelConfig.Protocol) == "COM")
		{
			existTunnels.Where((VarTunnel x) => !x.ParentId.HasValue && x.Type == VariableType.IO && x.Name != Name).ToList().ForEach((VarTunnel tunnel) =>
			{
				IOTunnelConfig iOTunnelConfig2 = tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (iOTunnelConfig2 == null)
				{
					throw new ArgumentException("Config");
				}
				if (protocolCache.GetProtocolType(iOTunnelConfig2.Protocol) == "COM")
				{
					string key = iOTunnelConfig2.Parameters["Port"];
					if (!usedPort.ContainsKey(key))
					{
						usedPort[key] = tunnel.Name;
					}
				}
			});
		}
		if (string.IsNullOrWhiteSpace(Parameters))
		{
			throw new ArgumentException("驱动配置不能为空");
		}
		iOTunnelConfig.Parameters = JsonSerializer.Deserialize<Dictionary<string, string>>(Parameters);
		foreach (ProtocolArgument item in protocolInfo.Arguments.Concat(protocolInfo.AdvancedArguments.SelectMany((ProtocolAdvancedArgument x) => x.ModuleArguments)))
		{
			if (!iOTunnelConfig.Parameters.ContainsKey(item.Key))
			{
				if (item.Type == "select")
				{
					iOTunnelConfig.Parameters[item.Key] = item.SelectValue ?? ((item.SelectValues != null && item.SelectValues.Length != 0) ? item.SelectValues[0] : string.Empty);
				}
				else if (item.Type == "value")
				{
					iOTunnelConfig.Parameters[item.Key] = item.ValueRule?.Default ?? string.Empty;
				}
				else
				{
					iOTunnelConfig.Parameters[item.Key] = string.Empty;
				}
			}
			string text = iOTunnelConfig.Parameters[item.Key];
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new ArgumentException("驱动配置中" + item.Key + "的值不能为空");
			}
			if (item.Type == "value" && item.ValueRule != null && !string.IsNullOrWhiteSpace(item.ValueRule.RegexRule) && !Regex.IsMatch(text, item.ValueRule.RegexRule))
			{
				throw new ArgumentException($"驱动配置中{item.Key}的值<{text}>不正确");
			}
			if (item.Type == "select" && item.SelectValues != null && !Enumerable.Contains(item.SelectValues, text))
			{
				throw new ArgumentException($"驱动配置中{item.Key}的值<{text}>不正确");
			}
			if (protocolCache.GetProtocolType(iOTunnelConfig.Protocol) == "COM" && item.Key == "Port" && usedPort.ContainsKey(text))
			{
				throw new ArgumentException($"驱动配置中{item.Name}的值<{text}>已被通道<{usedPort[text]}>使用");
			}
		}
		varTunnel.TypeTag = protocolCache.GetProtocolType(iOTunnelConfig.Protocol);
		varTunnel.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(iOTunnelConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTunnel;
	}
}
