using System.Collections.Generic;
using System.Threading.Tasks;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotSubscribeClient
{
	Task<SiotReadWriteResult<IDictionary<string, SioSubscribeCodeResult>>> SubscribeAsync(string url, IEnumerable<string> tagNames);
}
