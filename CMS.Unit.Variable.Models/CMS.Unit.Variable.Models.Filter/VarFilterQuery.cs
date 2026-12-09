namespace CMS.Unit.Variable.Models.Filter;

public class VarFilterQuery
{
	public VarFilterDataType[]? DataTypes { get; set; }

	public VarFilterUsedType UsedType { get; set; }

	public string? Keyword { get; set; }

	public int? Interval { get; set; }

	public string[]? Names { get; set; }

	public bool IsNeedQuery
	{
		get
		{
			if ((DataTypes == null || DataTypes.Length == 0) && string.IsNullOrWhiteSpace(Keyword) && (!Interval.HasValue || !(Interval > 0)) && (Names == null || Names.Length == 0))
			{
				return UsedType != VarFilterUsedType.All;
			}
			return true;
		}
	}
}
