using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Spc.Calculators.ControlChartAnalyzes;

public class IMRChartCalculator : BasicChartCalculator
{
	public List<double> IndividualValues { get; set; }

	public IMRChartCalculator(List<double> individualValues)
	{
		IndividualValues = individualValues;
		Calculate();
	}

	private void Calculate()
	{
		CalculateIndividualStatistics();
		CalculateMovingRangeStatistics();
		CalculateControlLimits();
	}

	private void CalculateIndividualStatistics()
	{
		Mean = IndividualValues.Average();
	}

	private void CalculateMovingRangeStatistics()
	{
		MRSRanges = new List<double>();
		for (int i = 1; i < IndividualValues.Count; i++)
		{
			MRSRanges.Add(Math.Round(Math.Abs(IndividualValues[i] - IndividualValues[i - 1]), 2));
		}
		MRSMean = MRSRanges.Average();
	}

	private void CalculateControlLimits()
	{
		UCLx = Mean + 2.66 * MRSMean;
		LCLx = Mean - 2.66 * MRSMean;
		UCLmrs = 3.268 * MRSMean;
		LCLmrs = 0.0;
	}
}
