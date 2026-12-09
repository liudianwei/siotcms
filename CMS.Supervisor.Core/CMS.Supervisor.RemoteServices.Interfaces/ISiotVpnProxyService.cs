using System.Threading.Tasks;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.RemoteServices.Interfaces;

public interface ISiotVpnProxyService
{
	Task<bool> GetConnectStatusAsync();

	Task<bool> UpdateRemoteStatusAsync(bool status);

	Task<(bool, string?)> UpdateRemoteConfigAsync(bool enable, RemoteStartOptions? config = null);
}
