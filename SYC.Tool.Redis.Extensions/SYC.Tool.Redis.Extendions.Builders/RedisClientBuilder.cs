using SYC.Tool.Redis.Abstractions;
using StackExchange.Redis;

namespace SYC.Tool.Redis.Extendions.Builders;

public class RedisClientBuilder
{
	private string _endPoint = "127.0.0.1:6379";

	private int _connectRetry = 6;

	private int _connectTimeout = 1000;

	private string _clientName;

	private string _password;

	private string _user;

	private int _reconnectTime = 2000;

	public RedisClientBuilder WithIPAndPort(string ip, int port)
	{
		_endPoint = $"{ip}:{port}";
		return this;
	}

	public RedisClientBuilder WithEndpoint(string endPoint)
	{
		_endPoint = endPoint;
		return this;
	}

	public RedisClientBuilder WithConnectRetry(int connectRetry)
	{
		_connectRetry = connectRetry;
		return this;
	}

	public RedisClientBuilder WithConnectTimeout(int connectTimeout)
	{
		_connectTimeout = connectTimeout;
		return this;
	}

	public RedisClientBuilder WithClientName(string clientName)
	{
		_clientName = clientName;
		return this;
	}

	public RedisClientBuilder WithUser(string user)
	{
		_user = user;
		return this;
	}

	public RedisClientBuilder WithPassword(string password)
	{
		_password = password;
		return this;
	}

	public RedisClientBuilder WithReconnectTime(int reconnectTime)
	{
		_reconnectTime = reconnectTime;
		return this;
	}

	public IRedisClient Build()
	{
		return new RedisClient(new ConfigurationOptions
		{
			EndPoints = { _endPoint },
			ConnectRetry = _connectRetry,
			ConnectTimeout = _connectTimeout,
			ClientName = _clientName,
			Password = _password,
			User = _user,
			ReconnectRetryPolicy = new LinearRetry(_reconnectTime)
		}.ToString());
	}
}
