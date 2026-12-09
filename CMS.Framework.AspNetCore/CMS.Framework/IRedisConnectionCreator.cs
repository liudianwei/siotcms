using StackExchange.Redis;

namespace CMS.Framework;

public interface IRedisConnectionCreator
{
	IConnectionMultiplexer Create();
}
