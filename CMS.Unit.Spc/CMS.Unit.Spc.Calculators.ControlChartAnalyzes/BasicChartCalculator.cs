using System.Collections.Generic;

namespace CMS.Unit.Spc.Calculators.ControlChartAnalyzes;

public abstract class BasicChartCalculator
{
	public double Mean { get; set; }

	public double MRSMean { get; set; }

	public double UCLx { get; protected set; }

	public double LCLx { get; protected set; }

	public double UCLmrs { get; protected set; }

	public double LCLmrs { get; protected set; }

	public List<double> MRSRanges { get; set; } = new List<double>();

	public List<double> SubgroupMeans { get; set; } = new List<double>();
}
