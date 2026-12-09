using System;
using StackExchange.Redis;

namespace CMS.Framework;

public class ConnectStringRedisConnectionCreator : IRedisConnectionCreator
{
	public string ConnectString { get; }

	public ConnectStringRedisConnectionCreator(string connectString)
	{
		if (string.IsNullOrEmpty(connectString))
		{
			throw new ArgumentException("“connectString”不能为 null 或空。", "connectString");
		}
		ConnectString = connectString;
	}

	public IConnectionMultiplexer Create()
	{
		return ConnectionMultiplexer.Connect(ConnectString);
	}
}
