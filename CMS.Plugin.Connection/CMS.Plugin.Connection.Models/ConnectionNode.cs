using System;

namespace CMS.Plugin.Connection.Models;

public class ConnectionNode
{
	public Guid NodeGuid { get; set; } = Guid.NewGuid();

	public long Id { get; set; }

	/// <summary>
	/// 1 = 互联项, 2 = 数据表， 3 = Mqtt, 4 = API，5-数据库连接
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 子类型，不同的Type，有可能有相同的SubType值
	/// </summary>
	public int SubType { get; set; }

	public string Name { get; set; }

	/// <summary>
	/// 1 = 启用, 2 = 禁用, 3 = 错误
	/// </summary>
	public int Status { get; set; }

	/// <summary>
	/// 错误信息
	/// </summary>
	public string? ErrorMsg { get; set; }

	public ConnectionNode[]? Children { get; set; }
}
