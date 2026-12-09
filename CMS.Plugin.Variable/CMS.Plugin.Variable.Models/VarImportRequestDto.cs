using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 变量导入请求
/// </summary>
public class VarImportRequestDto
{
	/// <summary>
	/// 是否替换导入，是：替换，否：更新
	/// </summary>
	[FromForm(Name = "replace")]
	public bool Replace { get; set; }

	/// <summary>
	/// 导入模式，0 整体，1 通道，2 组
	/// </summary>
	[FromForm(Name = "mode")]
	public VarExportImportMode Mode { get; set; }

	/// <summary>
	/// 目标通道id，mode为0时不传，为1和2时传通道id
	/// </summary>
	[FromForm(Name = "targetTunnelId")]
	public int? TargetTunnelId { get; set; }

	/// <summary>
	/// 目标组id， mode为0和1时不传，为2时导出未分组不传，有分组传组id
	/// </summary>
	[FromForm(Name = "targetGroupId")]
	public int? TargetGroupId { get; set; }

	/// <summary>
	/// 文件
	/// </summary>
	[FromForm(Name = "file")]
	public IFormFile? File { get; set; }
}
