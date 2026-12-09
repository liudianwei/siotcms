namespace CMS.Unit.Base.Core.Dto;

public class ShiftConfig
{
	public int Count { get; set; }

	public ShiftTime StartTime { get; set; }

	public ShiftTime EndTime { get; set; }

	public ShiftTimeArray[] Shifts { get; set; }
}
