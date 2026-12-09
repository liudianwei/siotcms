namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class MultipleQueryField
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string? Formula { get; set; }

	public MultipleMergeTypes MergeType { get; set; }

	public AggregationMode Mode { get; set; }

	public MultipleQueryFieldDataSet DataSet { get; set; }
}
