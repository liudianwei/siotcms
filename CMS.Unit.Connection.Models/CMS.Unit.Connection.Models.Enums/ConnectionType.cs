namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// 互联类型：0-None，1-数据库交互，2-Mqtt，4-Api，5-数据库连接
/// </summary>
public enum ConnectionType
{
	None = 0,
	Database = 1,
	Mqtt = 2,
	Api = 4,
	/// <summary>
	/// 数据库连接
	/// </summary>
	DBConnection = 5,
	/// <summary>
	/// OPC UA
	/// </summary>
	OpcUa = 6
}
