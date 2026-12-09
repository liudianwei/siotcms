using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.Distributions;

namespace CMS.Unit.Spc.Calculators;

public class NormalProbabilityCalculator
{
	private readonly List<double> _data;

	public double AD { get; set; }

	public double P { get; set; }

	public List<double> XAxis => _data;

	public List<double> TheoryXAxis { get; private set; } = new List<double>();

	public List<double> LowerXAxis { get; private set; } = new List<double>();

	public List<double> UpperXAxis { get; private set; } = new List<double>();

	public List<double> YAxis { get; private set; } = new List<double>();

	public NormalProbabilityCalculator(List<double> data)
	{
		_data = data.OrderBy((double a) => a).ToList();
		Calculate();
	}

	private void Calculate()
	{
		int count = _data.Count;
		double mean = _data.Average();
		double num = Math.Sqrt(_data.Sum((double num11) => Math.Pow(num11 - mean, 2.0)) / (double)(count - 1));
		Normal normal = new Normal(0.0, 1.0);
		List<double> list = new List<double>();
		for (int num2 = 0; num2 < count; num2++)
		{
			double num3 = ((double)(num2 + 1) - 0.5) / (double)count;
			YAxis.Add(num3);
			double num4 = normal.InverseCumulativeDistribution(num3);
			double item = mean + num * num4;
			TheoryXAxis.Add(item);
			double num5 = Math.Sqrt(num3 * (1.0 - num3) / (double)count);
			double num6 = num4 - 1.96 * num5;
			double num7 = num4 + 1.96 * num5;
			double item2 = mean + num * num6;
			double item3 = mean + num * num7;
			LowerXAxis.Add(item2);
			UpperXAxis.Add(item3);
			double x = (_data[num2] - mean) / num;
			double item4 = normal.CumulativeDistribution(x);
			list.Add(item4);
		}
		double num8 = 0.0;
		for (int num9 = 0; num9 < count; num9++)
		{
			num8 += (double)(2 * num9 + 1) * (Math.Log(list[num9]) + Math.Log(1.0 - list[count - 1 - num9]));
		}
		AD = (double)(-count) - num8 / (double)count;
		double num10 = (1.0 + 0.75 / (double)count + 2.25 / Math.Pow(count, 2.0)) * AD;
		if (num10 <= 0.2)
		{
			P = 1.0 - Math.Exp(-13.436 + 101.14 * num10 - 223.73 * Math.Pow(num10, 2.0));
		}
		else if (num10 <= 0.34)
		{
			P = 1.0 - Math.Exp(-8.318 + 42.796 * num10 - 59.938 * Math.Pow(num10, 2.0));
		}
		else if (num10 < 0.6)
		{
			P = Math.Exp(0.9177 - 4.279 * num10 - 1.38 * Math.Pow(num10, 2.0));
		}
		else
		{
			P = Math.Exp(1.2937 - 5.709 * num10 + 0.0186 * Math.Pow(num10, 2.0));
		}
	}
}
