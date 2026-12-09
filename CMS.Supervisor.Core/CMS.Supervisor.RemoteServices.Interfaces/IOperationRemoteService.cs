using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Supervisor.RemoteServices.Dtos;

namespace CMS.Supervisor.RemoteServices.Interfaces;

public interface IOperationRemoteService
{
	Task<List<OnlineUpdateResDto>> GetListBySequence(AppType appType, VersionType versionType, string? fileVersion, long patchSequence);
}
