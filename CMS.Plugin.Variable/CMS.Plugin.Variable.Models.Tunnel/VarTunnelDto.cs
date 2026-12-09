using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tunnel;

/// <summary>
/// 通道
/// </summary>
public class VarTunnelDto
{
	/// <summary>
	/// 父通道Id
	/// </summary>
	public int? ParentId { get; set; }

	/// <summary>
	/// 通道名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 通道描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 通道类型
	/// </summary>
	public VariableType Type { get; set; }

	/// <summary>
	/// 通道配置
	/// </summary>
	public JsonElement? Config { get; set; }

	/// <summary>
	/// 获取通道类型标记
	/// </summary>
	/// <param name="protocolCache"></param>
	/// <returns></returns>
	public string? GetTypeTag(ProtocolCache protocolCache)
	{
		if (!Config.HasValue)
		{
			return null;
		}
		if (Type == VariableType.IO)
		{
			if (!ParentId.HasValue)
			{
				IOTunnelConfig iOTunnelConfig = Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (iOTunnelConfig != null)
				{
					return protocolCache.GetProtocolType(iOTunnelConfig.Protocol);
				}
				return null;
			}
			return "SUB";
		}
		return null;
	}

	/// <summary>
	/// 校验DTO
	/// </summary>
	public virtual CheckResult Check(int? id, ProtocolCache protocolCache, IEnumerable<VarTunnel> existTunnels)
	{
		string text = (ParentId.HasValue ? "子通道" : "通道");
		if (string.IsNullOrWhiteSpace(Name))
		{
			return CheckResult.Fail(text + "名称不能为空");
		}
		if (existTunnels.Any((VarTunnel p) => p.Name.Trim() == Name.Trim() && (!id.HasValue || p.Id != id) && (!ParentId.HasValue || p.ParentId == ParentId)))
		{
			return CheckResult.Fail(text + "名称不能重复");
		}
		if (!Regex.IsMatch(Name, "^(?:[一-龥]|[a-zA-Z_])[a-zA-Z0-9_一-龥]*$"))
		{
			return CheckResult.Fail(text + "名称格式错误，请输入中文、字母、数字、下划线中的一种或多种，且不能以数字开头");
		}
		try
		{
			switch (Type)
			{
			case VariableType.IO:
			{
				if (!ParentId.HasValue)
				{
					if (!Config.HasValue)
					{
						throw new ArgumentNullException("Config");
					}
					IOTunnelConfig ioConfig = Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
					if (ioConfig == null)
					{
						throw new ArgumentException("Config");
					}
					if (string.IsNullOrWhiteSpace(ioConfig.Protocol))
					{
						throw new ArgumentException("驱动名称不能为空");
					}
					ProtocolInfo protocolInfo = protocolCache.Protocols.FirstOrDefault((ProtocolInfo x) => x.Key == ioConfig.Protocol);
					if (protocolInfo == null)
					{
						throw new ArgumentException("驱动名称<" + ioConfig.Protocol + ">不支持");
					}
					if (string.IsNullOrWhiteSpace(ioConfig.Suppiler))
					{
						throw new ArgumentException("驱动厂家不能为空");
					}
					ProtocolSuppiler? protocolSuppiler = protocolInfo.Suppilers.FirstOrDefault((ProtocolSuppiler x) => x.Key == ioConfig.Suppiler) ?? throw new ArgumentException("驱动厂家<" + ioConfig.Suppiler + ">不支持");
					if (string.IsNullOrWhiteSpace(ioConfig.Model))
					{
						throw new ArgumentException("驱动型号不能为空");
					}
					if (protocolSuppiler.Models.FirstOrDefault((ProtocolSuppilerModel x) => x.Key == ioConfig.Model) == null)
					{
						throw new ArgumentException("驱动型号<" + ioConfig.Model + ">不支持");
					}
					Dictionary<string, string> usedPort = new Dictionary<string, string>();
					if (protocolCache.GetProtocolType(ioConfig.Protocol) == "COM")
					{
						existTunnels.Where((VarTunnel x) => !x.ParentId.HasValue && x.Type == VariableType.IO && (!id.HasValue || x.Id != id)).ToList().ForEach((VarTunnel tunnel) =>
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
					foreach (ProtocolArgument item in protocolInfo.Arguments.Concat(protocolInfo.AdvancedArguments.SelectMany((ProtocolAdvancedArgument x) => x.ModuleArguments)))
					{
						if (!ioConfig.Parameters.ContainsKey(item.Key))
						{
							throw new ArgumentException("驱动配置中缺少" + item.Name);
						}
						string text2 = ioConfig.Parameters[item.Key];
						if (string.IsNullOrWhiteSpace(text2))
						{
							throw new ArgumentException("驱动配置中" + item.Name + "不能为空");
						}
						if (item.Type == "value" && item.ValueRule != null && !string.IsNullOrWhiteSpace(item.ValueRule.RegexRule) && !Regex.IsMatch(text2, item.ValueRule.RegexRule))
						{
							throw new ArgumentException($"驱动配置中{item.Name}<{text2}>不正确");
						}
						if (item.Type == "select" && item.SelectValues != null && !Enumerable.Contains(item.SelectValues, text2))
						{
							throw new ArgumentException($"驱动配置中{item.Name}<{text2}>不正确");
						}
						if (protocolCache.GetProtocolType(ioConfig.Protocol) == "COM" && item.Key == "Port" && usedPort.ContainsKey(text2))
						{
							throw new ArgumentException($"驱动配置中{item.Name}<{text2}>已被通道<{usedPort[text2]}>使用");
						}
					}
					break;
				}
				VarTunnel parentTunnel = existTunnels.FirstOrDefault((VarTunnel x) => x.Id == ParentId.Value);
				if (parentTunnel == null)
				{
					throw new ArgumentException("父通道不存在");
				}
				if (Type != VariableType.IO || parentTunnel.Type != VariableType.IO)
				{
					throw new ArgumentException("非外部通道不允许设置子通道");
				}
				IOTunnelConfig iOTunnelConfig = parentTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (iOTunnelConfig == null)
				{
					throw new ArgumentException("父通道配置异常");
				}
				switch (protocolCache.GetProtocolType(iOTunnelConfig.Protocol))
				{
				case "TCP":
					throw new ArgumentException("TCP通道不允许设置子通道");
				case "COM":
				{
					IOSubComTunnelConfig iOSubComTunnelConfig = Config.Value.Deserialize<IOSubComTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
					ProtocolInfo protocol2 = protocolCache.GetProtocol(iOTunnelConfig.Protocol);
					if (iOSubComTunnelConfig == null)
					{
						throw new ArgumentException("Config");
					}
					if (string.IsNullOrEmpty(iOSubComTunnelConfig.Address))
					{
						throw new ArgumentException("Addr站号不能为空");
					}
					if (!int.TryParse(iOSubComTunnelConfig.Address, out var _))
					{
						throw new ArgumentException("Addr站号<" + iOSubComTunnelConfig.Address + ">错误");
					}
					if (!Regex.IsMatch(iOSubComTunnelConfig.Address, protocol2.SiteArguments?.Rule ?? string.Empty))
					{
						throw new ArgumentException("Addr站号<" + iOSubComTunnelConfig.Address + ">超出范围，" + (protocol2.SiteArguments?.RuleErrorMsg ?? "站号规则为空"));
					}
					foreach (VarTunnel item2 in existTunnels.Where((VarTunnel x) => x.ParentId == parentTunnel.Id))
					{
						IOSubComTunnelConfig iOSubComTunnelConfig2 = item2.Config.Value.Deserialize<IOSubComTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
						if (iOSubComTunnelConfig2 != null && iOSubComTunnelConfig2.Address.Trim() == iOSubComTunnelConfig.Address.Trim() && (!id.HasValue || item2.Id != id))
						{
							throw new ArgumentException($"Addr站号<{iOSubComTunnelConfig.Address}>已被站点<{item2.Name}>使用");
						}
					}
					break;
				}
				case "CNC":
				{
					IOSubCncTunnelConfig iOSubCncTunnelConfig = Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
					ProtocolInfo protocol = protocolCache.GetProtocol(iOTunnelConfig.Protocol);
					if (iOSubCncTunnelConfig == null)
					{
						throw new ArgumentException("Config");
					}
					if (string.IsNullOrEmpty(iOSubCncTunnelConfig.CncType))
					{
						throw new ArgumentException("子通道类型不能为空");
					}
					if (!Enumerable.Contains(protocol.CncChannel, iOSubCncTunnelConfig.CncType))
					{
						throw new ArgumentException("子通道类型<" + iOSubCncTunnelConfig.CncType + ">错误");
					}
					foreach (VarTunnel item3 in existTunnels.Where((VarTunnel x) => x.ParentId == parentTunnel.Id))
					{
						IOSubCncTunnelConfig iOSubCncTunnelConfig2 = item3.Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
						if (iOSubCncTunnelConfig2 != null && iOSubCncTunnelConfig2.CncType == iOSubCncTunnelConfig.CncType && (!id.HasValue || item3.Id != id))
						{
							throw new ArgumentException("同一类型子通道仅允许创建一个");
						}
					}
					break;
				}
				}
				break;
			}
			case VariableType.Share:
			{
				if (!Config.HasValue)
				{
					throw new ArgumentNullException("Config");
				}
				ShareTunnelConfig? shareTunnelConfig = Config.Value.Deserialize<ShareTunnelConfig>(VariableConsts.VariableConfigSerializerOptions) ?? throw new ArgumentException("Config");
				if (string.IsNullOrWhiteSpace(shareTunnelConfig.Server))
				{
					throw new ArgumentException("服务器地址不能为空");
				}
				if (string.IsNullOrWhiteSpace(shareTunnelConfig.Port))
				{
					throw new ArgumentException("端口不能为空");
				}
				if (!int.TryParse(shareTunnelConfig.Port, out var result) || result < 0 || result > 65535)
				{
					throw new ArgumentException("端口范围0-65535");
				}
				break;
			}
			}
		}
		catch (ArgumentException ex)
		{
			return CheckResult.Fail(text + "配置错误：" + ex.Message);
		}
		catch (Exception)
		{
			return CheckResult.Fail(text + "配置错误");
		}
		return CheckResult.Success();
	}
}
