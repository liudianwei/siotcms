using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.AbilityAnalyzes;

public class XbarRAbilityAnalyzeCalculator : BasicAbilityAnalyzeCalculator
{
	private readonly int subgroupSize;

	private readonly double[] D2 = new double[24]
	{
		1.128, 1.693, 2.059, 2.326, 2.534, 2.704, 2.847, 2.97, 3.078, 3.173,
		3.258, 3.336, 3.407, 3.472, 3.532, 3.588, 3.64, 3.689, 3.735, 3.778,
		3.819, 3.858, 3.895, 3.931
	};

	private List<List<double>> groupDatas { get; set; } = new List<List<double>>();

	public double Range { get; private set; }

	public List<double> SubgroupRanges { get; private set; }

	public XbarRAbilityAnalyzeCalculator(List<List<double>> groupDatas, double? usl, double? lsl, double? targetValue, double subGroupCapacity)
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
		SubgroupRanges = groupDatas.Select((List<double> sg) => sg.Max() - sg.Min()).ToList();
		Range = SubgroupRanges.Average();
		List<double> list = groupDatas.SelectMany((List<double> a) => a).ToList();
		SampleCount = groupDatas.Sum((List<double> a) => a.Count);
		MeanValue = groupDatas.SelectMany((List<double> a) => a).Average();
		MaxValue = list.Max();
		MinValue = list.Min();
		WithinGroupStaDev = groupDatas.Select((List<double> subList) => CalculateStandardDeviation2(subList)).ToList().Sum() / (double)groupDatas.Count;
		OverallStaDev = CalculateStandardDeviation2(groupDatas.SelectMany((List<double> a) => a).ToList());
		CalculateCapacity();
		CalculatePPM();
		DistributionPlotAnalyze(list, list.Min(), list.Max());
	}

	protected override double CalculateSigma()
	{
		return Range / D2[subgroupSize - 2];
	}

	private static double CalculateStandardDeviation2(List<double> data)
	{
		double mean = data.Average();
		return Math.Sqrt(data.Sum((double d) => Math.Pow(d - mean, 2.0)) / (double)(data.Count - 1));
	}
}
