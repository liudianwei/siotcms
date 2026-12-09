using CMS.Unit.ScheduledTask;
using SYC.Plugin;
using Structing.Core;

namespace CMS.Plugin.ScheduledTask;

/// <summary>
/// 插件入口类
/// </summary>
public class ScheduledTaskPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddScheduledTaskServices();
	}
}
