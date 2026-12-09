using System;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Plugin.DataMiningTry.Services;

public class MiningRecord
{
	public DateTime Time { get; }

	public string Timeval => Time.ToString("yyyy-MM-dd HH:mm:ss.fff");

	public string Subtime { get; set; }

	public TagValueChanged Args { get; }

	public decimal? DecimalNew => TryDecimal(Args.New?.Value);

	public decimal? DecimalOld => TryDecimal(Args.New?.Value);

	public decimal? Sub => DecimalNew - DecimalOld;

	public MiningRecord(DateTime time, TagValueChanged args)
	{
		Time = time;
		Args = args;
	}

	private decimal? TryDecimal(object? val)
	{
		if (decimal.TryParse(val?.ToString(), out var result))
		{
			return result;
		}
		return null;
	}

	public decimal? DecimalSub()
	{
		return DecimalNew - DecimalOld;
	}
}
