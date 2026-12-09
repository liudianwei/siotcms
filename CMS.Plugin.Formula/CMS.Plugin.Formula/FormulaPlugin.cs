using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Extensions;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Entities.Projects;
using ExpressMapper;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Formula;

/// <summary>
///
/// </summary>
[EnableApplicationPart]
public class FormulaPlugin : PluginEntry
{
	private IReadyContext _readyContext;

	/// <inheritdoc />
	public override void Register(IRegisteContext context)
	{
		context.Services.AddFormulaService();
		Mapper.Register<FormulaIngredient, FormulaIngredientDto>().Member((FormulaIngredientDto a) => a.FormulaIngredientId, (FormulaIngredient b) => b.Id);
		Mapper.Register<FormulaInfoDto, CMS.Unit.Formula.Models.Entities.Projects.Formula>().Member((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => a.Id, (FormulaInfoDto b) => b.FormulaId).Member((CMS.Unit.Formula.Models.Entities.Projects.Formula a) => a.Name, (FormulaInfoDto b) => b.FormulaName);
		context.Services.AddScoped<IProjectRuntimeMigrator, PluginDbContextMigrator>();
		base.Register(context);
	}

	/// <inheritdoc />
	public override Task ReadyAsync(IReadyContext context)
	{
		_readyContext = context;
		context.GetRequiredService<IFormulaManagementService>().InitClientService(context.Provider);
		IProjectServiceRunner requiredService = context.GetRequiredService<IProjectServiceRunner>();
		requiredService.ServiceStateChanged -= OnServiceStateChanged;
		requiredService.ServiceStateChanged += OnServiceStateChanged;
		return base.ReadyAsync(context);
	}

	/// <inheritdoc />
	public override Task AfterReadyAsync(IReadyContext context)
	{
		return base.AfterReadyAsync(context);
	}

	/// <inheritdoc />
	public override Task StopAsync(IServiceProvider provider)
	{
		return base.StopAsync(provider);
	}

	private void OnServiceStateChanged(string serviceKey, ProjectServiceState state)
	{
		if (serviceKey == "var" && state == ProjectServiceState.Started)
		{
			_readyContext.GetRequiredService<IFormulaManagementService>().RegisterHandlers(_readyContext.Provider);
		}
		else if (serviceKey == "var" && state == ProjectServiceState.Stopped)
		{
			_readyContext.GetRequiredService<IFormulaManagementService>().UnRegisterHandlers(_readyContext.Provider);
		}
	}
}
