using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Framework.DataPipline.Services;
using CMS.Unit.Data.Core.DataPoolImpl;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.Data.Core.Services.Cache;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Data;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class DataPipelineController : ControllerBase
{
	private readonly DataPipelineService _dataPipelineService;

	private readonly CacheUnitCacheManager _cacheUnitCacheManager;

	public DataPipelineController(DataPipelineService dataPipelineService, CacheUnitCacheManager cacheUnitCacheManager)
	{
		_dataPipelineService = dataPipelineService ?? throw new ArgumentNullException("dataPipelineService");
		_cacheUnitCacheManager = cacheUnitCacheManager ?? throw new ArgumentNullException("cacheUnitCacheManager");
	}

	[HttpGet("test2")]
	public async Task<IActionResult> RedirectVariableReference([FromServices] AggregationQueryConditionConverter converter)
	{
		converter.Test();
		return Ok();
	}

	[HttpGet]
	public IActionResult QueryInfo()
	{
		return Ok(_dataPipelineService.DataPipeline.Select((KeyValuePair<string, DataPipeline> p) => new
		{
			PiplineID = p.Key,
			DebugInfo = p.Value.CurrentDebugInfo()
		}).ToJsonString());
	}

	[HttpGet("dataFormula")]
	public IActionResult DataFormula()
	{
		return Ok(ProcessingMethods.GetInfos());
	}

	[HttpGet("getcache")]
	public IActionResult GetCache()
	{
		List<KeyValuePair<string, object>[]> value = new List<KeyValuePair<string, object>[]>();
		if (_cacheUnitCacheManager.TryGetCacheInstance("szj", out ShareCache<KeyValuePair<string, object>[]> cacheInstance))
		{
			value = cacheInstance.Query().ToList();
		}
		return Ok(value);
	}

	[HttpGet("test")]
	public IActionResult Test([FromServices] DataPipelineFactory dataPipelineFactory, [FromServices] DataPipelineBuilder dataPipelineBuilder)
	{
		string variableName = "A";
		string variableName2 = "B";
		DataPoolBuilder builder = new DataSourceBuilder(dataPipelineFactory).WithConfig(new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), TimeUnit.秒, 1, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>
			{
				new SIOTMetadataFieldInfo
				{
					Name = "SIOT_VariableName1",
					VariableName = variableName
				},
				new SIOTMetadataFieldInfo
				{
					Name = "SIOT_VariableName2",
					VariableName = variableName2
				}
			}
		}, DateTime.Now, isAggregateTable: false)).AddProcessingUnit().WithConfig(new EnvironmentUnitConfig(Guid.NewGuid().ToString()))
			.AddProcessingUnit()
			.WithConfig(new CacheUnitConfig("1743bc3e-826e-4419-b10a-590d48025de1", new CacheMetadataInfo
			{
				ID = Guid.NewGuid().ToString(),
				Type = "Cache",
				MetadataFieldInfos = new List<CacheMetadataFieldInfo>
				{
					new CacheMetadataFieldInfo
					{
						Name = "SIOT_VariableName1",
						ColumnName = "A"
					},
					new CacheMetadataFieldInfo
					{
						Name = "SIOT_VariableName2",
						ColumnName = "C"
					}
				}
			}, "cleanUpVariableName", 5000, 60))
			.ToPool()
			.WithConfig(new MySQLDataPoolConfig(Guid.NewGuid().ToString(), new MySQLMetadataInfo
			{
				ConnectionString = "Server=192.168.2.86;Port=3306;Database=sakila",
				Type = "MySQL",
				MetadataFieldInfos = new List<MySQLMetadataFieldInfo>
				{
					new MySQLMetadataFieldInfo
					{
						Name = "A",
						TableName = "a6e75ea2-57f4-4c78-aea6-22e98ae2bcbb",
						Type = FieldDataType.Numeric,
						ColumnName = "A"
					},
					new MySQLMetadataFieldInfo
					{
						Name = "B",
						TableName = "a6e75ea2-57f4-4c78-aea6-22e98ae2bcbb",
						Type = FieldDataType.Numeric,
						ColumnName = "Time"
					},
					new MySQLMetadataFieldInfo
					{
						Name = "C",
						TableName = "a6e75ea2-57f4-4c78-aea6-22e98ae2bcbb",
						Type = FieldDataType.Numeric,
						ColumnName = "Fload"
					}
				}
			}));
		dataPipelineBuilder.BuildDataPipeline(builder).Start();
		Task.Delay(20000);
		return Ok();
	}
}
