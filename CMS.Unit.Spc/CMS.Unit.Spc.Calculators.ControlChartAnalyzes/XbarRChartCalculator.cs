using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.ControlChartAnalyzes;

public class XbarRChartCalculator : BasicChartCalculator
{
	private readonly List<List<double>> subgroups;

	private readonly int subgroupSize;

	private readonly double[] A2 = new double[24]
	{
		1.88, 1.023, 0.729, 0.577, 0.483, 0.149, 0.373, 0.337, 0.308, 0.285,
		0.266, 0.249, 0.235, 0.223, 0.212, 0.203, 0.194, 0.187, 0.18, 0.173,
		0.167, 0.162, 0.157, 0.153
	};

	private readonly double[] D3 = new double[24]
	{
		0.0, 0.0, 0.0, 0.0, 0.0, 0.076, 0.136, 0.184, 0.223, 0.256,
		0.283, 0.307, 0.328, 0.347, 0.363, 0.378, 0.391, 0.403, 0.415, 0.425,
		0.434, 0.443, 0.451, 0.459
	};

	private readonly double[] D4 = new double[24]
	{
		3.267, 2.574, 2.282, 2.114, 2.004, 1.924, 1.864, 1.816, 1.777, 1.744,
		1.717, 1.693, 1.672, 1.653, 1.637, 1.622, 1.608, 1.597, 1.585, 1.575,
		1.566, 1.557, 1.548, 1.541
	};

	private readonly double[] D2 = new double[24]
	{
		1.128, 1.693, 2.059, 2.326, 2.534, 2.704, 2.847, 2.97, 3.078, 3.173,
		3.258, 3.336, 3.407, 3.472, 3.532, 3.588, 3.64, 3.689, 3.735, 3.778,
		3.819, 3.858, 3.895, 3.931
	};

	public XbarRChartCalculator(List<List<double>> subgroups)
	{
		this.subgroups = subgroups;
		subgroupSize = subgroups[0].Count;
		SubgroupMeans = CalculateSubgroupMeans();
		MRSRanges = CalculateSubgroupRanges();
		Mean = SubgroupMeans.Average();
		MRSMean = MRSRanges.Average();
		UCLx = CalculateUCLx();
		LCLx = CalculateLCLx();
		UCLmrs = CalculateUCLR();
		LCLmrs = CalculateLCLR();
	}

	private List<double> CalculateSubgroupMeans()
	{
		return subgroups.Select((List<double> sg) => sg.Average()).ToList();
	}

	private List<double> CalculateSubgroupRanges()
	{
		List<double> list = new List<double>();
		foreach (double item in subgroups.Select((List<double> sg) => sg.Max() - sg.Min()).ToList())
		{
			list.Add(Math.Round(item, 2));
		}
		return list;
	}

	private double CalculateUCLx()
	{
		return Mean + A2[subgroupSize - 2] * MRSMean;
	}

	private double CalculateLCLx()
	{
		return Mean - A2[subgroupSize - 2] * MRSMean;
	}

	private double CalculateUCLR()
	{
		return D4[subgroupSize - 2] * MRSMean;
	}

	private double CalculateLCLR()
	{
		return D3[subgroupSize - 2] * MRSMean;
	}

	private double CalculateSigmaX()
	{
		return MRSMean / (D2[subgroupSize - 2] * Math.Sqrt(subgroupSize));
	}

	private double CalculateSigmaR()
	{
		return MRSMean / D2[subgroupSize - 2];
	}
}
