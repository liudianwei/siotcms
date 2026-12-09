using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;
using SYC.Tool.Redis.Abstractions;

namespace CMS.Core.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class RedisController : ControllerBase
{
	private readonly ISiotClient _siotAPI;

	private readonly IRedisClient _redisClient;

	public RedisController(IRedisClient redisClient, ISiotClient siotAPI)
	{
		_redisClient = redisClient;
		_siotAPI = siotAPI;
	}

	[HttpGet]
	public async Task<bool> Set(string key, string value)
	{
		return await _redisClient.Set(key, value);
	}

	[HttpGet]
	public async Task<string?> Get(string key)
	{
		return await _redisClient.Get(key);
	}

	[HttpGet]
	public async Task<IActionResult> HGet(string key, string field)
	{
		return Ok(await _redisClient.HGet(key, field));
	}

	[HttpGet]
	public async Task<IActionResult> HGetAll(string key)
	{
		return Ok(await _redisClient.HGetAll(key));
	}

	[HttpGet]
	public async Task<bool> SetSIOT(string key, string value)
	{
		return (await _siotAPI.WriteTagAsync(key, value)).Content == SiotTagDataQuality.Good;
	}

	[HttpGet]
	public async Task<string?> GetSIOT(string key)
	{
		return (await _siotAPI.ReadTagAsync(key))?.Content?.Data;
	}
}
