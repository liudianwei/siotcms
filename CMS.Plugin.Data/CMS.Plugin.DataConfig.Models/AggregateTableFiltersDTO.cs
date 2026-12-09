namespace CMS.Plugin.DataConfig.Models;

public class AggregateTableFiltersDTO
{
	/// <summary>
	/// 满足条件:所有/任意
	/// 所有 = 0, 任意 = 1
	/// </summary>
	public int PreCondition { get; set; }

	public AggregateTableFilterItemsDTO[] Items { get; set; }
}
