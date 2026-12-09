namespace CMS.Framework.Variable.Protocol;

public class ValueRule
{
	private string? _defaultValue;

	public string? FormatDefaultValue
	{
		get
		{
			if (format != null)
			{
				return format.FormatStr(defaultValue);
			}
			return defaultValue;
		}
	}

	public string? defaultValue
	{
		get
		{
			return _defaultValue;
		}
		set
		{
			_defaultValue = value;
		}
	}

	public string? rule { get; set; }

	public int? minValue { get; set; }

	public int? maxValue { get; set; }

	public Format? format { get; set; }
}
