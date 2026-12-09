using CMS.Unit.Connection.Models.Enums;

namespace CMS.Plugin.Connection.Models;

public class MqttConfigDto
{
	/// <summary>
	/// Mqtt类型
	/// </summary>
	public MqttType MqttType { get; set; }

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

	/// <summary>
	/// 服务端地址
	/// </summary>
	public string ServerName { get; set; }

	/// <summary>
	/// 端口号
	/// </summary>
	public int? Port { get; set; }

	/// <summary>
	/// 接入许可证ID
	/// </summary>
	public string CloudDeviceId { get; set; }

	/// <summary>
	/// 原始密钥
	/// </summary>
	public string OriginalSecret { get; set; }
}
