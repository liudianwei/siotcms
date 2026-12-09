using System;
using System.Runtime.InteropServices;

namespace CMS.Supervisor.Models;

public class ProcessServiceOptions
{
	[Obsolete("入门模式已废弃，现在使用数据库的应用类型来判断")]
	public bool Trial { get; set; }

	public bool AutoStart { get; set; } = true;

	public bool AutoRestart { get; set; }

	public bool UseClient { get; set; } = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

	public bool EnableUpdate { get; set; }
}
