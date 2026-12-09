using Autofac;
using CMS.Unit.Trend;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Trend;

/// <summary>
/// 趋势曲线插件
/// </summary>
[EnableApplicationPart]
public class TrendPlugin : PluginEntry
{
	/// <summary>
	/// 注册服务和配置
	/// </summary>
	/// <param name="context"></param>
	public override void Register(IRegisteContext context)
	{
		context.Services.AddCore();
		base.Register(context);
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="builder"></param>
	public override void ConfigureContainer(ContainerBuilder builder)
	{
		builder.AddCore();
		base.ConfigureContainer(builder);
	}
}
