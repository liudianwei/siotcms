using System.Threading.Tasks;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotTagQueryClient
{
	Task<SiotTagDeviceConnectResult> OpenDeviceConnectionAsync(SiotTagDeviceConnectConfig deviceConfig);

	Task<SiotCodeResult> CloseDeviceConnectionAsync(string deviceId);

	Task<SiotTagDeviceVarInfoResult> GetVarInfosAsync(string deviceId, string node, string tagCondition, string tagKeyWord, int? tagSkip, int? tagNum);
}
