using CMS.Unit.DeviceStats;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.DeviceStats;

/// <summary>
/// 插件入口类
/// </summary>
[EnableApplicationPart]
public class DeviceStatsPlugin : PluginEntry
{
	/// <inheritdoc />
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddDeviceStatsServices();
	}
}
