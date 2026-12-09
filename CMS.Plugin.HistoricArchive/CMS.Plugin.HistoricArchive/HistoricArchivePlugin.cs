using CMS.ConfigDb;
using CMS.Project.Abstractions;
using CMS.Unit.HistoricArchive;
using CMS.Unit.HistoricArchive.Repository;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.HistoricArchive;

[EnableApplicationPart]
public class HistoricArchivePlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddHistoricArchiveService();
		context.Services.AddHistoricArchiveRepository<ConfigDbContext>();
		context.Services.AddSingleton<IProjectService, HistoricArchiveProjectService>();
	}
}
