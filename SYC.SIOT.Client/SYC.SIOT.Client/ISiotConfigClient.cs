using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotConfigClient
{
	Task<SiotTagDiagnosisResult> ReadTagDiagnosis(SiotTagDiagnosis addressCheck);

	Task<SiotCodeResult> WriteTagConfigAsync(IReadOnlyList<SiotTagDeviceConfig> config);

	Task<SiotContentResult<IReadOnlyList<SiotTagDeviceConfig>>> ReadTagConfigAsync();

	Task<SiotCodeResult> WriteInnerTagConfigAsync(IReadOnlyList<SiotInnerTagConfig> config);

	Task<SiotContentResult<IReadOnlyList<SiotInnerTagConfig>>> ReadInnerTagConfigAsync();

	Task<SiotCodeResult> WriteDynamicTagConfigAsync(IReadOnlyList<SiotTagConfig> variables);

	Task<SiotContentResult<IReadOnlyList<SiotProtocalFile>>> QueryProtocolsAsync();

	Task<SiotContentResult<JObject>> ReadProtocolConfigAsync();

	Task<SiotCodeResult> WriteRemoteConfigAsync(SiotRemoteConfig config);

	Task<SiotContentResult<string>> WriteRemoteConfigExtendAsync(SiotRemoteConfig config);

	Task<SiotContentResult<SiotRemoteConfig>> GetRemoteConfig();
}
