using System.Collections.Generic;
using System.Threading;

namespace CMS.Unit.SpecialLogin;

public static class SpecialLoginManager
{
	public class LoginInfo
	{
		public string Token { get; }

		public string ClientId { get; }

		public string UserId { get; }

		public string UserName { get; }

		public LoginInfo(string token, string clientId, string userName, string userId)
		{
			Token = token;
			ClientId = clientId;
			UserName = userName;
			UserId = userId;
		}
	}

	public static readonly SemaphoreSlim Slim = new SemaphoreSlim(1);

	public static readonly Dictionary<string, LoginInfo> LoginedMap = new Dictionary<string, LoginInfo>();
}
