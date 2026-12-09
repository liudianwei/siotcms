using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using SYC.SIOT.Client.Http.Dtos;
using SYC.SIOT.Client.Http.RequestProvider;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http;

public class HttpSiotClient : ISiotConfigClient, ISiotControlClient, ISiotClient, ISiotReadWriteClient, ISiotDebugClient, ISiotSubscribeClient, ISiotTagQueryClient
{
	private readonly SiotHttpApiVersion _apiVersion;

	private readonly IHttpRequestProvider _requestProvider;

	private readonly ISiotClientLogger _logger;

	private readonly JsonSerializerSettings _defaultJsonSettings;

	public async Task<SiotContentResult<IReadOnlyList<SiotInnerTagConfig>>> ReadInnerTagConfigAsync()
	{
		ReadInnerTagConfigResponse readInnerTagConfigResponse = await PostRequestAsync<ReadInnerTagConfigResponse>("/v1/siot/base/innervariable/config/read");
		return new SiotContentResult<IReadOnlyList<SiotInnerTagConfig>>
		{
			Code = readInnerTagConfigResponse.Code,
			Content = readInnerTagConfigResponse.InnerParams
		};
	}

	public async Task<SiotContentResult<IReadOnlyList<SiotTagDeviceConfig>>> ReadTagConfigAsync()
	{
		ReadTagConfigResponse readTagConfigResponse = await PostRequestAsync<ReadTagConfigResponse>("/v1/siot/base/config/read");
		return new SiotContentResult<IReadOnlyList<SiotTagDeviceConfig>>
		{
			Code = readTagConfigResponse.Code,
			Content = readTagConfigResponse.DeviceParams
		};
	}

	public async Task<SiotCodeResult> WriteInnerTagConfigAsync(IReadOnlyList<SiotInnerTagConfig> config)
	{
		return (await PostRequestAsync<WriteInnerTagConfigRequest, CodeResponse<SiotCodeResult>>("/v1/siot/base/innervariable/config/write", new WriteInnerTagConfigRequest(config))).Code;
	}

	public async Task<SiotCodeResult> WriteTagConfigAsync(IReadOnlyList<SiotTagDeviceConfig> config)
	{
		return (await PostRequestAsync<WriteTagConfigRequest, CodeResponse<SiotCodeResult>>("/v1/siot/base/config/write", new WriteTagConfigRequest(config))).Code;
	}

	public async Task<SiotCodeResult> WriteDynamicTagConfigAsync(IReadOnlyList<SiotTagConfig> variables)
	{
		return (await PostRequestAsync<WriteDynamicTagConfigRequest, CodeResponse<SiotCodeResult>>("/v1/siot/dynamicread/setvariable", new WriteDynamicTagConfigRequest(variables))).Code;
	}

	public async Task<SiotContentResult<IReadOnlyList<SiotProtocalFile>>> QueryProtocolsAsync()
	{
		SiotProtocalQuery siotProtocalQuery = await PostRequestAsync<SiotProtocalQuery>("/v1/siot/base/protocol/query");
		return new SiotContentResult<IReadOnlyList<SiotProtocalFile>>
		{
			Code = siotProtocalQuery.Code,
			Content = siotProtocalQuery.files
		};
	}

	public async Task<SiotContentResult<JObject>> ReadProtocolConfigAsync()
	{
		SiotProtocalDetail siotProtocalDetail = await PostRequestAsync<SiotProtocalDetail>("/v1/siot/base/protocol/read");
		return new SiotContentResult<JObject>
		{
			Code = siotProtocalDetail.Code,
			Content = siotProtocalDetail.file
		};
	}

	public async Task<SiotCodeResult> WriteRemoteConfigAsync(SiotRemoteConfig config)
	{
		return (await WriteRemoteConfigExtendAsync(config)).Code;
	}

	public async Task<SiotContentResult<string>> WriteRemoteConfigExtendAsync(SiotRemoteConfig config)
	{
		MessageResponse<SiotCodeResult> messageResponse = await PostRequestAsync<WriteSiotRemoteConfigRequest, MessageResponse<SiotCodeResult>>("/v1/siot/remote/config/write", new WriteSiotRemoteConfigRequest(config));
		return new SiotContentResult<string>
		{
			Code = messageResponse.Code,
			Content = messageResponse.Message
		};
	}

