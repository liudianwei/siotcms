using System;
using System.Collections.Generic;
using System.Net;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models;
using SYC.Authorization.Models;

namespace CMS.Framework.Authorization;

public interface IAuthorizationInfoService
{
	AuthorizationType Type { get; }

	AuthorizationStatus Status { get; }

	IneffectiveType IneffectiveType { get; }

	string? SecretKey { get; }

	string SerialNumber { get; }

	string Manufacturer { get; }

	bool IsPermanent { get; }

	DateTime ExpiredTime { get; }

	DateTime OriginalExpiredTime { get; }

	OSTypes SystemLimit { get; }

	ulong? ClientLimit { get; }

	ulong? TagLimit { get; }

	ulong? TunnelLimit { get; }

	string[] Protocols { get; }

	string[] Components { get; }

	string[] Services { get; }

	IReadOnlyDictionary<string, string> ExtendedAttributes { get; }

	DateTime StartupTime { get; }

	TimeSpan StartupDuration { get; }

	IPAddress? LocalIpAddress { get; }

	IReadOnlyCollection<IPAddress> AccessibleIps { get; }

	(bool, string?) Authorize(LocalLicense? customLicense = null, bool force = false);

	void AddService(string serviceKey, bool authRequired, bool allowBaseAuth);

	void Access(IPAddress ipAddress, VisitType visitType);

	void Offline(IPAddress ipAddress, VisitType visitType);

	bool IsAccessible(IPAddress ipAddress);

	void PushToTrialEvent(string trialKey, TimeSpan period);

	void RemoveTrialEvent(string trialKey);
}
