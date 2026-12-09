using System;

namespace CMS.Unit.Alarm.Models;

public class AlarmTableConst
{
	public static readonly Guid AlarmFolderID = Guid.Parse("f620b182-7169-4563-98af-9d076c186163");

	public static readonly Guid AlarmRealtimeTableID = Guid.Parse("a9b66e92-6f83-44e3-ba02-ccbdb0f149c1");

	public static readonly Guid AlarmHistoryTableID = Guid.Parse("e342f0fa-977d-459a-97b2-f4fc4b36c7e4");

	public static readonly string 报警点ID = "报警点ID";

	public static readonly string 报警时间 = "报警时间";

	public static readonly string 恢复时间 = "恢复时间";

	public static readonly string 持续时间 = "持续时间（s）";

	public static readonly string 持续时间m = "持续时间（m）";

	public static readonly string 持续时间h = "持续时间（h）";

	public static readonly string 状态 = "状态";

	public static readonly string 报警组 = "报警组";

	public static readonly string 报警名称 = "报警名称";

	public static readonly string 报警信息 = "报警信息";

	public static readonly string 报警级别 = "报警级别";

	public static readonly string 报警值 = "记录值";

	public static readonly string 备注 = "备注";

	public static readonly string 持续时长 = "持续时长";
}
