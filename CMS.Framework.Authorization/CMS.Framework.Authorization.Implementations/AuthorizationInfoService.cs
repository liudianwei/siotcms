using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models;
using CMS.Framework.Authorization.Validators;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Authorization;
using SYC.Authorization.Models;
using SYC.SuperDog;

namespace CMS.Framework.Authorization.Implementations;

public sealed class AuthorizationInfoService : IAuthorizationInfoService
{
	private readonly ILogger<AuthorizationInfoService> _logger;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly LanguageManager _languageManager;

	private CMSv2LicenseInfo? _licenseInfo;

	private ConcurrentDictionary<IPAddress, VisitInfo> _visitors;

	private ConcurrentDictionary<string, DateTime> _trials;

	private Timer? _expireMonitor;

	private Timer? _trialMonitor;

	private Timer? _dogMonitor;

	private ConcurrentDictionary<string, bool> _servicesWithAuthRequired;

	private ConcurrentDictionary<string, bool> _servicesWithAllowBaseAuth;

	public AuthorizationType Type { get; private set; }

	public AuthorizationStatus Status { get; private set; }

	public IneffectiveType IneffectiveType { get; private set; }

	public string? SecretKey { get; private set; }

	public string SerialNumber => _licenseInfo?.SerialNumber ?? string.Empty;

	public string Manufacturer => _licenseInfo?.Manufacturer ?? string.Empty;

	public bool IsPermanent => _licenseInfo?.IsPermanent ?? false;

	public DateTime ExpiredTime => _licenseInfo?.ExpiredTime.Date.AddDays(1.0) ?? DateTime.MinValue;

	public DateTime OriginalExpiredTime => _licenseInfo?.ExpiredTime.Date ?? DateTime.MinValue;

	public OSTypes SystemLimit => _licenseInfo?.SystemLimit ?? OSTypes.All;

