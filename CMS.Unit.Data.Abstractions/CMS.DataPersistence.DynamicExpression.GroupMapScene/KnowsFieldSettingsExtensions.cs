namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public static class KnowsFieldSettingsExtensions
{
	public const string DataFormatterKey = "DataFormatter";

	public const string AggregationModeKey = "AggregationMode";

	public static DataFormats GetDataFormats(this FieldSettings field)
	{
		return field.GetOrDefault<DataFormats>("DataFormatter");
	}

	public static void SetDataFormats(this FieldSettings field, DataFormats formats)
	{
		field["DataFormatter"] = formats;
	}

	public static AggregationMode GetAggregationMode(this FieldSettings field)
	{
		return field.GetOrDefault<AggregationMode>("AggregationMode");
	}

	public static void SetAggregationMode(this FieldSettings field, AggregationMode mode)
	{
		field["AggregationMode"] = mode;
	}
}
