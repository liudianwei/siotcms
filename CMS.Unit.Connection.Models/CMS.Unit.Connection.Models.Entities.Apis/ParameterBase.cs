using System;
using CMS.Framework.Repository.Entities;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 参数基类
/// </summary>
public class ParameterBase : TimeEntityBase, ISortableEntity, IEntity
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 参数位置
	/// </summary>
	public ParameterPosition Position { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 数据类型
	/// <see cref="P:CMS.Unit.Connection.Models.Entities.Apis.ParameterBase.DataType" />
	/// </summary>
	public string DataType { get; set; }

	/// <summary>
	/// 当为请求参数时，表示值表达式；
	/// 当为响应参数时，表示写入
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 示例值
	/// </summary>
	public string? ValueExample { get; set; }

	/// <summary>
	/// 说明
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 排序，小的在前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 是否必填
	/// </summary>
	public bool Required { get; set; }
}
