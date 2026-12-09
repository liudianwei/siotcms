using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Spc.Models.Dtos;
using MathNet.Numerics.Distributions;

namespace CMS.Unit.Spc.Calculators.AbilityAnalyzes;

public abstract class BasicAbilityAnalyzeCalculator
{
	public double? USL { get; set; }

	public double? TargetValue { get; set; }

	public double? LSL { get; set; }

	public double? SubGroupCapacity { get; set; }

	public double SampleCount { get; set; }

	public double MeanValue { get; set; }

	public double MaxValue { get; set; }

	public double MinValue { get; set; }

	public double WithinGroupStaDev { get; set; }

	public double OverallStaDev { get; set; }

	public double? Ca { get; set; }

	public double? Cp { get; set; }

	public double? CPL { get; set; }

	public double? CPU { get; set; }

	public double? Cpk { get; set; }

	public double? Pp { get; set; }

	public double? PPL { get; set; }

	public double? PPU { get; set; }

	public double? Ppk { get; set; }

	public double? Cpm { get; set; }

	public DistributionPlotDto DistributionPlot { get; set; } = new DistributionPlotDto();

	public double? WithinGroupPPM { get; set; }

	public double? OverallPPM { get; set; }

	protected abstract double CalculateSigma();

	protected void CalculateCapacity()
	{
		double num = CalculateSigma();
		if (USL.HasValue && LSL.HasValue)
		{
			Ca = (MeanValue - (USL.Value + LSL.Value) / 2.0) / ((USL.Value - LSL.Value) / 2.0);
			Ca = InfinityToZero(Ca);
		}
		if (USL.HasValue && LSL.HasValue)
		{
			Cp = (USL.Value - LSL.Value) / (6.0 * num);
			Cp = InfinityToZero(Cp);
		}
		if (LSL.HasValue)
		{
			CPL = (MeanValue - LSL.Value) / (3.0 * num);
			CPL = InfinityToZero(CPL);
		}
		if (USL.HasValue)
		{
			CPU = (USL.Value - MeanValue) / (3.0 * num);
			CPU = InfinityToZero(CPU);
		}
		if (CPL.HasValue && CPU.HasValue)
		{
			Cpk = Math.Min(CPL.Value, CPU.Value);
		}
		else if (CPL.HasValue)
		{
			Cpk = CPL.Value;
		}
		else if (CPU.HasValue)
		{
			Cpk = CPU.Value;
		}
		if (USL.HasValue && LSL.HasValue)
		{
			Pp = (USL.Value - LSL.Value) / (6.0 * OverallStaDev);
			Pp = InfinityToZero(Pp);
		}
		if (LSL.HasValue)
		{
			PPL = (MeanValue - LSL.Value) / (3.0 * OverallStaDev);
			PPL = InfinityToZero(PPL);
		}
		if (USL.HasValue)
		{
			PPU = (USL.Value - MeanValue) / (3.0 * OverallStaDev);
			PPU = InfinityToZero(PPU);
		}
		if (PPL.HasValue && PPU.HasValue)
		{
			Ppk = Math.Min(PPL.Value, PPU.Value);
		}
		else if (PPL.HasValue)
		{
			Ppk = PPL.Value;
		}
		else if (PPU.HasValue)
		{
			Ppk = PPU.Value;
		}
		if (LSL.HasValue && USL.HasValue && TargetValue.HasValue)
		{
			double num2 = Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(MeanValue - TargetValue.Value, 2.0));
			Cpm = (USL - LSL) / (6.0 * num2);
			Cpm = InfinityToZero(Cpm);
		}
	}

	protected void DistributionPlotAnalyze(List<double> targetDatas, double minValue, double maxValue, bool isIMR = false)
	{
		double a = 1.0 + 3.322 * Math.Log10(targetDatas.Count);
		a = Math.Round(a);
		double h = (targetDatas.Max() - targetDatas.Min()) / a;
		DistributionPlot.XInterval = h;
		double num = minValue;
		do
		{
			DistributionPlot.XAxis.Add(num + h / 2.0);
			num += h;
		}
		while (!(num + h / 2.0 >= maxValue));
		targetDatas.OrderBy((double x) => x).ToList();
		int i;
		for (i = 0; i < DistributionPlot.XAxis.Count; i++)
		{
			if (i == 0)
			{
				DistributionPlot.YAxis.Add(Math.Round((double)Enumerable.Count(targetDatas.ToList(), (double num3) => num3 < DistributionPlot.XAxis[i] + h / 2.0), 2));
			}
			else if (i == DistributionPlot.XAxis.Count - 1)
			{
				double item = Math.Round((double)Enumerable.Count(targetDatas.ToList(), (double num3) => num3 >= DistributionPlot.XAxis[i] - h / 2.0 && num3 < DistributionPlot.XAxis[i] + h / 2.0 + 1.0), 2);
				DistributionPlot.YAxis.Add(item);
			}
			else
			{
				double item2 = Math.Round((double)Enumerable.Count(targetDatas.ToList(), (double num3) => num3 >= DistributionPlot.XAxis[i] - h / 2.0 && num3 < DistributionPlot.XAxis[i] + h / 2.0), 2);
				DistributionPlot.YAxis.Add(item2);
			}
		}
		DistributionPlot.USL = USL;
		DistributionPlot.LSL = LSL;
		DistributionPlot.TargetValue = TargetValue;
		for (int num2 = 0; num2 < DistributionPlot.XAxis.Count; num2++)
		{
			new Normal(MeanValue, OverallStaDev);
			if (OverallStaDev != 0.0)
			{
				DistributionPlot.SolidLineYAxis.Add(Math.Round(NormalDensity(DistributionPlot.XAxis[num2], MeanValue, OverallStaDev), 5));
			}
			if (!isIMR && WithinGroupStaDev != 0.0)
			{
				DistributionPlot.DottedLineYAxis.Add(Math.Round(NormalDensity(DistributionPlot.XAxis[num2], MeanValue, WithinGroupStaDev), 5));
			}
		}
		DistributionPlot.XAxis.Insert(0, Math.Round(DistributionPlot.XAxis[0] - h, 2));
		DistributionPlot.XAxis.Add(Math.Round(DistributionPlot.XAxis[DistributionPlot.XAxis.Count - 1] + h, 2));
		DistributionPlot.YAxis.Insert(0, Math.Round(0.0, 2));
		DistributionPlot.YAxis.Add(Math.Round(0.0, 2));
		DistributionPlot.SolidLineYAxis.Insert(0, Math.Round(0.0, 2));
		DistributionPlot.SolidLineYAxis.Add(Math.Round(0.0, 2));
		if (!isIMR)
		{
			DistributionPlot.DottedLineYAxis.Insert(0, Math.Round(0.0, 5));
			DistributionPlot.DottedLineYAxis.Add(Math.Round(0.0, 5));
		}
	}

	protected virtual void CalculatePPM()
	{
		if (USL.HasValue)
		{
			WithinGroupPPM = (1.0 - NormalCumulativeDistribution(USL.Value, MeanValue, WithinGroupStaDev)) * 1000000.0;
			OverallPPM = (1.0 - NormalCumulativeDistribution(USL.Value, MeanValue, OverallStaDev)) * 1000000.0;
		}
		if (LSL.HasValue)
		{
			double num = NormalCumulativeDistribution(LSL.Value, MeanValue, WithinGroupStaDev) * 1000000.0;
			if (WithinGroupPPM.HasValue)
			{
				WithinGroupPPM = WithinGroupPPM.Value + num;
			}
			else
			{
				WithinGroupPPM = num;
			}
			double num2 = NormalCumulativeDistribution(LSL.Value, MeanValue, OverallStaDev) * 1000000.0;
			if (OverallPPM.HasValue)
			{
				OverallPPM = OverallPPM.Value + num2;
			}
			else
			{
				OverallPPM = num2;
			}
		}
	}

	private int CountIf<T>(List<T> list, Func<T, bool> predicate)
	{
		int num = 0;
		foreach (T item in list)
		{
			if (predicate(item))
			{
				num++;
			}
		}
		return num;
	}

	protected double NormalCumulativeDistribution(double value, double meanValue, double staDev)
	{
		return new Normal(meanValue, staDev).CumulativeDistribution(value);
	}

	private double NormalDensity(double value, double meanValue, double staDev)
	{
		return new Normal(meanValue, staDev).Density(value);
	}

	private double InfinityToZero(double? value)
	{
		if (double.IsInfinity(value.Value))
		{
			return 0.0;
		}
		return value.Value;
	}
}
