namespace CMS.Framework.Variable.VariableConfig;

public class IOVariableConfig
{
	public string Address { get; set; } = string.Empty;

	public ReadWriteMode ReadWriteMode { get; set; }

	public int Interval { get; set; } = 100;

	public CollectMode CollectMode { get; set; }

	public int? StringLength { get; set; }

	public double? Zoom { get; set; }

	public int? Digit { get; set; }

	public ReadWriteRule ReadWriteRule { get; set; }
}
