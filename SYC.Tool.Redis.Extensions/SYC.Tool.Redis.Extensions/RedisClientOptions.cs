namespace SYC.Tool.Redis.Extensions;

public class RedisClientOptions
{
	public string? EndPoint { get; set; }

	public string? Password { get; set; }

	public int? ConnectTimeout { get; set; }
}
