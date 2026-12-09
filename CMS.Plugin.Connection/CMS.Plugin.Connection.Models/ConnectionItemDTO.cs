using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Utils;

namespace CMS.Plugin.Connection.Models;

public class ConnectionItemDTO
{
	/// <summary>
	/// 命名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 互联类型: None = 0, 1-数据库交互，2-Mqtt，4-Api，5-数据库连接
	/// </summary>
	public ConnectionType? ConnectionType { get; set; }

	/// <summary>
	/// 数据库类型: None = 0, MySQL = 1, Sqlite = 2, SqlServer = 3, PostgreSql = 4
	/// </summary>
	public DatabaseType? DatabaseType { get; set; }

	/// <summary>
	/// 验证: None = 0, SqlServer验证 = 1, Windows验证 = 2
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
	/// 数据库\初始数据库
	/// </summary>
	public string? Database { get; set; }

	/// <summary>
	/// 数据库文件
	/// </summary>
	public string? DatabasePath { get; set; }

	/// <summary>
	/// 用户名
	/// </summary>
	public string? UserName { get; set; }

	/// <summary>
	/// 密码
	/// </summary>
	public string? Password { get; set; }

	public MqttType? MqttType { get; set; }

	/// <summary>
	/// 服务端地址
	/// </summary>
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

	public (bool, string?) Check()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return (false, "请填写互联名称");
		}
		if (!ConnectionType.HasValue || ConnectionType.Value == CMS.Unit.Connection.Models.Enums.ConnectionType.None)
		{
			return (false, "请选择互联类型");
		}
		switch (ConnectionType.Value)
		{
		case CMS.Unit.Connection.Models.Enums.ConnectionType.Database:
		case CMS.Unit.Connection.Models.Enums.ConnectionType.DBConnection:
			if (!DatabaseType.HasValue || DatabaseType.Value == CMS.Unit.Connection.Models.Enums.DatabaseType.None)
			{
				return (false, "请选择数据库类型");
			}
			switch (DatabaseType.Value)
			{
			case CMS.Unit.Connection.Models.Enums.DatabaseType.MySQL:
			case CMS.Unit.Connection.Models.Enums.DatabaseType.PostgreSql:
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
			case CMS.Unit.Connection.Models.Enums.DatabaseType.Sqlite:
				if (string.IsNullOrWhiteSpace(DatabasePath))
				{
					return (false, "请选择数据库文件");
				}
				break;
			case CMS.Unit.Connection.Models.Enums.DatabaseType.SqlServer:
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
			break;
		case CMS.Unit.Connection.Models.Enums.ConnectionType.Mqtt:
		{
			MqttType? mqttType = MqttType;
			if (mqttType.HasValue && mqttType == CMS.Unit.Connection.Models.Enums.MqttType.Slm)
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
				break;
			}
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
			break;
		}
		}
		return (true, null);
	}
}