	public ulong? ClientLimit
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return _licenseInfo?.ClientLimit;
			}
			return 2uL;
		}
	}

	public ulong? TagLimit
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return _licenseInfo?.TagLimit;
			}
			return 2000uL;
		}
	}

	public ulong? TunnelLimit
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return _licenseInfo?.TunnelLimit;
			}
			return 12uL;
		}
	}

	public string[] Protocols
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return (_licenseInfo?.Protocols ?? Array.Empty<string>()).Concat(AuthorizationConsts.FreeProtocols.Keys).Distinct().ToArray();
			}
			return AuthorizationConsts.FreeProtocols.Keys.ToArray();
		}
	}

	public string[] Components
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return (_licenseInfo?.Components ?? Array.Empty<string>()).Concat(AuthorizationConsts.FreeComponents.Keys).Distinct().ToArray();
			}
			return AuthorizationConsts.FreeComponents.Keys.ToArray();
		}
	}

	public string[] Services
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				List<string> list = _licenseInfo?.Services.ToList() ?? new List<string>();
				foreach (string key in _servicesWithAuthRequired.Keys)
				{
					if (_servicesWithAuthRequired.TryGetValue(key, out var value) && !value)
					{
						list.Add(key);
					}
				}
				foreach (string key2 in _servicesWithAllowBaseAuth.Keys)
				{
					if (_servicesWithAllowBaseAuth.TryGetValue(key2, out var value2) & value2)
					{
						list.Add(key2);
					}
				}
				return list.Distinct().ToArray();
			}
			return (_licenseInfo?.Services.ToList() ?? new List<string>()).Concat(_servicesWithAuthRequired.Keys).Distinct().ToArray();
		}
	}

	public IReadOnlyDictionary<string, string> ExtendedAttributes
	{
		get
		{
			if (Status == AuthorizationStatus.Active)
			{
				return _licenseInfo?.ExtendedAttributes ?? new Dictionary<string, string>();
			}
			return new Dictionary<string, string>();
		}
	}

	public DateTime StartupTime { get; init; }

	public TimeSpan StartupDuration => DateTime.Now - StartupTime;

	public IPAddress? LocalIpAddress { get; init; }

	public IReadOnlyCollection<IPAddress> AccessibleIps
	{
		get
		{
			if (!ClientLimit.HasValue)
			{
				return _visitors.Keys.ToArray();
			}
			if (int.TryParse(ClientLimit.ToString(), out var result))
			{
				return (from o in _visitors.ToArray()
					orderby o.Value.VisitTime
					select o.Key).Take(result).ToArray();
			}
			return new IPAddress[0];
		}
	}

	public AuthorizationInfoService(ILogger<AuthorizationInfoService> logger, IServiceScopeFactory serviceScopeFactory, LanguageManager languageManager)
	{
		_logger = logger;
		_serviceScopeFactory = serviceScopeFactory;
		_languageManager = languageManager;
		StartupTime = DateTime.Now;
		_visitors = new ConcurrentDictionary<IPAddress, VisitInfo>();
		_trials = new ConcurrentDictionary<string, DateTime>();
		_servicesWithAuthRequired = new ConcurrentDictionary<string, bool>();
		_servicesWithAllowBaseAuth = new ConcurrentDictionary<string, bool>();
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.IP);
			socket.Connect("8.8.8.8", 65530);
			LocalIpAddress = (socket.LocalEndPoint as IPEndPoint)?.Address.MapToIPv6();
		}
		catch
		{
		}
	}

	public (bool, string) Authorize(LocalLicense customLicense = null, bool force = false)
	{
		return (true, "success");
	}

	public void AddService(string serviceKey, bool authRequired, bool allowBaseAuth)
	{
		_servicesWithAuthRequired.AddOrUpdate(serviceKey, authRequired, (string k, bool v) => v);
		_servicesWithAllowBaseAuth.AddOrUpdate(serviceKey, allowBaseAuth, (string k, bool v) => v);
	}

	public void Access(IPAddress ipAddress, VisitType visitType)
	{
		_visitors.AddOrUpdate(MapToIPv6(ipAddress), new VisitInfo(visitType, DateTime.Now.Ticks), (IPAddress k, VisitInfo v) => ((int)visitType > (int)v.VisitType) ? new VisitInfo(visitType, DateTime.Now.Ticks) : v);
	}

	public void Offline(IPAddress ipAddress, VisitType visitType)
	{
		_visitors.TryRemove(new KeyValuePair<IPAddress, VisitInfo>(MapToIPv6(ipAddress), new VisitInfo(visitType, 0L)));
	}

	public bool IsAccessible(IPAddress ipAddress)
	{
		return AccessibleIps.Contains(MapToIPv6(ipAddress));
	}

	public void PushToTrialEvent(string trialKey, TimeSpan period)
	{
		DateTime dtEnd = DateTime.Now.Add(period);
		_trials.AddOrUpdate(trialKey, dtEnd, (string _, DateTime _) => dtEnd);
	}

	public void RemoveTrialEvent(string trialKey)
	{
		_trials.TryRemove(trialKey, out var _);
	}

	private void Reset()
	{
		_licenseInfo = null;
		_visitors.Clear();
		_trials.Clear();
		_expireMonitor?.Dispose();
		_expireMonitor = null;
		_trialMonitor?.Dispose();
		_trialMonitor = null;
		_dogMonitor?.Dispose();
		_dogMonitor = null;
		Type = AuthorizationType.None;
		Status = AuthorizationStatus.Inactive;
	}

	private (bool, string?, AuthorizationStatus, IneffectiveType, AuthorizationType, string?, CMSv2LicenseInfo?) LicenseLoading(LocalLicense? customLicense = null)
	{
		try
		{
			LocalLicense localLicense = null;
			if (customLicense == null)
			{
				if (!File.Exists(AuthorizationConsts.AuthLicenseFilePath))
				{
					return (false, _languageManager.Root["CmsV2Authorization:Unauthorized", Array.Empty<object>()], AuthorizationStatus.Inactive, IneffectiveType.None, AuthorizationType.None, null, null);
				}
				localLicense = JsonSerializer.Deserialize<LocalLicense>(File.ReadAllText(AuthorizationConsts.AuthLicenseFilePath, Encoding.UTF8), new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
			}
			else
			{
				localLicense = customLicense;
			}
			if (localLicense == null || localLicense.AuthorizationType == AuthorizationType.None)
			{
				return (false, _languageManager.Root["CmsV2Authorization:InvalidAuthorization", Array.Empty<object>()], AuthorizationStatus.Inactive, IneffectiveType.None, AuthorizationType.None, null, null);
			}
			if (localLicense.AuthorizationType == AuthorizationType.Dongle && localLicense.LicenseContent == null)
			{
				bool flag = EncryptedDog.CheckEncryptedDogStatus();
				AuthorizationStatus item = (flag ? AuthorizationStatus.PendingUpdated : AuthorizationStatus.Ineffective);
				IneffectiveType item2 = ((!flag) ? IneffectiveType.DongleFailure : IneffectiveType.None);
				return (true, null, item, item2, localLicense.AuthorizationType, null, new CMSv2LicenseInfo
				{
					SerialNumber = (localLicense.DongleSn ?? string.Empty)
				});
			}
			if (string.IsNullOrWhiteSpace(localLicense.LicenseContent))
			{
				return (false, _languageManager.Root["CmsV2Authorization:InvalidAuthorization", Array.Empty<object>()], AuthorizationStatus.Inactive, IneffectiveType.None, AuthorizationType.None, null, null);
			}
			CMSv2LicenseInfo cMSv2LicenseInfo = null;
			try
			{
				string json = License.Verify(localLicense.LicenseContent ?? string.Empty, "MIIBCgKCAQEA38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1QIDAQAB");
				if (localLicense.FileLicenseVersion == FileLicenseVersion.V1)
				{
					CMSv1LicenseInfo cMSv1LicenseInfo = JsonSerializer.Deserialize<CMSv1LicenseInfo>(json, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});
					cMSv2LicenseInfo = ((cMSv1LicenseInfo == null) ? null : new CMSv2LicenseInfo(cMSv1LicenseInfo));
				}
				else
				{
					cMSv2LicenseInfo = JsonSerializer.Deserialize<CMSv2LicenseInfo>(json, new JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "License content parse error: {Content}", localLicense.LicenseContent);
			}
			if (cMSv2LicenseInfo == null)
			{
				return (false, _languageManager.Root["CmsV2Authorization:AuthenticationFailed", Array.Empty<object>()], AuthorizationStatus.Inactive, IneffectiveType.None, AuthorizationType.None, null, null);
			}
			bool flag2 = true;
			AuthorizationStatus authorizationStatus = AuthorizationStatus.Active;
			IneffectiveType ineffectiveType = IneffectiveType.None;
			string errorMsg = string.Empty;
			using (IServiceScope serviceScope = _serviceScopeFactory.CreateScope())
			{
				foreach (IValidator service in serviceScope.ServiceProvider.GetServices<IValidator>())
				{
					flag2 = flag2 && service.Validate(cMSv2LicenseInfo, localLicense.AuthorizationType, ref authorizationStatus, ref ineffectiveType, ref errorMsg);
					if (!flag2)
					{
						break;
					}
				}
			}
			return (flag2, errorMsg, authorizationStatus, ineffectiveType, localLicense.AuthorizationType, localLicense.SecretKey, cMSv2LicenseInfo);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, null);
			return (false, ex.ToString(), AuthorizationStatus.Inactive, IneffectiveType.None, AuthorizationType.None, null, null);
		}
	}

	private void ExpireMonitorCallback(object? state)
	{
		Dictionary<string, Exception> dicError = new Dictionary<string, Exception>();
		try
		{
			DateTime now = DateTime.Now;
			if (now < ExpiredTime)
			{
				TimeSpan timeSpan = (ExpiredTime - now).Add(TimeSpan.FromSeconds(1.0));
				if (timeSpan < TimeSpan.Zero)
				{
					timeSpan = TimeSpan.Zero;
				}
				if (timeSpan > TimeSpan.FromMilliseconds(4294967294.0))
				{
					timeSpan = TimeSpan.FromMilliseconds(4294967294.0);
				}
				_expireMonitor?.Change(timeSpan, TimeSpan.FromMilliseconds(4294967294.0));
			}
			else
			{
				_dogMonitor?.Dispose();
				_dogMonitor = null;
				Status = AuthorizationStatus.Terminal;
				ExecAuthorizeFailed(ref dicError);
				_expireMonitor?.Dispose();
				_expireMonitor = null;
				_logger.LogInformation($"【授权】过期: {ExpiredTime:yyyy-MM-dd HH:mm:ss}");
			}
		}
		catch (Exception value)
		{
			dicError["ExpireMonitorCallback"] = value;
		}
		finally
		{
			if (dicError.Any())
			{
				_logger.LogError(string.Join(", ", dicError.Select((KeyValuePair<string, Exception> kv) =>
				{
					string[] array = new string[2];
					KeyValuePair<string, Exception> keyValuePair = kv;
					array[0] = keyValuePair.Key;
					keyValuePair = kv;
					array[1] = keyValuePair.Value.Message;
					return string.Join(':', array);
				})));
			}
		}
	}

	private void TrialMonitorCallback(object? state)
	{
		Dictionary<string, Exception> dicError = new Dictionary<string, Exception>();
		try
		{
			List<KeyValuePair<string, DateTime>> list = _trials.Where((KeyValuePair<string, DateTime> o) => o.Value <= DateTime.Now).ToList();
			if (!list.Any())
			{
				return;
			}
			ExecTrialExpired(list.Select((KeyValuePair<string, DateTime> o) => o.Key), ref dicError);
			foreach (KeyValuePair<string, DateTime> item in list)
			{
				_trials.TryRemove(item);
			}
			_logger.LogInformation("【授权】试用过期: " + string.Join(", ", list.Select((KeyValuePair<string, DateTime> o) => o.Key)));
		}
		catch (Exception value)
		{
			dicError["TrialMonitorCallback"] = value;
		}
		finally
		{
			if (dicError.Any())
			{
				_logger.LogError(string.Join(", ", dicError.Select((KeyValuePair<string, Exception> kv) =>
				{
					string[] array = new string[2];
					KeyValuePair<string, Exception> keyValuePair = kv;
					array[0] = keyValuePair.Key;
					keyValuePair = kv;
					array[1] = keyValuePair.Value.Message;
					return string.Join(':', array);
				})));
			}
			_trialMonitor?.Change(AuthorizationConsts.TrialCheckInterval, TimeSpan.FromMilliseconds(4294967294.0));
		}
	}

	private void DogMonitorCallback(object? state)
	{
		Dictionary<string, Exception> dicError = new Dictionary<string, Exception>();
		try
		{
			if (Status == AuthorizationStatus.Active || Status == AuthorizationStatus.PendingUpdated)
			{
				bool flag = EncryptedDog.CheckEncryptedDogStatus();
				if (!flag || string.IsNullOrWhiteSpace(SerialNumber) || !SerialNumber.Equals(EncryptedDog.GetEncryptedDogContent()?.SN))
				{
					_expireMonitor?.Dispose();
					_expireMonitor = null;
					Status = AuthorizationStatus.Ineffective;
					IneffectiveType = ((!flag) ? IneffectiveType.DongleFailure : IneffectiveType.SnMismatch);
					ExecAuthorizeFailed(ref dicError);
					_logger.LogInformation("【授权】电子狗失效");
				}
			}
			else if (Status == AuthorizationStatus.Ineffective && EncryptedDog.CheckEncryptedDogStatus())
			{
				Authorize();
			}
		}
		catch (Exception value)
		{
			dicError["TrialMonitorCallback"] = value;
		}
		finally
		{
			if (dicError.Any())
			{
				_logger.LogError(string.Join(", ", dicError.Select((KeyValuePair<string, Exception> kv) =>
				{
					string[] array = new string[2];
					KeyValuePair<string, Exception> keyValuePair = kv;
					array[0] = keyValuePair.Key;
					keyValuePair = kv;
					array[1] = keyValuePair.Value.Message;
					return string.Join(':', array);
				})));
			}
		}
	}

	private void ExecAuthorizeSucceed(ref Dictionary<string, Exception> dicError)
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		foreach (IAuthorizationSubscriber service in serviceScope.ServiceProvider.GetServices<IAuthorizationSubscriber>())
		{
			try
			{
				service.AuthorizeSucceed(this);
			}
			catch (Exception value)
			{
				dicError[service.SubscriberName] = value;
			}
		}
	}

	private void ExecAuthorizeFailed(ref Dictionary<string, Exception> dicError)
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		foreach (IAuthorizationSubscriber service in serviceScope.ServiceProvider.GetServices<IAuthorizationSubscriber>())
		{
			try
			{
				service.AuthorizeFailed(this);
			}
			catch (Exception value)
			{
				dicError[service.SubscriberName] = value;
			}
		}
	}

	private void ExecTrialExpired(IEnumerable<string> trialKeys, ref Dictionary<string, Exception> dicError)
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		foreach (IAuthorizationSubscriber service in serviceScope.ServiceProvider.GetServices<IAuthorizationSubscriber>())
		{
			try
			{
				service.TrialExpired(trialKeys, this);
			}
			catch (Exception value)
			{
				dicError[service.SubscriberName] = value;
			}
		}
	}

	private IPAddress MapToIPv6(IPAddress ipAddress)
	{
		IPAddress iPAddress = ipAddress.MapToIPv6();
		if (!IPAddress.IsLoopback(iPAddress) && !iPAddress.Equals(LocalIpAddress))
		{
			return iPAddress;
		}
		return IPAddress.IPv6Loopback;
	}
}
