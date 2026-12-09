using System;
using System.Threading.Tasks;
using Ao.Cache;
using StackExchange.Redis;

namespace CMS.Framework.AspNetCore;

public class UserTokenService
{
	private static readonly string Header = "CMS.Core.Services.UserTokenService.UserToken";

	private readonly IDatabase database;

	public UserTokenService(IDatabase database)
	{
		this.database = database;
	}

	protected string GetKey(string userId, string token)
	{
		string[] array = token.Split('.');
		return KeyGenerator.Concat(Header, userId, array[2]);
	}

	public Task SetKeyAsync(string userId, string token, TimeSpan? expireTime)
	{
		string key = GetKey(userId, token);
		return database.StringSetAsync(key, DateTime.Now.Ticks, expireTime);
	}

	public Task<bool> KeyExistsAsync(string userId, string token)
	{
		string key = GetKey(userId, token);
		return database.KeyExistsAsync(key);
	}

	public Task<bool> KeyExpireAsync(string userId, string token, TimeSpan? expireTime)
	{
		string key = GetKey(userId, token);
		return database.KeyExpireAsync(key, expireTime);
	}

	public Task<bool> KeyDeleteAsync(string userId, string token)
	{
		string key = GetKey(userId, token);
		return database.KeyDeleteAsync(key);
	}
}
