using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarMappingTagExcelDto : VarTagExcelDto
{
	[ExcelColumn(Name = "连接外部", Width = 15.0)]
	public string? MappingVariable { get; set; }

	[ExcelColumn(Name = "读写访问", Width = 10.0)]
	public string? ReadWriteMode { get; set; }

	public VarMappingTagExcelDto()
	{
	}

	public VarMappingTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (tunnel.Type != VariableType.Mapping || tag.Type != VariableType.Mapping)
		{
			throw new NotSupportedException();
		}
		MappingVariableConfig mappingVariableConfig = tag.Config.Value.Deserialize<MappingVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		MappingVariable = mappingVariableConfig.MappingVariable;
		ReadWriteMode = ReadWriteModeConvertor.ToString(mappingVariableConfig.ReadWriteMode);
	}

	public VarTag ToEntity(VarTunnel tunnel, VarGroup? group, IEnumerable<VarTag> tags)
	{
		VarTag varTag = base.ToEntity(tunnel, group);
		MappingVariableConfig mappingVariableConfig = new MappingVariableConfig();
		if (!string.IsNullOrWhiteSpace(MappingVariable))
		{
			if (Name == MappingVariable)
			{
				throw new ArgumentException("连接外部<" + MappingVariable + ">不能关联自身");
			}
			VarTag varTag2 = tags.FirstOrDefault((VarTag x) => x.Name == MappingVariable);
			if (varTag2 == null)
			{
				throw new ArgumentException("连接外部<" + MappingVariable + ">不存在");
			}
			if (varTag2.Type != VariableType.IO)
			{
				throw new ArgumentException("连接外部<" + MappingVariable + ">仅支持外部通道变量");
			}
			if (varTag2.DataType != varTag.DataType)
			{
				throw new ArgumentException($"数据类型<{VariableDataTypeConverter.ToTypeString(varTag.DataType)}>和连接I/O<{MappingVariable}>的数据类型<{VariableDataTypeConverter.ToTypeString(varTag2.DataType)}> 不一致");
			}
			mappingVariableConfig.MappingVariable = MappingVariable;
		}
		if (!string.IsNullOrWhiteSpace(ReadWriteMode))
		{
			ReadWriteMode? readWriteMode = ReadWriteModeConvertor.FromString(ReadWriteMode);
			if (!readWriteMode.HasValue)
			{
				throw new ArgumentException("读写访问<" + ReadWriteMode + ">错误");
			}
			mappingVariableConfig.ReadWriteMode = readWriteMode.Value;
		}
		else
		{
			mappingVariableConfig.ReadWriteMode = CMS.Framework.Variable.VariableConfig.ReadWriteMode.ReadWrite;
		}
		varTag.Type = VariableType.Mapping;
		varTag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(mappingVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTag;
	}
}
