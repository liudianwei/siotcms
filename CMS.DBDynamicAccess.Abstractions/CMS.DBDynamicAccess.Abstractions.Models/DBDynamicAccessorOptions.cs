namespace CMS.DBDynamicAccess.Abstractions.Models;

public class DBDynamicAccessorOptions
{
	public DynamicAccessDatabaseType DatabaseType { get; set; }

	public string Ip { get; set; } = string.Empty;

	public int Port { get; set; }

	public string UserName { get; set; } = string.Empty;

	public string Password { get; set; } = string.Empty;

	public string DbName { get; set; } = string.Empty;

	public string Schema { get; set; } = string.Empty;

	public string DbPath { get; set; } = string.Empty;
}
