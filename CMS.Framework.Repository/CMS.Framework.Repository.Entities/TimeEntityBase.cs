using System;

namespace CMS.Framework.Repository.Entities;

public abstract class TimeEntityBase
{
	/// <summary>
	/// 创建数据时间
	/// </summary>
	public DateTime CreateTime { get; set; }

	/// <summary>
	/// 更新数据时间
	/// </summary>
	public DateTime UpdateTime { get; set; }
}
