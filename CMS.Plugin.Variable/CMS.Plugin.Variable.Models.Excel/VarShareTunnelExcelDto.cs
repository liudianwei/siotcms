using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarShareTunnelExcelDto : VarTunnelExcelDto
{
	[ExcelColumn(Name = "服务器地址", Width = 15.0)]
	public string? Server { get; set; }

	[ExcelColumn(Name = "端口", Width = 15.0)]
	public string? Port { get; set; }

	public VarShareTunnelExcelDto()
	{
	}

	public VarShareTunnelExcelDto(VarTunnel tunnel)
		: base(tunnel)
	{
		if (tunnel.Type != VariableType.Share)
		{
			throw new NotSupportedException();
		}
		ShareTunnelConfig shareTunnelConfig = tunnel.Config.Value.Deserialize<ShareTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		Server = shareTunnelConfig.Server;
		Port = shareTunnelConfig.Port;
	}

	public new VarTunnel ToEntity()
	{
		VarTunnel varTunnel = base.ToEntity();
		if (varTunnel.Type != VariableType.Share)
		{
			throw new NotSupportedException();
		}
		ShareTunnelConfig shareTunnelConfig = new ShareTunnelConfig();
		if (string.IsNullOrWhiteSpace(Server))
		{
			throw new ArgumentException("服务器地址不能为空");
		}
		shareTunnelConfig.Server = Server;
		if (string.IsNullOrWhiteSpace(Port))
		{
			throw new ArgumentException("端口不能为空");
		}
		if (!int.TryParse(Port, out var result) || result < 0 || result > 65535)
		{
			throw new ArgumentException("端口范围0-65535");
		}
		shareTunnelConfig.Port = Port;
		varTunnel.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(shareTunnelConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTunnel;
	}
}
