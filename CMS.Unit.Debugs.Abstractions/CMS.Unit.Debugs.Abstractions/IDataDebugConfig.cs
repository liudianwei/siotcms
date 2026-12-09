using System;

namespace CMS.Unit.Debugs.Abstractions;

/// <summary>
/// 数据调试开关接口.
/// </summary>
public interface IDataDebugConfig
{
	/// <summary>
	/// 数据表Id.
	/// </summary>
	Guid TableId { get; }

	/// <summary>
	/// 数据表名.
	/// </summary>
	string TableName { get; }

	/// <summary>
	/// 是否开启.
	/// </summary>
	bool Enabled
	{
		get
		{
			if (TableId != default(Guid))
			{
				return TableName != null;
			}
			return false;
		}
	}

	/// <summary>
	/// 开启数据调试.
	/// </summary>
	void EnableDataDebug(Guid tableId, string tableName);
}
