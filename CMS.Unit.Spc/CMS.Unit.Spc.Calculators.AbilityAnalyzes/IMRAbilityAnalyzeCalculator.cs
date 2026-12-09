using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.AbilityAnalyzes;

public class IMRAbilityAnalyzeCalculator : BasicAbilityAnalyzeCalculator
{
	private List<double> Datas { get; }

	public IMRAbilityAnalyzeCalculator(List<double> data, double? usl, double? lsl, double? targetValue, double? subGroupCapacity)
	{
		Datas = data;
		USL = usl;
		TargetValue = targetValue;
		LSL = lsl;
		SubGroupCapacity = subGroupCapacity;
		CalculateIMRCapability();
	}

	private void CalculateIMRCapability()
	{
		SampleCount = Datas.Count;
		MeanValue = Datas.Average();
		MaxValue = Datas.Max();
		MinValue = Datas.Min();
		WithinGroupStaDev = 0.0;
		OverallStaDev = CalculateStandardDeviation2(Datas);
		CalculateCapacity();
		CalculatePPM();
		DistributionPlotAnalyze(Datas, Datas.Min(), Datas.Max(), isIMR: true);
	}

	private static double CalculateStandardDeviation2(List<double> data)
	{
		double mean = data.Average();
		return Math.Sqrt(data.Sum((double d) => Math.Pow(d - mean, 2.0)) / (double)(data.Count - 1));
	}

	protected override double CalculateSigma()
	{
		return OverallStaDev;
	}

	protected override void CalculatePPM()
	{
		WithinGroupPPM = 0.0;
		if (USL.HasValue)
		{
			OverallPPM = (1.0 - NormalCumulativeDistribution(USL.Value, MeanValue, OverallStaDev)) * 1000000.0;
		}
		if (LSL.HasValue)
		{
			double num = NormalCumulativeDistribution(LSL.Value, MeanValue, OverallStaDev) * 1000000.0;
			if (OverallPPM.HasValue)
			{
				OverallPPM = OverallPPM.Value + num;
			}
			else
			{
				OverallPPM = num;
			}
		}
	}
}
