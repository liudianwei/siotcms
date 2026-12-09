using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.ControlChartAnalyzes;

public class XbarSChartCalculator : BasicChartCalculator
{
	private readonly List<List<double>> subgroups;

	private readonly int subgroupSize;

	private readonly double[] A3 = new double[24]
	{
		2.659, 1.954, 1.628, 1.427, 1.287, 1.182, 1.099, 1.032, 0.975, 0.927,
		0.886, 0.85, 0.817, 0.789, 0.763, 0.739, 0.718, 0.698, 0.68, 0.663,
		0.647, 0.633, 0.619, 0.606
	};

	private readonly double[] B3 = new double[24]
	{
		0.0, 0.0, 0.0, 0.0, 0.03, 0.118, 0.185, 0.239, 0.284, 0.321,
		0.354, 0.382, 0.406, 0.428, 0.44, 0.466, 0.482, 0.497, 0.51, 0.523,
		0.534, 0.545, 0.555, 0.565
	};

	private readonly double[] B4 = new double[24]
	{
		3.267, 2.568, 2.266, 2.089, 1.97, 1.882, 1.815, 1.761, 1.716, 1.679,
		1.646, 1.618, 1.594, 1.572, 1.552, 1.534, 1.518, 1.503, 1.49, 1.477,
		1.466, 1.455, 1.445, 1.435
	};

	public XbarSChartCalculator(List<List<double>> subgroups)
	{
		this.subgroups = subgroups;
		subgroupSize = subgroups[0].Count;
		CalculateSubgroupStatistics();
		CalculateControlLimits();
	}

	private void CalculateSubgroupStatistics()
	{
		SubgroupMeans = new List<double>();
		MRSRanges = new List<double>();
		foreach (List<double> subgroup in subgroups)
		{
			double item = subgroup.Average();
			double item2 = CalculateSingleStandardDeviation(subgroup);
			SubgroupMeans.Add(item);
			MRSRanges.Add(item2);
		}
	}

	private void CalculateControlLimits()
	{
		Mean = SubgroupMeans.Average();
		MRSMean = MRSRanges.Average();
		UCLx = Mean + A3[subgroupSize - 2] * MRSMean;
		LCLx = Mean - A3[subgroupSize - 2] * MRSMean;
		UCLmrs = B4[subgroupSize - 2] * MRSRanges.Average();
		LCLmrs = B3[subgroupSize - 2] * MRSRanges.Average();
	}

	private double CalculateSingleStandardDeviation(List<double> subgroup)
	{
		double mean = subgroup.Average();
		return Math.Sqrt(subgroup.Sum((double x) => Math.Pow(x - mean, 2.0)) / (double)(subgroup.Count - 1));
	}
}
