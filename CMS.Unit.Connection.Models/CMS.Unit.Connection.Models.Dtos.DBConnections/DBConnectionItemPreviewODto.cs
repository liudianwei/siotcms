using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 数据库连接项目预览
/// </summary>
public class DBConnectionItemPreviewODto
{
	/// <summary>
	/// 头部信息
	/// </summary>
	public List<string> Headers { get; set; } = new List<string>();

	/// <summary>
	/// 数据记录信息
	/// </summary>
	public List<IDictionary<string, object?>> Data { get; set; } = new List<IDictionary<string, object>>();
}
