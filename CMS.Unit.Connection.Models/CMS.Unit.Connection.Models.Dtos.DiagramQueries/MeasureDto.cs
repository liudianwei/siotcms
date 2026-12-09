using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Models.Enums.DiagramQueries;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 指标DTO
/// </summary>
public class MeasureDto
{
	/// <summary>
	/// 字段id
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// 排序方式
	/// </summary>
	public SortType Sort { get; set; }

	/// <summary>
	/// 别名
	/// </summary>
	public string AliasName { get; set; } = string.Empty;

	/// <summary>
	/// 字段名字
	/// </summary>
	public string FieldName { get; set; } = string.Empty;

	/// <summary>
	/// 数据格式
	/// </summary>
	public DataFormat DataFormat { get; set; }

	/// <summary>
	/// 聚合方式
	/// </summary>
	public AggregationMode Mode { get; set; }

	/// <summary>
	/// 合并类型
	/// </summary>
	public MergeType MergeType { get; set; }

	/// <summary>
	/// 别名
	/// </summary>
	public string ReplaceId { get; set; }

	/// <summary>
	/// 浅拷贝
	/// </summary>
	/// <returns>新的指标对象</returns>
	public MeasureDto Clone()
	{
		return new MeasureDto
		{
			Id = Id,
			Sort = Sort,
			AliasName = AliasName,
			FieldName = FieldName,
			DataFormat = DataFormat,
			Mode = Mode,
			MergeType = MergeType,
			ReplaceId = ReplaceId
		};
	}
}
