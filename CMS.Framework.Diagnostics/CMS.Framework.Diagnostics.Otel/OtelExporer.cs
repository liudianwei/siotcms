using OpenTelemetry;
using OpenTelemetry.Exporter;

namespace CMS.Framework.Diagnostics.Otel;

public class OtelExporer
{
	public OtelExporerTypes Type { get; set; }

	public string Url { get; set; }

	public string Headers { get; set; }

	public int TimeoutMilliseconds { get; set; }

	public OtlpExportProtocol Protocol { get; set; }

	public ExportProcessorType ExportProcessorType { get; set; }

	public string LocalStorePath { get; set; }
}
