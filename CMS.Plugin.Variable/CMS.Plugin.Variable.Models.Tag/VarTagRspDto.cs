using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tag;

/// <summary>
/// 变量返回DTO
/// </summary>
public class VarTagRspDto
{
	/// <summary>
	/// Id
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 通道Id
	/// </summary>
	public int TunnelId { get; set; }

	/// <summary>
	/// 变量组Id
	/// </summary>
	public int? GroupId { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 变量描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 通道类型
	/// </summary>
	public VariableType TunnelType { get; set; }

	/// <summary>
	/// 通道配置
	/// </summary>
	public JsonElement? Config { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	public int? Type { get; set; }

	/// <summary>
	/// 数据类型定义
	/// </summary>
	public VariableRefTypeContent? TypeContent { get; set; }

	/// <summary>
	/// 历史组Id
	/// </summary>
	public Guid HistoricGroupId { get; set; }

	/// <summary>
	/// 历史组名
	/// </summary>
	public string? HistoricGroupName { get; set; }

	/// <summary>
	/// 历史归档配置
	/// </summary>
	public object? ArchiveSetting { get; set; }

	/// <summary>
	///
	/// </summary>
	public string? HistoricBriefMsg { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateTime { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }

	/// <summary>
	/// 从<see cref="T:CMS.Unit.Variable.Models.Entities.VarTag" />创建
	/// </summary>
	/// <param name="tag"></param>
	/// <param name="historicGroupId"></param>
	/// <param name="historicGroupName"></param>
	/// <param name="archiveSetting"></param>
	/// <param name="historicBriefMsg"></param>
	/// <returns></returns>
	public static VarTagRspDto? CreateFromEntity(VarTag? tag, Guid historicGroupId, string? historicGroupName, object? archiveSetting, string? historicBriefMsg)
	{
		if (tag == null)
		{
			return null;
		}
		return new VarTagRspDto
		{
			Id = tag.Id,
			TunnelId = tag.TunnelId,
			GroupId = tag.GroupId,
			Name = tag.Name,
			Description = tag.Description,
			Type = ((tag.DataType == VariableDataType.Object) ? tag.DataTypeRefId : VariableDataTypeConverter.ToTypeIndex(tag.DataType)),
			TypeContent = tag.DataTypeRefContent,
			Config = tag.Config,
			HistoricGroupId = historicGroupId,
			HistoricGroupName = historicGroupName,
			ArchiveSetting = archiveSetting,
			HistoricBriefMsg = historicBriefMsg,
			CreateTime = tag.CreateTime,
			UpdateTime = tag.UpdateTime,
			Sort = tag.Sort,
			TunnelType = tag.Type
		};
	}
}
