using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 导出请求
/// </summary>
public class VarExportRequestDto
{
	/// <summary>
	/// 导出模式，0 整体，1 通道，2 组
	/// </summary>
	[FromQuery(Name = "mode")]
	public VarExportImportMode Mode { get; set; }

	/// <summary>
	/// 目标通道id，mode为0时不传，为1和2时传通道id
	/// </summary>
	[FromQuery(Name = "targetTunnelId")]
	public int? TargetTunnelId { get; set; }

	/// <summary>
	/// 目标组id， mode为0和1时不传，为2时导出未分组不传，有分组传组id
	/// </summary>
	[FromQuery(Name = "targetGroupId")]
	public int? TargetGroupId { get; set; }
}
