using System;

namespace CMS.TimeSeries;

public class VariableInsertItem
{
	public DateTime Time { get; set; }

	public string? Variable { get; set; }

	public int? DataQuality { get; set; }

	public double? Zoom { get; set; }

	public object? Value { get; set; }

	public string? ColumnName { get; set; }

	public VariableInsertItem Copy()
	{
		return new VariableInsertItem
		{
			Time = Time,
			Variable = Variable,
			DataQuality = DataQuality,
			Zoom = Zoom,
			Value = Value,
			ColumnName = ColumnName
		};
	}
}
