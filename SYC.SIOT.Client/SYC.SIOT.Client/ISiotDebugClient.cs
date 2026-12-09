using System.Collections.Generic;
using System.Threading.Tasks;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotDebugClient
{
	Task<SiotContentResult<Dictionary<string, List<DebugVariables>>>> GetDebugVariables(List<string> devices);

	Task<SiotContentResult<Dictionary<string, List<DebugMessage>>>> GetDebugMessages(List<string> devices);

	Task<SiotContentResult<Dictionary<string, int>>> SetDeviceConnect(Dictionary<string, int> devices);

	Task<SiotContentResult<Dictionary<string, SiotPdu>>> GetDataAcquisition(List<string> devices);

	Task<SiotContentResult<IReadOnlyList<SiotControlModel>>> GetControlMonitorDatas();

	Task<SiotContentResult<IReadOnlyList<SiotLogModel>>> GetInfoLogs();
}
