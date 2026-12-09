using System.Collections.Generic;
using CMS.Supervisor.Models;
using CMS.Supervisor.RemoteServices.Dtos;

namespace CMS.Supervisor.Services;

public class UpdateCheckResult
{
	public bool HasUpdate { get; }

	public AppType AppType { get; }

	public VersionInfo VersionInfo { get; }

	public List<OnlineUpdateResDto>? UpdateResults { get; }

	public bool ActualHasUpdate { get; }

	public UpdateCheckResult(bool hasUpdate, AppType appType, VersionInfo versionInfo, List<OnlineUpdateResDto>? updateResults, bool actualHasUpdate)
	{
		HasUpdate = hasUpdate;
		AppType = appType;
		UpdateResults = updateResults;
		VersionInfo = versionInfo;
		ActualHasUpdate = actualHasUpdate;
	}
}
