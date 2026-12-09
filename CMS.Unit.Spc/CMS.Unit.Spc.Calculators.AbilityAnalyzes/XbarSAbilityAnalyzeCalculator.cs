using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.AbilityAnalyzes;

public class XbarSAbilityAnalyzeCalculator : BasicAbilityAnalyzeCalculator
{
	private readonly int subgroupSize;

	private readonly double[] D2 = new double[24]
	{
		1.128, 1.693, 2.059, 2.326, 2.534, 2.704, 2.847, 2.97, 3.078, 3.173,
		3.258, 3.336, 3.407, 3.472, 3.532, 3.588, 3.64, 3.689, 3.735, 3.778,
		3.819, 3.858, 3.895, 3.931
	};

	private readonly double[] C4 = new double[24]
	{
		0.7979, 0.8862, 0.9213, 0.94, 0.9515, 0.9594, 0.965, 0.9693, 0.9727, 0.9754,
		0.9776, 0.9794, 0.981, 0.9823, 0.983, 0.9845, 0.9854, 0.9862, 0.9869, 0.9876,
		0.9882, 0.9887, 0.9892, 0.9896
	};

	private List<List<double>> groupDatas { get; set; } = new List<List<double>>();

	public List<double> SubgroupMeans { get; private set; }

	public List<double> SubgroupStdDevs { get; private set; }

	public double StdDevsMean { get; private set; }

	public double AllDataStdDevsMean { get; private set; }

	public XbarSAbilityAnalyzeCalculator(List<List<double>> groupDatas, double? usl, double? lsl, double? targetValue, double subGroupCapacity)
	{
		this.groupDatas = groupDatas;
		subgroupSize = ((this.groupDatas.Count > 0) ? this.groupDatas[0].Count : 0);
		USL = usl;
		TargetValue = targetValue;
		LSL = lsl;
		SubGroupCapacity = subGroupCapacity;
		CalculateIMRCapability();
	}

	private void CalculateIMRCapability()
	{
		CalculateSubgroupStatistics();
		List<double> list = groupDatas.SelectMany((List<double> a) => a).ToList();
		SampleCount = groupDatas.Sum((List<double> a) => a.Count);
		MeanValue = groupDatas.SelectMany((List<double> a) => a).Average();
		MaxValue = list.Max();
		MinValue = list.Min();
		WithinGroupStaDev = SubgroupStdDevs.Sum() / (double)groupDatas.Count;
		OverallStaDev = CalculateStandardDeviation2(list);
		CalculateCapacity();
		CalculatePPM();
		DistributionPlotAnalyze(list, list.Min(), list.Max());
	}

	private void CalculateSubgroupStatistics()
	{
		SubgroupMeans = new List<double>();
		SubgroupStdDevs = new List<double>();
		foreach (List<double> groupData in groupDatas)
		{
			double item = groupData.Average();
			double item2 = CalculateStandardDeviation2(groupData);
			SubgroupMeans.Add(item);
			SubgroupStdDevs.Add(item2);
		}
		StdDevsMean = SubgroupStdDevs.Average();
		AllDataStdDevsMean = CalculateStandardDeviation2(groupDatas.SelectMany((List<double> a) => a).ToList());
	}

	protected override double CalculateSigma()
	{
		return StdDevsMean / C4[subgroupSize - 2];
	}

	private static double CalculateStandardDeviation2(List<double> data)
	{
		double mean = data.Average();
		return Math.Sqrt(data.Sum((double d) => Math.Pow(d - mean, 2.0)) / (double)(data.Count - 1));
	}
}
