using System;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal abstract class VarIOTagExcelDto : VarTagExcelDto
{
	[ExcelColumn(Name = "变量地址", Width = 15.0)]
	public string? Address { get; set; }

	[ExcelColumn(Name = "读写访问", Width = 10.0)]
	public string? ReadWriteMode { get; set; }

	[ExcelColumn(Name = "采集间隔", Width = 10.0)]
	public string? Interval { get; set; }

	[ExcelColumn(Name = "采集模式", Width = 10.0)]
	public string? CollectMode { get; set; }

	[ExcelColumn(Name = "字符长度", Width = 10.0)]
	public string? StringLength { get; set; }

	[ExcelColumn(Name = "缩放比", Width = 10.0)]
	public string? Zoom { get; set; }

	[ExcelColumn(Name = "小数位数", Width = 10.0)]
	public string? Digit { get; set; }

	[ExcelColumn(Name = "读写规则", Width = 10.0)]
	public string? ReadWriteRule { get; set; }

	public VarIOTagExcelDto()
	{
	}

	public VarIOTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (tunnel.Type != VariableType.IO || tag.Type != VariableType.IO)
		{
			throw new NotSupportedException();
		}
		IOVariableConfig iOVariableConfig = tag.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		Address = iOVariableConfig.Address;
		ReadWriteMode = ReadWriteModeConvertor.ToString(iOVariableConfig.ReadWriteMode);
		Interval = iOVariableConfig.Interval.ToString();
		CollectMode = CollectModeConvertor.ToString(iOVariableConfig.CollectMode);
		StringLength = iOVariableConfig.StringLength?.ToString();
		Zoom = iOVariableConfig.Zoom?.ToString();
		Digit = iOVariableConfig.Digit?.ToString();
		ReadWriteRule = ReadWriteRuleConvertor.ToString(iOVariableConfig.ReadWriteRule);
	}

	public VarTag ToEntity(VarTunnel tunnel, VarGroup? group, ProtocolInfo protocol, int[] intervals)
	{
		VarTag varTag = base.ToEntity(tunnel, group);
		IOVariableConfig iOVariableConfig = new IOVariableConfig();
		if (string.IsNullOrWhiteSpace(Address))
		{
			throw new ArgumentException("变量地址不能为空");
		}
		if (!string.IsNullOrWhiteSpace(protocol.AddressRule) && !Regex.IsMatch(Address, protocol.AddressRule))
		{
			throw new ArgumentException("变量地址<" + Address + ">错误");
		}
		iOVariableConfig.Address = Address;
		if (!string.IsNullOrWhiteSpace(ReadWriteMode))
		{
			ReadWriteMode? readWriteMode = ReadWriteModeConvertor.FromString(ReadWriteMode);
			if (!readWriteMode.HasValue)
			{
				throw new ArgumentException("读写访问<" + ReadWriteMode + ">错误");
			}
			iOVariableConfig.ReadWriteMode = readWriteMode.Value;
		}
		else
		{
			iOVariableConfig.ReadWriteMode = CMS.Framework.Variable.VariableConfig.ReadWriteMode.ReadWrite;
		}
		if (!string.IsNullOrWhiteSpace(Interval))
		{
			if (!int.TryParse(Interval, out var result))
			{
				throw new ArgumentException("采集间隔<" + Interval + ">错误");
			}
			if (!Enumerable.Contains(intervals, result))
			{
				throw new ArgumentException("采集间隔<" + Interval + ">未在采集间隔管理提前维护");
			}
			iOVariableConfig.Interval = result;
		}
		else
		{
			iOVariableConfig.Interval = 100;
		}
		if (!string.IsNullOrWhiteSpace(CollectMode))
		{
			CollectMode? collectMode = CollectModeConvertor.FromString(CollectMode);
			if (!collectMode.HasValue)
			{
				throw new ArgumentException("采集模式<" + CollectMode + ">错误");
			}
			iOVariableConfig.CollectMode = collectMode.Value;
		}
		else
		{
			iOVariableConfig.CollectMode = CMS.Framework.Variable.VariableConfig.CollectMode.Proactive;
		}
		if (VariableDataType.StringTypes.HasFlag(varTag.DataType))
		{
			if (string.IsNullOrWhiteSpace(StringLength))
			{
				throw new ArgumentException("字符长度不能为空");
			}
			if (!int.TryParse(StringLength, out var result2))
			{
				throw new ArgumentException("字符长度<" + StringLength + ">错误");
			}
			if (result2 < 1 || result2 > 255)
			{
				throw new ArgumentException("字符长度<" + StringLength + ">超出范围1-255");
			}
			iOVariableConfig.StringLength = result2;
		}
		if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(varTag.DataType))
		{
			if (!string.IsNullOrWhiteSpace(Zoom))
			{
				if (!double.TryParse(Zoom, out var result3) || result3 <= 0.0)
				{
					throw new ArgumentException("缩放比<" + Zoom + ">错误");
				}
				iOVariableConfig.Zoom = result3;
			}
			else
			{
				iOVariableConfig.Zoom = 1.0;
			}
			if (!string.IsNullOrWhiteSpace(Digit))
			{
				if (!int.TryParse(Digit, out var result4) || result4 < 0)
				{
					throw new ArgumentException("小数位数<" + Digit + ">错误");
				}
				iOVariableConfig.Digit = result4;
			}
			if (!string.IsNullOrWhiteSpace(ReadWriteRule))
			{
				ReadWriteRule? readWriteRule = ReadWriteRuleConvertor.FromString(ReadWriteRule);
				if (!readWriteRule.HasValue)
				{
					throw new ArgumentException("读写规则<" + ReadWriteRule + ">错误");
				}
				iOVariableConfig.ReadWriteRule = readWriteRule.Value;
			}
			else
			{
				iOVariableConfig.ReadWriteRule = CMS.Framework.Variable.VariableConfig.ReadWriteRule.RoundDown;
			}
		}
		varTag.Type = VariableType.IO;
		varTag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(iOVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTag;
	}
}
