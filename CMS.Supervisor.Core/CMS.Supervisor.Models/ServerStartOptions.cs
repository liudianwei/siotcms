using System;

namespace CMS.Supervisor.Models;

public class ServerStartOptions
{
	public int Port { get; set; } = 18000;

	public bool HttpsEnabled { get; set; }

	public int HttpsPort { get; set; } = 18443;

	public string? BaseProject { get; set; }

	public bool ShowConsole { get; set; }

	public ServerDatabaseConfig DatabaseConfig => DataBaseAppliedType switch
	{
		ServerDataBaseAppliedType.BuiltInLightWeightDatabase => new ServerDatabaseConfig(), 
		ServerDataBaseAppliedType.BuiltInMySQL => MySqlInstallConfig.Convert(), 
		ServerDataBaseAppliedType.CustomDatabase => CustomDatabaseConfig, 
		_ => throw new NotSupportedException(DataBaseAppliedType?.ToString()), 
	};

	public RemoteStartOptions RemoteConfig { get; set; } = new RemoteStartOptions();

	public CloudIotDevice CloudIotDevice { get; set; } = new CloudIotDevice();

	public ServerDataBaseAppliedType? DataBaseAppliedType { get; set; }

	public ServerDatabaseInstallConfig MySqlInstallConfig { get; set; } = new ServerDatabaseInstallConfig();

	public ServerDatabaseConfig CustomDatabaseConfig { get; set; } = new ServerDatabaseConfig();

	public bool IsFirstOpen { get; set; }

	public bool IsExperienceEnvironment => DataBaseAppliedType == ServerDataBaseAppliedType.BuiltInLightWeightDatabase;

	public ServerDebugConfig VisionDebugConfig { get; set; } = new ServerDebugConfig();

	public ServerDebugConfig EditorDebugConfig { get; set; } = new ServerDebugConfig
	{
		EventDebugEnabled = true,
		ServerDebugEnabled = true
	};

	public ServerDebugConfig GetDebugConfig(RunMode runMode)
	{
		if (runMode == RunMode.Vision)
		{
			return VisionDebugConfig;
		}
		return EditorDebugConfig;
	}

	public void UpdateDebugConfig(RunMode runMode, bool? eventDebugEnabled, bool? serverDebugEnabled)
	{
		ServerDebugConfig debugConfig = GetDebugConfig(runMode);
		if (eventDebugEnabled.HasValue)
		{
			debugConfig.EventDebugEnabled = eventDebugEnabled.Value;
		}
		if (serverDebugEnabled.HasValue)
		{
			debugConfig.ServerDebugEnabled = serverDebugEnabled.Value;
		}
	}
}
