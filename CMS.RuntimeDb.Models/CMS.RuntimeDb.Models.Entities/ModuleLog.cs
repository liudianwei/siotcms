using System.ComponentModel.DataAnnotations;
using CMS.RuntimeDb.Models.Entities.Base;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 模块日志
/// </summary>
public sealed class ModuleLog : LogBase
{
	/// <summary>
	/// 模块名的key
	/// </summary>
	[StringLength(255)]
	public string ModuleKey { get; set; }

	/// <summary>
	/// 操作对象
	/// </summary>
	public string Target { get; set; }

	/// <summary>
	/// 可变参数
	/// </summary>
	[StringLength(65535)]
	public string DynamicParams { get; set; }
}
