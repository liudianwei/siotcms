using System.Text.RegularExpressions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Utils;
using Newtonsoft.Json;

namespace CMS.Plugin.Connection.Models;

public class ConnectionItemConfigurationDTO : OpcUaConfigDto
{
	public long Id { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 验证
	/// </summary>
	public AuthenticationType? AuthenticationType { get; set; }

	/// <summary>
	/// 服务器
	/// </summary>
	public string? Server { get; set; }

	/// <summary>
	/// 端口
	/// </summary>
	public int? Port { get; set; }

	/// <summary>
	/// 数据库
	/// </summary>
	public string? Database { get; set; }

	/// <summary>
	/// 用户名
	/// </summary>
	public string? UserName { get; set; }

	/// <summary>
	/// 是否更改密码
	/// </summary>
	public bool ChangedPassword { get; set; }

	/// <summary>
	/// 密码
	/// </summary>
	public string? Password { get; set; }

	public MqttType? MqttType { get; set; }

	public string? ServerName { get; set; }

	/// <summary>
	/// 接入许可证ID
	/// </summary>
	public string? CloudDeviceId { get; set; }

	/// <summary>
	/// 原始密钥
	/// </summary>
	public string? OriginalSecret { get; set; }

	/// <summary>
	/// 推送方式：1-变化推送，2-定时推送，3-混合推送
	/// </summary>
	public PushType? PushType { get; set; }

	/// <summary>
	/// 定时推送周期
	/// </summary>
	public int? TimingPeriod { get; set; }

	/// <summary>
	/// 变化推送周期
	/// </summary>
	public int? ChangingPeriod { get; set; }

	public (bool, string?) Check(DatabaseType databaseType)
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return (false, "请填写互联名称");
		}
		switch (databaseType)
		{
		case DatabaseType.MySQL:
		case DatabaseType.PostgreSql:
			if (string.IsNullOrWhiteSpace(Server))
			{
				return (false, "请填写服务器");
			}
			if (!Port.HasValue || Port.Value < 1)
			{
				return (false, "请输入有效端口号");
			}
			if (string.IsNullOrWhiteSpace(Database))
			{
				return (false, "请输入数据库");
			}
			if (Server != Server.Trim())
			{
				return (false, "服务器输入不能包含空字符");
			}
			if (Database != Database.Trim())
			{
				return (false, "数据库输入不能包含空字符");
			}
			if (UserName != UserName.Trim())
			{
				return (false, "用户名输入不能包含空字符");
			}
			break;
		case DatabaseType.SqlServer:
			if (string.IsNullOrWhiteSpace(Database))
			{
				return (false, "请输入数据库");
			}
			if (string.IsNullOrWhiteSpace(Server))
			{
				return (false, "请填写服务器");
			}
			if (!Port.HasValue || Port.Value < 1)
			{
				return (false, "请输入有效端口号");
			}
			if (!AuthenticationType.HasValue || AuthenticationType.Value == CMS.Unit.Connection.Models.Enums.AuthenticationType.None)
			{
				return (false, "请选择验证");
			}
			if (AuthenticationType.Value == CMS.Unit.Connection.Models.Enums.AuthenticationType.SqlServer && string.IsNullOrWhiteSpace(UserName))
			{
				return (false, "请填写用户名");
			}
			if (Server != Server.Trim())
			{
				return (false, "服务器输入不能包含空字符");
			}
			if (Database != Database.Trim())
			{
				return (false, "数据库输入不能包含空字符");
			}
			if (UserName != UserName.Trim())
			{
				return (false, "用户名输入不能包含空字符");
			}
			break;
		default:
			return (false, "不支持当前数据库类型");
		}
		return (true, null);
	}

	public (bool, string?) CheckSlm()
	{
		if (!PushType.HasValue)
		{
			return (false, "请选择推送方式");
		}
		if (!TimingPeriod.HasValue || TimingPeriod.Value < 1)
		{
			return (false, "请输入有效定时推送周期");
		}
		if (!ChangingPeriod.HasValue || ChangingPeriod.Value < 1)
		{
			return (false, "请输入有效变化推送周期");
		}
		return (true, null);
	}

	public (bool, string?) CheckMqtt()
	{
		if (string.IsNullOrEmpty(ServerName))
		{
			return (false, "请填写服务器地址");
		}
		if (!IPHelper.IsDomain(ServerName) && !IPHelper.IsLocalIp(ServerName))
		{
			return (false, "服务器地址格式错误");
		}
		if (!Port.HasValue || Port.Value < 0 || Port.Value > 65535)
		{
			return (false, "请输入有效端口号");
		}
		if (string.IsNullOrEmpty(CloudDeviceId))
		{
			return (false, "请填写接入许可ID");
		}
		if (string.IsNullOrEmpty(OriginalSecret))
		{
			return (false, "请填写原始密钥");
		}
		if (!PushType.HasValue)
		{
			return (false, "请选择推送方式");
		}
		if (!TimingPeriod.HasValue || TimingPeriod.Value < 1)
		{
			return (false, "请输入有效定时推送周期");
		}
		if (!ChangingPeriod.HasValue || ChangingPeriod.Value < 1)
		{
			return (false, "请输入有效变化推送周期");
		}
		return (true, null);
	}

	public (bool, string?) CheckOpcUa()
	{
		if (!Port.HasValue || Port.Value <= 0 || Port.Value > 65535)
		{
			return (false, "请输入有效端口号");
		}
		if (!None && !Basic128Rsa15 && !Basic256 && !Basic256Sha256)
		{
			return (false, "至少勾选一条安全策略");
		}
		if (string.IsNullOrEmpty(UserName) || UserName.Length < 3 || UserName.Length > 16)
		{
			return (false, "用户名要求3-16位");
		}
		if (!string.IsNullOrEmpty(UserName) && !Regex.IsMatch(UserName, "^[a-zA-Z0-9_]+$"))
		{
			return (false, "用户名仅允许输入字母、数字、下划线");
		}
		if (string.IsNullOrEmpty(Password) || Password.Length < 6 || Password.Length > 20)
		{
			return (false, "密码要求6-20位");
		}
		if (!string.IsNullOrEmpty(Password) && !Regex.IsMatch(Password, "^[a-zA-Z0-9!@#$%^&*()_+]+$"))
		{
			return (false, "密码仅允许输入字母、数字、特殊字符");
		}
		return (true, null);
	}

	public void Update(ConnectionItem connectionItem)
	{
		connectionItem.Name = Name ?? string.Empty;
		connectionItem.AuthenticationType = AuthenticationType.GetValueOrDefault();
		connectionItem.Server = Server;
		connectionItem.Port = Port;
		connectionItem.Database = Database;
		connectionItem.UserName = UserName;
		if (ChangedPassword)
		{
			connectionItem.Password = Password;
		}
		switch (connectionItem.ConnectionType)
		{
		case ConnectionType.Mqtt:
		{
			string configParams = JsonConvert.SerializeObject(new { MqttType, ServerName, Port, CloudDeviceId, OriginalSecret, PushType, TimingPeriod, ChangingPeriod });
			connectionItem.ConfigParams = configParams;
			break;
		}
		case ConnectionType.OpcUa:
			connectionItem.ConfigParams = JsonConvert.SerializeObject(this);
			break;
		}
	}
}
