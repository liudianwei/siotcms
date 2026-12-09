using System;

namespace SYC.Tool.Quartz.Annotations;

[Flags]
public enum TimeTypes
{
	Milliseconds = 0,
	Second = 1,
	Minute = 2,
	Hour = Second | Minute,
	Day = 4,
	Week = Second | Day
}
