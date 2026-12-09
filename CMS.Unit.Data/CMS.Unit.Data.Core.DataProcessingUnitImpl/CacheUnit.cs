using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.Data.Core.Services.Cache;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class CacheUnit : DataProcessingUnitBase<CacheUnitConfig>, IRunningControl
{
	private new readonly ILogger _logger;

	private readonly CacheUnitCacheManager _cacheManager;

	protected override void Process(List<DataMessage> messages)
	{
		if (_cacheManager.TryGetCacheInstance(Config.ID, out ShareCache<KeyValuePair<string, object>[]> cacheInstance))
		{
			messages.ForEach((DataMessage msg) =>
			{
				Dictionary<string, object> flowDynamicParamMap = msg.GetFlowDynamicParamMap();
				KeyValuePair<string, object>[] model = ConvertToMetadataFieldName(flowDynamicParamMap);
				cacheInstance.AddOrUpdate(model);
				msg.UpdateProcessFlowInfo(this, new ProcessFlowPayload());
			});
		}
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public CacheUnit(CacheUnitConfig config, ILogger<CacheUnit> logger, CacheUnitCacheManager cacheUnitCacheManager)
		: base(config, (ILogger<DataProcessingUnitBase<CacheUnitConfig>>)logger)
	{
		_logger = logger;
		_cacheManager = cacheUnitCacheManager;
	}

	public void Start()
	{
		_cacheManager.AddCacheInstance(Config);
	}

	public void Stop()
	{
		_cacheManager.RemoveCacheInstance(Config);
	}

	private KeyValuePair<string, object>[] ConvertToMetadataFieldName(Dictionary<string, object> flowParamMap)
	{
		List<KeyValuePair<string, object>> result = new List<KeyValuePair<string, object>>();
		flowParamMap.ToList().ForEach((KeyValuePair<string, object> kv) =>
		{
			CacheMetadataFieldInfo cacheMetadataFieldInfo = Config.MetadataInfo.MetadataFieldInfos.FirstOrDefault((CacheMetadataFieldInfo p) => p.Name == kv.Key);
			if (cacheMetadataFieldInfo != null)
			{
				result.Add(new KeyValuePair<string, object>(cacheMetadataFieldInfo.ColumnName, kv.Value));
			}
			else
			{
				result.Add(new KeyValuePair<string, object>(kv.Key, kv.Value));
			}
		});
		return result.ToArray();
	}
}
