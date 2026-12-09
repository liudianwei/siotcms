namespace CMS.Supervisor.Models;

public class ServerDatabaseConfig
{
	public ServerDatabaseType Type { get; set; }

	public string? Host { get; set; }

	public int Port { get; set; }

	public string? User { get; set; }

	public string? Password { get; set; }

	public static ServerDatabaseConfig DefaultMySql => new ServerDatabaseConfig
	{
		Type = ServerDatabaseType.MySQL,
		Host = "127.0.0.1",
		Port = 3306
	};

	public static ServerDatabaseConfig DefaultSqlServer => new ServerDatabaseConfig
	{
		Type = ServerDatabaseType.SQLServer,
		Host = "127.0.0.1",
		Port = 1433
	};

	public static ServerDatabaseConfig DefaultPostgresql => new ServerDatabaseConfig
	{
		Type = ServerDatabaseType.PostgreSQL,
		Host = "127.0.0.1",
		Port = 5432
	};

	public bool IsEmpty()
	{
		if (string.IsNullOrWhiteSpace(Host))
		{
			return string.IsNullOrWhiteSpace(User);
		}
		return false;
	}

	public ServerDatabaseConfig GetDefault()
	{
		return Type switch
		{
			ServerDatabaseType.MySQL => DefaultMySql, 
			ServerDatabaseType.SQLServer => DefaultSqlServer, 
			ServerDatabaseType.PostgreSQL => DefaultPostgresql, 
			_ => new ServerDatabaseConfig(), 
		};
	}

	public void CopyFrom(ServerDatabaseConfig config)
	{
		Type = config.Type;
		Host = config.Host;
		User = config.User;
		Password = config.Password;
		Port = config.Port;
	}
}
