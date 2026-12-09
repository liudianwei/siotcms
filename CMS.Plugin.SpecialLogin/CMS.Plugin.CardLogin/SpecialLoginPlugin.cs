using CMS.Unit.SpecialLogin;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.CardLogin;

[EnableApplicationPart]
public class SpecialLoginPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		context.Services.AddSingleton(new SpecialAuthorizerFactoryManager());
		context.Services.AddMediatR(typeof(SpecialLoginHandler).Assembly);
		base.Register(context);
	}
}
