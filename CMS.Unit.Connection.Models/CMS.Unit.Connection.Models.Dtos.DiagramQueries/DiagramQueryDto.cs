using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DiagramQueries;

/// <summary>
/// 图表组件的查询参数DTO
/// </summary>
public class DiagramQueryDto
{
	/// <summary>
	/// 数据集Id
	/// </summary>
	public long DataSetId { get; set; }

	/// <summary>
	/// 维度
	/// </summary>
	public List<DimensionDto> Dimensions { get; set; }

	/// <summary>
	/// 度量
	/// </summary>
	public List<MeasureDto> Measures { get; set; }

	/// <summary>
	/// 过滤
	/// </summary>
	public List<FilterDto> Filters { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public List<SortDto> Sorts { get; set; }

	/// <summary>
	/// 查询json
	/// </summary>
	public string? WhereJson { get; set; }

	/// <summary>
	/// 限制（行数限制）
	/// </summary>
	public int? Limit { get; set; }

	/// <summary>
	/// 是否要总数
	/// </summary>
	public bool Total { get; set; }

	/// <summary>
	/// 页大小
	/// </summary>
	public int? PageSize { get; set; }

	/// <summary>
	/// 页索引
	/// </summary>
	public int? PageIndex { get; set; }

	/// <summary>
	/// 是否不是聚合
	/// </summary>
	public bool NoAggregation { get; set; }

	/// <summary>
	/// 是否没有维度
	/// </summary>
	public bool NoDimensions { get; set; }

	/// <summary>
	/// 浅拷贝
	/// </summary>
	/// <returns>新的查询对象</returns>
	public DiagramQueryDto Clone()
	{
		return new DiagramQueryDto
		{
			DataSetId = DataSetId,
			Dimensions = Dimensions,
			Measures = Measures,
			Filters = Filters,
			Sorts = Sorts,
			WhereJson = WhereJson,
			Limit = Limit,
			Total = Total,
			PageSize = PageSize,
			PageIndex = PageIndex,
			NoAggregation = NoAggregation,
			NoDimensions = NoDimensions
		};
	}
}
