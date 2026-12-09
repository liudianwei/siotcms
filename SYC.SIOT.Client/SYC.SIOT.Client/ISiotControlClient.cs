using System.Collections.Generic;
using System.Threading.Tasks;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotControlClient
{
	Task<SiotInfo> GetInfoAsync();

	Task<string> PingAsync();

	Task<SiotCodeResult> AuthorizeAsync(string license);

	Task<SiotRestartCodeResult> RestartAsync();

	Task<SiotRestartStatusCodeResult> RestartStatusAsync();

	Task<SiotCodeResult> RestartVarServiceAsync();

	Task<SiotCodeResult> StopVarServiceAsync();

	Task<SiotCodeResult> StartDynamicCollectAsync(List<string> devices);

	Task<SiotCodeResult> StartDynamicCollectPartialAsync(Dictionary<string, List<string>> devices);

	Task<SiotCodeResult> StopDynamicCollectAsync(List<string> devices);

	Task<SiotCodeResult> ExitAsync();
}
