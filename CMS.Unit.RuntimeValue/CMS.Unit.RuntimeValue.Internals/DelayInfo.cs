using System.Diagnostics.Metrics;
using Diagnostics.Generator.Core.Annotations;

namespace CMS.Unit.RuntimeValue.Internals;

[MeterGenerate]
internal class DelayInfo
{
	public Meter Meter { get; }

	public Histogram<double> Histogram { get; }

	public DelayInfo(Meter meter, Histogram<double> histogram)
	{
		Meter = meter;
		Histogram = histogram;
	}

	public void Add(double value)
	{
		AddDelay(value);
	}

	public void AddDelay(double value)
	{
		Histogram.Record(value);
	}
}
