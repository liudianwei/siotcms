using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarShareTagExcelDto : VarTagExcelDto
{
	[ExcelColumn(Name = "访问变量", Width = 10.0)]
	public string? ShareTag { get; set; }

	public VarShareTagExcelDto()
	{
	}

	public VarShareTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (tunnel.Type != VariableType.Share || tag.Type != VariableType.Share)
		{
			throw new NotSupportedException();
		}
		ShareVariableConfig shareVariableConfig = tag.Config.Value.Deserialize<ShareVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		ShareTag = shareVariableConfig.ShareTag;
	}

	public new VarTag ToEntity(VarTunnel tunnel, VarGroup? group)
	{
		VarTag varTag = base.ToEntity(tunnel, group);
		ShareVariableConfig shareVariableConfig = new ShareVariableConfig();
		if (string.IsNullOrWhiteSpace(ShareTag))
		{
			throw new ArgumentException("访问变量不能为空");
		}
		shareVariableConfig.ShareTag = ShareTag;
		varTag.Type = VariableType.Share;
		varTag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(shareVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTag;
	}
}
