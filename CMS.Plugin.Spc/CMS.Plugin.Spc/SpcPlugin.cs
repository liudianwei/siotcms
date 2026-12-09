using CMS.Unit.Spc.Abstractions.Services;
using CMS.Unit.Spc.Services;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Spc;

/// <summary>
/// 插件入口类
/// </summary>
[EnableApplicationPart]
public class SpcPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddScoped<ISpcService, SpcService>();
	}
}
