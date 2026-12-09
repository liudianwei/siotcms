using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.View.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Quartz;

namespace CMS.Unit.Authority.Jobs;

public class ResetLockJob : IJob
{
	private static readonly JsonSerializerSettings SettingSerializerOptions = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver()
	};

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly ILogger<ResetLockJob> _logger;

	public ResetLockJob(IServiceScopeFactory serviceScopeFactory, ILogger<ResetLockJob> logger)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_logger = logger;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		try
		{
			await ExecuteInner(scope);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "执行重置用户锁定状态的任务出现异常");
		}
	}

	private async Task ExecuteInner(IServiceScope scope)
	{
		ConfigDbContext requiredService = scope.ServiceProvider.GetRequiredService<ConfigDbContext>();
		PasswordPolicyDto passwordPolicyDto = await GetPasswordPolicy(requiredService);
		DateTime latestLockTime = DateTime.Now.AddMinutes(-passwordPolicyDto.LockPeriod);
		IUserRepository userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
		List<CMSUser> users = await EntityFrameworkQueryableExtensions.ToListAsync(from u in userRepo.AsQueryable()
			where u.Locked && u.LockTime < latestLockTime
			select u);
		if (users.Count == 0)
		{
			_logger.LogDebug("没有需要重置锁定状态的用户");
			return;
		}
		foreach (CMSUser item in users)
		{
			item.Locked = false;
			item.LockTime = null;
		}
		await userRepo.UpdateRangeAsync(users);
		_logger.LogInformation($"重置了{users.Count}个用户的锁定状态");
	}

	private async Task<PasswordPolicyDto> GetPasswordPolicy(ConfigDbContext configDbContext)
	{
		ViewSettings viewSettings = await (from x in configDbContext.Set<ViewSettings>()
			where x.Key == "passwordPolicy"
			select x).FirstOrDefaultAsync();
		if (viewSettings != null)
		{
			return JsonConvert.DeserializeObject<PasswordPolicyDto>(viewSettings.Value, SettingSerializerOptions);
		}
		return new PasswordPolicyDto();
	}
}
