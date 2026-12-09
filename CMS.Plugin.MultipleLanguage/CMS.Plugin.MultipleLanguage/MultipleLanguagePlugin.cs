using System.Threading.Tasks;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.MultipleLanguage;

[EnableApplicationPart]
public class MultipleLanguagePlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
	}

	public override async Task ReadyAsync(IReadyContext context)
	{
		await base.ReadyAsync(context);
	}
}
