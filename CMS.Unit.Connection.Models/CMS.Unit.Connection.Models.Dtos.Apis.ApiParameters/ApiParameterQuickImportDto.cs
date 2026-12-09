using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// JSON/XML格式的参数的快速导入，只用于Body参数
/// </summary>
public class ApiParameterQuickImportDto
{
	/// <summary>
	/// 所属API配置ID
	/// </summary>
	[Required]
	public Guid ApiId { get; set; }

	/// <summary>
	/// 是否为请求参数
	/// </summary>
	public bool Request { get; set; }

	/// <summary>
	/// JSON内容
	/// </summary>
	[Required]
	public string Content { get; set; }

	/// <summary>
	/// 是否覆盖已有参数
	/// </summary>
	public bool Override { get; set; }
}
