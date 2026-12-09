using System;
using System.IO;
using Ao.Lang.Runtime;
using CMS.Supervisor.Utils;
using Quartz.Util;

namespace CMS.Supervisor.Models;

public class ServerDatabaseInstallConfig
{
	public string? Path { get; set; }

	public int Port { get; set; }

	public string? DefaultUser { get; set; }

	public string? DefaultPassword { get; set; }

	public bool HadInstalled { get; set; }

	public static ServerDatabaseInstallConfig Default => new ServerDatabaseInstallConfig
	{
		Path = "D:\\",
		Port = 3306,
		DefaultUser = "root",
		DefaultPassword = "root123."
	};

	public bool IsEmpty()
	{
		if (!string.IsNullOrWhiteSpace(Path) && Port >= 1 && !string.IsNullOrWhiteSpace(DefaultUser))
		{
			return string.IsNullOrWhiteSpace(DefaultPassword);
		}
		return true;
	}

	public ServerDatabaseConfig Convert()
	{
		return new ServerDatabaseConfig
		{
			Type = ServerDatabaseType.MySQL,
			Host = "127.0.0.1",
			Port = Port,
			User = DefaultUser,
			Password = DefaultPassword
		};
	}

	public bool Validate(out string? error)
	{
		error = null;
		if (StringExtensions.IsNullOrWhiteSpace(Path))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldRequired", new object[1] { LanguageManager.Instance.Root["Server:Database:InstallPath", Array.Empty<object>()] }];
			return false;
		}
		if (!Directory.Exists(Path))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldInvalid", new object[1] { LanguageManager.Instance.Root["Server:Database:InstallPath", Array.Empty<object>()] }];
			return false;
		}
		if (StringExtensions.IsNullOrWhiteSpace(DefaultPassword))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldRequired", new object[1] { LanguageManager.Instance.Root["Server:Database:DefaultPassword", Array.Empty<object>()] }];
			return false;
		}
		if (Port <= 0)
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldRequired", new object[1] { LanguageManager.Instance.Root["Server:Database:InstallPort", Array.Empty<object>()] }];
			return false;
		}
		if (CheckHelper.PortInUse(Port))
		{
			error = LanguageManager.Instance.Root["Server:Message:PortInUse", Array.Empty<object>()];
			return false;
		}
		return true;
	}
}
