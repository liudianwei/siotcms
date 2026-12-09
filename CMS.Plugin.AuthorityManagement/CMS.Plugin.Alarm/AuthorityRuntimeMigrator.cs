using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Repository.Abstracstions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Alarm;

/// <summary>
/// 权限模块工程运行时迁移器
/// </summary>
public class AuthorityRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await UpgradePassword(serviceProvider);
	}

	/// <summary>
	/// V2.23版本，升级密码相关标志及初始化密码历史记录
	/// </summary>
	/// <param name="serviceProvider"></param>
	private async Task UpgradePassword(IServiceProvider serviceProvider)
	{
		IPasswordHistoryRepository passwordHistoryRepository = serviceProvider.GetRequiredService<IPasswordHistoryRepository>();
		if ((await passwordHistoryRepository.GetAllAsync()).Any())
		{
			return;
		}
		IUserRepository userRepository = serviceProvider.GetRequiredService<IUserRepository>();
		IEnumerable<CMSUser> enumerable = await userRepository.GetAllAsync();
		List<PasswordHistory> passwordHistories = new List<PasswordHistory>();
		foreach (CMSUser item in enumerable)
		{
			item.HasUpdatePassword = true;
			item.PasswordUpdateTime = item.UpdateTime;
			if (!string.IsNullOrEmpty(item.PasswordHash))
			{
				passwordHistories.Add(new PasswordHistory
				{
					UserId = item.Id,
					PasswordHash = item.PasswordHash,
					UpdateTime = item.PasswordUpdateTime.Value
				});
			}
		}
		await userRepository.UpdateRangeAsync(enumerable);
		await passwordHistoryRepository.AddRangeAsync(passwordHistories);
	}
}
