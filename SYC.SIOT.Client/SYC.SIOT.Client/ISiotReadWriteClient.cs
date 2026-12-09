using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client;

public interface ISiotReadWriteClient
{
	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value);

	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Guid traceId);

	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, string traceId);

	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Action<string> responseCapture);

	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Guid traceId, Action<string> responseCapture);

	Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, string traceId, Action<string> responseCapture);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, string traceId);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Action<string> responseCapture);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId, Action<string> responseCapture);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, string traceId, Action<string> responseCapture);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Guid traceId);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, string traceId);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Action<string> responseCapture);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Guid traceId, Action<string> responseCapture, string sessionId = null);

	Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, string traceId, Action<string> responseCapture, string sessionId = null);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, string traceId);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Action<string> responseCapture);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId, Action<string> responseCapture, string sessionId = null);

	Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, string traceId, Action<string> responseCapture, string sessionId = null);
}
