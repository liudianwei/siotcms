namespace CMS.Framework.Diagnostics.Otel;

public class OtelConfig
{
	public bool Enable { get; set; }

	public bool EnableMetric { get; set; }

	public bool EnableLogs { get; set; }

	public bool EnableException { get; set; }

	public bool EnableThreadStack { get; set; }

	public OtelExporer Exporer { get; set; }
}