	public async Task<SiotContentResult<SiotRemoteConfig>> GetRemoteConfig()
	{
		ReadSiotRemoteConfigResponse readSiotRemoteConfigResponse = await PostRequestAsync<ReadSiotRemoteConfigResponse>("/v1/siot/remote/config/read");
		return new SiotContentResult<SiotRemoteConfig>
		{
			Code = readSiotRemoteConfigResponse.Code,
			Content = readSiotRemoteConfigResponse.ScmsRemote
		};
	}

	public async Task<SiotTagDiagnosisResult> ReadTagDiagnosis(SiotTagDiagnosis addressCheck)
	{
		return await PostRequestAsync<SiotTagDiagnosis, SiotTagDiagnosisResult>("/v1/siot/autodiagnosis/addresscfg", addressCheck);
	}

	public async Task<SiotCodeResult> AuthorizeAsync(string license)
	{
		return (await PostRequestAsync<AuthRequest, CodeCmdResponse<SiotCodeResult>>("/v1/siot/base/auth", new AuthRequest(license))).Code;
	}

	public async Task<SiotCodeResult> ExitAsync()
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/cms/control/exit")).Code;
	}

	public async Task<SiotInfo> GetInfoAsync()
	{
		InfoResponse infoResponse = await PostRequestAsync<CmdRequest, InfoResponse>("/v1/siot/base/info", CreateCmdRequest("info"));
		return new SiotInfo
		{
			SN = infoResponse.GetewaySN,
			IP = infoResponse.GatewayIP,
			Version = infoResponse.SoftwareVersion,
			AuthPermanent = (infoResponse.AuthPermanent == 1),
			AuthTime = (string.IsNullOrEmpty(infoResponse.AuthTime) ? DateTime.MinValue : DateTime.ParseExact(infoResponse.AuthTime, "yyyyMMddHHmmss", null)),
			AuthValue = infoResponse.AuthValue
		};
	}

	public async Task<string> PingAsync()
	{
		return (await PostRequestAsync<CmdRequest, PingResponse>("/v1/siot/base/heartbeat", CreateCmdRequest("heartbeat"))).Time;
	}

	public async Task<SiotRestartCodeResult> RestartAsync()
	{
		return (await PostRequestAsync<CmdRequest, RestartResponse>("/v1/siot/base/restart", CreateCmdRequest("restart"))).Code;
	}

	public async Task<SiotRestartStatusCodeResult> RestartStatusAsync()
	{
		return (await PostRequestAsync<CmdRequest, RestartStatusResponse>("/v1/siot/base/restart", CreateCmdRequest("status"))).Code;
	}

	public async Task<SiotCodeResult> RestartVarServiceAsync()
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/varservice/restart", CreateCmdRequest("restart"))).Code;
	}

	public async Task<SiotCodeResult> StopVarServiceAsync()
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/varservice/stop", CreateCmdRequest("stop"))).Code;
	}

	public async Task<SiotCodeResult> StartDynamicCollectAsync(List<string> devices)
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/dynamicread/start", new { devices })).Code;
	}

	public async Task<SiotCodeResult> StartDynamicCollectPartialAsync(Dictionary<string, List<string>> devices)
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/dynamicread/startpartial", new { devices })).Code;
	}

	public async Task<SiotCodeResult> StopDynamicCollectAsync(List<string> devices)
	{
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/dynamicread/stop", new { devices })).Code;
	}

	public HttpSiotClient(SiotHttpApiVersion version, IHttpRequestProvider requestProvider, ISiotClientLogger logger)
	{
		_apiVersion = version;
		_requestProvider = requestProvider ?? throw new ArgumentNullException("requestProvider");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_defaultJsonSettings = new JsonSerializerSettings
		{
			ContractResolver = new DefaultContractResolver()
		};
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected CmdRequest CreateCmdRequest(string cmd)
	{
		return new CmdRequest(cmd);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void ValidateStringNullOrEmpty(string value, string name)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(name + " can not be null or empty");
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void ValidateListNullOrEmpty<T>(IEnumerable<T> list, string name)
	{
		if (list == null || !list.Any())
		{
			throw new ArgumentException(name + " can not be null or empty");
		}
	}

	protected Task<TResponse> PostRequestAsync<TResponse>(string uri, Guid? traceId = null, Action<string> responseHandle = null)
	{
		return PostRequestAsync<string, TResponse>(uri, null, traceId, responseHandle);
	}

	protected Task<TResponse> PostRequestAsync<TResponse>(string uri, string traceId, Action<string> responseHandle = null)
	{
		return PostRequestAsync<string, TResponse>(uri, null, traceId, responseHandle);
	}

	protected Task<TResponse> PostRequestAsync<TResponse>(string uri, object request, Guid? traceId = null, Action<string> responseHandle = null)
	{
		return PostRequestAsync<object, TResponse>(uri, request, traceId, responseHandle);
	}

	protected Task<TResponse> PostRequestAsync<TResponse>(string uri, object request, string traceId, Action<string> responseHandle = null)
	{
		return PostRequestAsync<object, TResponse>(uri, request, traceId, responseHandle);
	}

	protected Task<TResponse> PostRequestAsync<TRequest, TResponse>(string uri, TRequest request, Guid? traceId = null, Action<string> responseHandle = null)
	{
		return PostRequestAsync<object, TResponse>(uri, request, traceId?.ToString(), responseHandle);
	}

	protected async Task<TResponse> PostRequestAsync<TRequest, TResponse>(string uri, TRequest request, string traceId, Action<string> responseHandle = null)
	{
		string content = null;
		if (request != null)
		{
			content = JsonConvert.SerializeObject(request, _defaultJsonSettings);
		}
		string text = await _requestProvider.PostAsync(uri, content, traceId);
		responseHandle?.Invoke(text);
		if (string.IsNullOrWhiteSpace(text))
		{
			return default;
		}
		return JsonConvert.DeserializeObject<TResponse>(text, _defaultJsonSettings);
	}

	public async Task<SiotContentResult<Dictionary<string, List<DebugVariables>>>> GetDebugVariables(List<string> devices)
	{
		ResponseDebugVariables responseDebugVariables = await PostRequestAsync<ResponseDebugVariables>("/v1/siot/debug/info/var", new RequestDebugDatas
		{
			Cmd = "debug-var",
			devices = devices
		});
		return new SiotContentResult<Dictionary<string, List<DebugVariables>>>
		{
			Code = responseDebugVariables.Code,
			Content = responseDebugVariables.variables
		};
	}

	public async Task<SiotContentResult<Dictionary<string, List<DebugMessage>>>> GetDebugMessages(List<string> devices)
	{
		ResponseDebugMessages responseDebugMessages = await PostRequestAsync<ResponseDebugMessages>("/v1/siot/debug/info/msg", new RequestDebugDatas
		{
			Cmd = "debug-set-connect",
			devices = devices
		});
		return new SiotContentResult<Dictionary<string, List<DebugMessage>>>
		{
			Code = responseDebugMessages.Code,
			Content = responseDebugMessages.devices
		};
	}

	public async Task<SiotContentResult<Dictionary<string, int>>> SetDeviceConnect(Dictionary<string, int> devices)
	{
		ResponseDeviceConnect responseDeviceConnect = await PostRequestAsync<ResponseDeviceConnect>("/v1/debug/set/connect", new RequestDeviceConnect
		{
			Cmd = "debug-set-connect",
			devices = devices
		});
		return new SiotContentResult<Dictionary<string, int>>
		{
			Code = SiotCodeResult.Succeed,
			Content = responseDeviceConnect.results
		};
	}

	public async Task<SiotContentResult<Dictionary<string, SiotPdu>>> GetDataAcquisition(List<string> devices)
	{
		SiotCollectResponse siotCollectResponse = await PostRequestAsync<SiotCollectResponse>("/v1/debug/info/collect", new
		{
			cmd = "debug-collect",
			devices = devices
		});
		return new SiotContentResult<Dictionary<string, SiotPdu>>
		{
			Code = SiotCodeResult.Succeed,
			Content = siotCollectResponse.collect
		};
	}

	public async Task<SiotContentResult<IReadOnlyList<SiotControlModel>>> GetControlMonitorDatas()
	{
		SiotControlResponse siotControlResponse = await PostRequestAsync<SiotControlResponse>("/v1/siot/debug/info/control", new
		{
			cmd = "debug-control"
		});
		return new SiotContentResult<IReadOnlyList<SiotControlModel>>
		{
			Code = SiotCodeResult.Succeed,
			Content = siotControlResponse.control
		};
	}

	public async Task<SiotContentResult<IReadOnlyList<SiotLogModel>>> GetInfoLogs()
	{
		SiotLogResponse siotLogResponse = await PostRequestAsync<SiotLogResponse>("/v1/siot/debug/info/log", new
		{
			cmd = "debug-log"
		});
		return new SiotContentResult<IReadOnlyList<SiotLogModel>>
		{
			Code = siotLogResponse.Code,
			Content = siotLogResponse.logs
		};
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag)
	{
		return ReadTagAsync(tag, SiotTagReadTagMode.Cache);
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode)
	{
		return ReadTagAsync(tag, mode, Guid.NewGuid());
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Guid traceId)
	{
		return ReadTagAsync(tag, mode, traceId, null);
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, string traceId)
	{
		return ReadTagAsync(tag, mode, traceId, null);
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Action<string> responseCapture)
	{
		return ReadTagAsync(tag, mode, Guid.NewGuid(), responseCapture);
	}

	public Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, Guid traceId, Action<string> responseCapture, string sessionId = null)
	{
		return ReadTagAsync(tag, mode, Guid.NewGuid().ToString(), responseCapture);
	}

	public async Task<SiotReadWriteResult<SiotTagValue>> ReadTagAsync(string tag, SiotTagReadTagMode mode, string traceId, Action<string> responseCapture, string sessionId = null)
	{
		ValidateStringNullOrEmpty(tag, "tag");
		List<string> tags = new List<string> { tag };
		SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>> siotReadWriteResult = await ReadTagsAsync(tags, mode, traceId, responseCapture, sessionId);
		if (siotReadWriteResult != null)
		{
			siotReadWriteResult.Content.TryGetValue(tag, out var value);
			return new SiotReadWriteResult<SiotTagValue>
			{
				Code = siotReadWriteResult.Code,
				Content = value
			};
		}
		return null;
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags)
	{
		return ReadTagsAsync(tags, SiotTagReadTagMode.Cache);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode)
	{
		return ReadTagsAsync(tags, mode, Guid.NewGuid());
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId)
	{
		return ReadTagsAsync(tags, mode, traceId, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, string traceId)
	{
		return ReadTagsAsync(tags, mode, traceId, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Action<string> responseCapture)
	{
		return ReadTagsAsync(tags, mode, Guid.NewGuid(), responseCapture);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId, Action<string> responseCapture)
	{
		return ReadTagsAsync(tags, mode, traceId, responseCapture, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, string traceId, Action<string> responseCapture)
	{
		return ReadTagsAsync(tags, mode, traceId, responseCapture, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId, Action<string> responseCapture, string sessionId = null)
	{
		return ReadTagsAsync(tags, mode, traceId.ToString(), responseCapture, null);
	}

	public async Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, string traceId, Action<string> responseCapture, string sessionId = null)
	{
		ValidateListNullOrEmpty(tags, "tags");
		ValidatePduModeParams(mode, ref sessionId);
		string readTagUriByMode = GetReadTagUriByMode(mode);
		ReadTagsResponse readTagsResponse = new ReadTagsResponse
		{
			Code = SiotReadWriteCodeResult.NotInited
		};
		switch (_apiVersion)
		{
		case SiotHttpApiVersion.V1_4:
			readTagsResponse = await PostRequestAsync<ReadTagsRequest, ReadTagsResponse>(readTagUriByMode, new ReadTagsRequest(tags, sessionId), traceId, responseCapture);
			break;
		case SiotHttpApiVersion.V1_5:
			readTagsResponse = (await PostRequestAsync<ReadTagsRequest, FullLinkReadTagsResponse<ReadTagsResponse>>(readTagUriByMode, new ReadTagsRequest(tags, sessionId), traceId, responseCapture))?.body;
			break;
		}
		return new SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagValue>>
		{
			Code = readTagsResponse.Code,
			Content = readTagsResponse.TagDatas
		};
	}

	private void ValidatePduModeParams(SiotTagReadTagMode mode, ref string sessionId)
	{
		if (mode == SiotTagReadTagMode.DirectByPdu && string.IsNullOrEmpty(sessionId))
		{
			sessionId = Guid.NewGuid().ToString();
		}
	}

	private string GetReadTagUriByMode(SiotTagReadTagMode mode)
	{
		return mode switch
		{
			SiotTagReadTagMode.DirectByPdu => "/v1/cms/io/readext", 
			SiotTagReadTagMode.DirectBySingle => "/v1/cms/io/readext2", 
			_ => "/v1/cms/io/read", 
		};
	}

	public Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value)
	{
		return WriteTagAsync(tag, value, Guid.NewGuid());
	}

	public Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Guid traceId)
	{
		return WriteTagAsync(tag, value, traceId, null);
	}

	public Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, string traceId)
	{
		return WriteTagAsync(tag, value, traceId, null);
	}

	public Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Action<string> responseCapture)
	{
		return WriteTagAsync(tag, value, Guid.NewGuid(), responseCapture);
	}

	public Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, Guid traceId, Action<string> responseCapture)
	{
		return WriteTagAsync(tag, value, traceId.ToString(), responseCapture);
	}

	public async Task<SiotReadWriteResult<SiotTagDataQuality>> WriteTagAsync(string tag, string value, string traceId, Action<string> responseCapture)
	{
		ValidateStringNullOrEmpty(tag, "tag");
		ValidateStringNullOrEmpty(value, "value");
		Dictionary<string, string> tagValues = new Dictionary<string, string>(1) { { tag, value } };
		SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>> siotReadWriteResult = await WriteTagsAsync(tagValues, traceId, responseCapture);
		if (siotReadWriteResult != null)
		{
			siotReadWriteResult.Content.TryGetValue(tag, out var value2);
			return new SiotReadWriteResult<SiotTagDataQuality>
			{
				Code = siotReadWriteResult.Code,
				Content = value2
			};
		}
		return null;
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues)
	{
		return WriteTagsAsync(tagValues, Guid.NewGuid());
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId)
	{
		return WriteTagsAsync(tagValues, traceId, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, string traceId)
	{
		return WriteTagsAsync(tagValues, traceId, null);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Action<string> responseCapture)
	{
		return WriteTagsAsync(tagValues, Guid.NewGuid(), responseCapture);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId, Action<string> responseCapture)
	{
		return WriteTagsAsync(tagValues, traceId.ToString(), responseCapture);
	}

	public async Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, string traceId, Action<string> responseCapture)
	{
		ValidateListNullOrEmpty(tagValues, "tagValues");
		string uri = "/v1/cms/io/write";
		WriteTagsResponse writeTagsResponse = new WriteTagsResponse
		{
			Code = SiotReadWriteCodeResult.NotInited
		};
		switch (_apiVersion)
		{
		case SiotHttpApiVersion.V1_4:
			writeTagsResponse = await PostRequestAsync<WriteTagsRequest, WriteTagsResponse>(uri, new WriteTagsRequest(tagValues), traceId, responseCapture);
			break;
		case SiotHttpApiVersion.V1_5:
			writeTagsResponse = (await PostRequestAsync<WriteTagsRequest, FullLinkReadTagsResponse<WriteTagsResponse>>(uri, new WriteTagsRequest(tagValues), traceId, responseCapture))?.body;
			break;
		}
		return new SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>
		{
			Code = writeTagsResponse.Code,
			Content = writeTagsResponse.TagResults
		};
	}

	public async Task<SiotReadWriteResult<IDictionary<string, SioSubscribeCodeResult>>> SubscribeAsync(string url, IEnumerable<string> tagNames)
	{
		SubscribeResponseData subscribeResponseData = await PostRequestAsync<SubscribeResponseData>("/v1/cms/io/subscribe", new
		{
			url = url,
			subscribe = tagNames
		});
		return new SiotReadWriteResult<IDictionary<string, SioSubscribeCodeResult>>
		{
			Code = subscribeResponseData.Code,
			Content = subscribeResponseData.results
		};
	}

	public async Task<SiotTagDeviceConnectResult> OpenDeviceConnectionAsync(SiotTagDeviceConnectConfig deviceConfig)
	{
		return await PostRequestAsync<SiotTagDeviceConnectConfig, SiotTagDeviceConnectResult>("/v1/siot/labelbrowse/open", deviceConfig);
	}

	public async Task<SiotCodeResult> CloseDeviceConnectionAsync(string deviceId)
	{
		var request = new { deviceId };
		return (await PostRequestAsync<CodeResponse<SiotCodeResult>>("/v1/siot/labelbrowse/close", request)).Code;
	}

	public async Task<SiotTagDeviceVarInfoResult> GetVarInfosAsync(string deviceId, string node, string tagCondition, string tagKeyWord, int? tagSkip, int? tagNum)
	{
		var request = new { deviceId, node, tagCondition, tagKeyWord, tagSkip, tagNum };
		return await PostRequestAsync<SiotTagDeviceVarInfoResult>("/v1/siot/labelbrowse/browse", request);
	}
}
