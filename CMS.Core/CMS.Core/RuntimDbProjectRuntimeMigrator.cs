using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Core.Internals;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.Annotions;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.UnitOfWork;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models.Entities;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Core;

[ProductMigrator]
internal class RuntimDbProjectRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		using Activity activity = CoreActivity.source.CreateActivity("Upgrade", ActivityKind.Internal);
		CoreActivity.StartMigration(project.Info.Id, project.FilePath, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\RuntimDbProjectRuntimeMigrator.cs", "UpgradeAsync", 33);
		ILogger<RuntimDbProjectRuntimeMigrator> logger = serviceProvider.GetRequiredService<ILogger<RuntimDbProjectRuntimeMigrator>>();
		string[] newMigrations;
		try
		{
			RuntimeDbContext context = serviceProvider.GetRequiredService<RuntimeDbContext>();
			newMigrations = (await context.Database.GetPendingMigrationsAsync()).ToArray();
			CoreActivity.GotPendingMigrationRuntimeDb(string.Join(",", newMigrations), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\RuntimDbProjectRuntimeMigrator.cs", "UpgradeAsync", 41);
			await context.Database.MigrateAsync();
			string[] value = (await context.Database.GetAppliedMigrationsAsync()).ToArray();
			CoreActivity.AppliedMigrationRuntimeDb(string.Join(",", value), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\RuntimDbProjectRuntimeMigrator.cs", "UpgradeAsync", 44);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Runtime database migrate error:");
			CoreActivity.AppliedMigrationRuntimeDbFail(ex.ToString(), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Core\\RuntimDbProjectRuntimeMigrator.cs", "UpgradeAsync", 49);
			activity?.SetStatus(ActivityStatusCode.Error);
			return;
		}
		await CreateDefaultAccount(serviceProvider, logger);
		if (newMigrations.Any((string x) => x.EndsWith("Var_Data")))
		{
			await MigrateData_ExitValue(serviceProvider, logger);
		}
	}

	private async Task CreateDefaultAccount(IServiceProvider serviceProvider, ILogger logger)
	{
		RuntimeDbUnitOfWork uow = serviceProvider.GetRequiredService<RuntimeDbUnitOfWork>();
		try
		{
			IUserRepository userRepository = serviceProvider.GetRequiredService<IUserRepository>();
			DateTime updateTime = DateTime.Now;
			int sort = await userRepository.GetMaxSortAsync();
			await uow.BeginAsync();
			if (!(await userRepository.ExistUsernameAsync("SuperAdmin")))
			{
				CMSUser entity = new CMSUser
				{
					Id = Guid.NewGuid(),
					Name = "SuperAdmin",
					OrganizationId = Guid.Empty,
					UserName = "SuperAdmin",
					PasswordHash = "SYC888888",
					NormalizedUserName = "SuperAdmin",
					UpdateTime = updateTime,
					PasswordUpdateTime = updateTime,
					Sort = sort++
				};
				entity = await userRepository.AddAsync(entity);
				await serviceProvider.GetRequiredService<IPasswordHistoryRepository>().AddAsync(new PasswordHistory
				{
					UserId = entity.Id,
					PasswordHash = entity.PasswordHash,
					UpdateTime = updateTime
				});
			}
			if (!(await userRepository.ExistUsernameAsync("Tourist")))
			{
				CMSUser model = new CMSUser
				{
					Id = Guid.NewGuid(),
					Name = "Tourist",
					OrganizationId = Guid.Empty,
					UserName = "Tourist",
					UpdateTime = updateTime,
					NormalizedUserName = "Tourist",
					Sort = sort
				};
				await userRepository.AddOnlyAsync(model);
			}
			await uow.CommitAsync();
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Create Admin and Tourist account error");
			await uow.RollBackAsync();
		}
	}

	/// <summary>
	/// v2.4.0
	/// </summary>
	/// <returns></returns>
	private async Task MigrateData_ExitValue(IServiceProvider serviceProvider, ILogger logger)
	{
		IVarTagRepository tagRepo = serviceProvider.GetRequiredService<IVarTagRepository>();
		IVarDataRepository dataRepo = serviceProvider.GetRequiredService<IVarDataRepository>();
		List<VarTag> tagChangeds = new List<VarTag>();
		List<VarData> dataChangeds = new List<VarData>();
		foreach (VarTag tag in await tagRepo.SearchAsync((VarTag x) => (int)x.Type == 3))
		{
			try
			{
				JsonElement? config = tag.Config;
				InnerVariableConfig old = (config.HasValue ? config.GetValueOrDefault().Deserialize<InnerVariableConfig>(VariableConsts.VariableConfigSerializerOptions) : null);
				if (old != null && old.InitType == InitValueType.Exit && old.ExitValue != null)
				{
					VarData varData = await dataRepo.GetByIdAsync(tag.Id);
					if (varData == null)
					{
						varData = await dataRepo.AddAsync(new VarData
						{
							Id = tag.Id
						});
					}
					VarData varData2 = varData;
					varData2.ExitValue = old.ExitValue;
					old.ExitValue = null;
					tag.Config = JsonDocument.Parse(JsonSerializer.Serialize(old, VariableConsts.VariableConfigSerializerOptions)).RootElement;
					tagChangeds.Add(tag);
					dataChangeds.Add(varData2);
				}
			}
			catch (Exception exception)
			{
				logger.LogError(exception, "Migrate " + tag.Name + " old exit value failed");
			}
		}
		await tagRepo.UpdateRangeAsync(tagChangeds);
		await dataRepo.UpdateRangeAsync(dataChangeds);
	}
}
