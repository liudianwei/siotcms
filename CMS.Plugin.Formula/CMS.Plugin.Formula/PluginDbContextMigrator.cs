using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Models.Entities.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Formula;

/// <summary>
/// 工程数据库迁移器，当<see cref="T:CMS.Project.Abstractions.IProjectRunner" />加载工程时此对象会被创建调用
/// </summary>
public class PluginDbContextMigrator : IProjectRuntimeMigrator
{
	private readonly ILogger<PluginDbContextMigrator> _logger;

	/// <summary>
	///
	/// </summary>
	/// <param name="logger"></param>
	public PluginDbContextMigrator(ILogger<PluginDbContextMigrator> logger)
	{
		_logger = logger;
	}

	/// <summary>
	/// 执行迁移
	/// </summary>
	/// <param name="project">当前要运行的工程</param>
	/// <param name="serviceProvider">存在运行工程上下文的serviceProvider</param>
	/// <returns></returns>
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<IFormulaManagementService>().Upgrade(serviceProvider);
		await MigrateFormulasToDataAsync(serviceProvider);
	}

	private async Task MigrateFormulasToDataAsync(IServiceProvider serviceProvider)
	{
		IFilingTableService filingTableService = serviceProvider.GetRequiredService<IFilingTableService>();
		List<FilingTable> list = await filingTableService.GetFilingTablesAsync(Guid.Parse("d42d7a4e-a5fd-4479-b3de-780a106dad18"));
		List<string> formulaSetIds = ((list == null) ? new List<string>() : list.Select((FilingTable x) => x.Id.ToString()).ToList());
		bool hasMainTableData = false;
		Guid tableId = Guid.Parse("ce2a46c6-0432-4697-9ed9-fac28493c28c");
		List<(string, string, object)> conditions = new List<(string, string, object)>();
		if ((await filingTableService.DataQueryAsync(tableId, conditions)).Any())
		{
			hasMainTableData = true;
		}
		List<FilingTable> tables = await filingTableService.GetFilingTablesAsync(Guid.Parse("d42d7a4e-a5fd-4479-b3de-780a106dad18"));
		IDataFormulaService dataFormulaService = serviceProvider.GetRequiredService<IDataFormulaService>();
		ConfigDbContext configDbContext = serviceProvider.GetRequiredService<ConfigDbContext>();
		foreach (FormulaSet formulaSet in await configDbContext.FormulaSets.ToListAsync())
		{
			if (tables.FirstOrDefault((FilingTable t) => t.Id == Guid.Parse(formulaSet.Id)) == null)
			{
				await dataFormulaService.CreateStructureAsync(formulaSet);
			}
			if (formulaSetIds.Contains(formulaSet.Id))
			{
				formulaSet.IsCreateParameterTable = true;
				configDbContext.Update(formulaSet);
			}
		}
		await configDbContext.SaveChangesAsync();
		List<RuntimeFormula> list2 = serviceProvider.GetRequiredService<RuntimeDbContext>().RuntimeFormulas.ToList();
		if (list2.Count != 0)
		{
			await dataFormulaService.CreateManyAsync(list2, hasMainTableData);
		}
	}
}
