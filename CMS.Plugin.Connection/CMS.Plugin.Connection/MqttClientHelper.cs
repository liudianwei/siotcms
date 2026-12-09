using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;

namespace CMS.Plugin.Connection;

public class MqttClientHelper
{
	private const ushort DEFAULT_KEEPLIVE = 30;

	/// <summary>
	/// 重连时长设为60秒，因为是测试连接，用户会点击测试按钮，无需自动连接
	/// </summary>
	private const ushort RECONNECT_TIME = 60;

	private const ushort DEFAULT_COMMUNICATION_TIMEOUT = 1;

	private CancellationTokenSource tokenSource;

	private readonly object lockObj = new object();

	private bool connectResult;

	private IManagedMqttClient mqttClient;

	public MqttClientHelper()
	{
		mqttClient = new MqttFactory().CreateManagedMqttClient();
		mqttClient.ConnectedHandler = new MqttClientConnectedHandlerDelegate((Action<MqttClientConnectedEventArgs>)OnMqttClientConnected);
		mqttClient.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate((Action<MqttClientDisconnectedEventArgs>)OnMqttClientDisconnected);
	}

	/// <summary>
	/// 获取标准连接结果
	/// </summary>
	/// <returns></returns>
	public bool ConnectResult(string serverName, int port, string clientId, string username, string password)
	{
		ManagedMqttClientOptions options = new ManagedMqttClientOptionsBuilder().WithAutoReconnectDelay(TimeSpan.FromSeconds(60.0)).WithClientOptions(new MqttClientOptionsBuilder().WithTcpServer(serverName, port).WithCommunicationTimeout(TimeSpan.FromSeconds(1.0)).WithCredentials(username, password)
			.WithClientId(clientId)
			.WithKeepAlivePeriod(TimeSpan.FromSeconds(30.0))
			.WithCleanSession()
			.WithProtocolVersion(MqttProtocolVersion.V311)
			.Build()).Build();
		lock (lockObj)
		{
			tokenSource = new CancellationTokenSource();
			connectResult = false;
			mqttClient.StartAsync(options).Wait();
			int num = 0;
			while (!tokenSource.IsCancellationRequested)
			{
				Thread.Sleep(200);
				num++;
				if (num == 10)
				{
					break;
				}
			}
			return connectResult;
		}
	}

	/// <summary>
	/// 关闭连接
	/// </summary>
	public void Close()
	{
		if (mqttClient != null)
		{
			Task.Factory.StartNew(() =>
			{
				mqttClient.StopAsync();
			}).Wait(5000);
		}
	}

	/// <summary>
	/// 连接成功回调
	/// </summary>
	/// <param name="e"></param>
	private void OnMqttClientConnected(MqttClientConnectedEventArgs e)
	{
		connectResult = true;
		tokenSource?.Cancel();
	}

	/// <summary>
	/// 断开连接回调
	/// </summary>
	/// <param name="e"></param>
	private void OnMqttClientDisconnected(MqttClientDisconnectedEventArgs e)
	{
		connectResult = false;
		tokenSource?.Cancel();
	}

	/// <summary>
	/// 获取iotda mqtt连接结果
	/// </summary>
	/// <param name="serverName"></param>
	/// <param name="port"></param>
	/// <param name="deviceId"></param>
	/// <param name="originalSecret"></param>
	/// <param name="key"></param>
	/// <returns></returns>
	public bool ConnectResult(string serverName, int port, string deviceId, string originalSecret)
	{
		string text = DateTime.UtcNow.ToString("yyyyMMddHH");
		string clientId = deviceId + "_0_0_" + text;
		string password = HmacSHA256(originalSecret, text);
		return ConnectResult(serverName, port, clientId, deviceId, password);
	}

	/// <summary>
	/// 加密算法HmacSHA256
	/// </summary>
	/// <param name="secret"></param>
	/// <param name="signKey"></param>
	/// <returns></returns>
	private static string HmacSHA256(string secret, string signKey)
	{
		if (string.IsNullOrEmpty(secret))
		{
			return "";
		}
		string empty = string.Empty;
		using HMACSHA256 hMACSHA = new HMACSHA256(Encoding.UTF8.GetBytes(signKey));
		return ToHexString(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(secret)));
	}

	/// <summary>
	/// byte[]转16进制格式string
	/// </summary>
	/// <param name="bytes"></param>
	/// <returns></returns>
	private static string ToHexString(byte[] bytes)
	{
		string result = string.Empty;
		if (bytes != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			result = stringBuilder.ToString();
		}
		return result;
	}
}
