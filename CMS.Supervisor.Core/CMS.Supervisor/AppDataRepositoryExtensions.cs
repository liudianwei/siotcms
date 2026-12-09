using CMS.Supervisor.Models;

namespace CMS.Supervisor;

public static class AppDataRepositoryExtensions
{
	public static AppUserOptions GetAppUserOptions(this AppDataRepository repository)
	{
		return repository.GetSetting<AppUserOptions>();
	}

	public static void SaveAppUserOptions(this AppDataRepository repository, AppUserOptions options)
	{
		repository.SaveSetting(options);
	}

	public static ServerStartOptions GetServerStartOptions(this AppDataRepository repository)
	{
		ServerStartOptions setting = repository.GetSetting<ServerStartOptions>();
		if (!setting.DataBaseAppliedType.HasValue)
		{
			if (repository.GetProcessServiceOptions().Trial)
			{
				setting.DataBaseAppliedType = ServerDataBaseAppliedType.BuiltInLightWeightDatabase;
			}
			else
			{
				if (repository.GetSettingWithoutCreate<ServerStartOptions>() == null)
				{
					return new ServerStartOptions
					{
						IsFirstOpen = true,
						DataBaseAppliedType = ServerDataBaseAppliedType.BuiltInMySQL,
						CustomDatabaseConfig = ServerDatabaseConfig.DefaultMySql,
						MySqlInstallConfig = ServerDatabaseInstallConfig.Default
					};
				}
				setting.DataBaseAppliedType = ServerDataBaseAppliedType.CustomDatabase;
				ServerStartOptions_Old setting2 = repository.GetSetting<ServerStartOptions_Old>(typeof(ServerStartOptions).Name);
				setting.CustomDatabaseConfig = setting2.DatabaseConfig;
			}
		}
		return setting;
	}

	public static void SaveServerStartOptions(this AppDataRepository repository, ServerStartOptions options)
	{
		repository.SaveSetting(options);
	}

	public static ProcessServiceOptions GetProcessServiceOptions(this AppDataRepository repository)
	{
		return repository.GetSetting<ProcessServiceOptions>();
	}

	public static void SaveProcessServiceOptions(this AppDataRepository repository, ProcessServiceOptions options)
	{
		repository.SaveSetting(options);
	}

	public static AnalyzeOptions GetAnalyzeOptions(this AppDataRepository repository)
	{
		return repository.GetSetting<AnalyzeOptions>();
	}

	public static void SaveAnalyzeOptions(this AppDataRepository repository, AnalyzeOptions options)
	{
		repository.SaveSetting(options);
	}

	public static RemoteStartOptions GetRemoteStartOptions(this AppDataRepository repository)
	{
		return repository.GetSetting<RemoteStartOptions>();
	}

	public static void SaveRemoteStartOptions(this AppDataRepository repository, RemoteStartOptions options)
	{
		repository.SaveSetting(options);
	}
}
