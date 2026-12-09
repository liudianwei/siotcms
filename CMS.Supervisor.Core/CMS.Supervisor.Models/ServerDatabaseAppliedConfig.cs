namespace CMS.Supervisor.Models;

public class ServerDatabaseAppliedConfig
{
	public ServerDataBaseAppliedType Type { get; set; }

	public ServerDatabaseConfig DbConfig { get; set; } = new ServerDatabaseConfig();

	public ServerDatabaseInstallConfig MySqlInstallConfig { get; set; } = new ServerDatabaseInstallConfig();
}
