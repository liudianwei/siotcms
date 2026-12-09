using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Unit.RuntimeValue;

public interface ISiotRemote
{
	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId);
}
