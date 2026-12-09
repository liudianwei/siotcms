using System;

namespace CMS.Framework.Models.Interfaces;

public interface ITimePeriod
{
	DateTime? StartTime { get; set; }

	DateTime? EndTime { get; set; }
}
