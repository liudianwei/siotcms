using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class DataAggregationConfigItem
{
	public string Name { get; set; }

	public AggregateTableConditionType ConditionType { get; set; }

	public string FieldName { get; set; }

	public GroupType GroupType { get; set; }

	public HandleType HandleType { get; set; }

	public FieldType FieldType { get; set; }

	public string Formula { get; set; }

	public DataAggregationConfigItem(string name, AggregateTableConditionType conditionType, string fieldName, GroupType groupType, HandleType handleType, FieldType fieldType, string formula)
	{
		Name = name;
		ConditionType = conditionType;
		FieldName = fieldName;
		GroupType = groupType;
		HandleType = handleType;
		FieldType = fieldType;
		Formula = formula;
	}
}
