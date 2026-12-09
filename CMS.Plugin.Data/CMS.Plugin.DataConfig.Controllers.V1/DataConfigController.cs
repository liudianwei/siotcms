using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CMS.Environment;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Models;
using CMS.Plugin.DataConfig.Models;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Jobs;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;

namespace CMS.Plugin.DataConfig.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/dataconfig")]
[ApiVersion("1.0")]
public class DataConfigController : ControllerBase
{
	private readonly IFolderService _folderService;

	private readonly IFilingTableService _filingTableService;

	private readonly IAggregateTableService _aggregateTableService;

	private readonly IFormulaValidator _formulaValidator;

	private readonly IDataConfigService _dataConfigService;

	private readonly IAlarmPointService _alarmPointService;

	private readonly IProjectServiceRunner _runner;

	private readonly DataOperatorHelper _dataOperatorHelper;

	private readonly ProcessingMethodDescriptionService _processingMethodDescriptionService;

	private readonly IDataSetProviderFactory _dataSetProviderFactory;

	private readonly AppEnvironment _appEnvironment;

	private readonly IServiceProvider _serviceProvider;

	private const string FilingTableTemplatePath = "Templates/归档表字段配置.xlsx";

	private const string AggregateTableTemplatePath = "Templates/聚合表字段配置.xlsx";

	private const string BusinessTableTemplatePath = "Templates/基础表字段配置.xlsx";

	private const string CnYes = "是";

	private const string CnNo = "否";

	public DataConfigController(IFolderService folderService, IFilingTableService filingTableService, IAggregateTableService aggregateTableService, IFormulaValidator formulaValidator, IDataConfigService dataConfigService, IAlarmPointService alarmPointService, IProjectServiceRunner runner, DataOperatorHelper dataOperatorHelper, ProcessingMethodDescriptionService processingMethodDescriptionService, IDataSetProviderFactory dataSetProviderFactory, AppEnvironment appEnvironment, IServiceProvider serviceProvider)
	{
		_folderService = folderService;
		_filingTableService = filingTableService;
		_aggregateTableService = aggregateTableService;
		_formulaValidator = formulaValidator;
		_dataConfigService = dataConfigService;
		_alarmPointService = alarmPointService;
		_runner = runner;
		_dataOperatorHelper = dataOperatorHelper;
		_processingMethodDescriptionService = processingMethodDescriptionService;
		_dataSetProviderFactory = dataSetProviderFactory;
		_appEnvironment = appEnvironment;
		_serviceProvider = serviceProvider;
	}

	/// <summary>
	/// 获取数据管理配置树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	[ProducesResponseType(typeof(FolderNode[]), 200)]
	public async Task<IActionResult> GetDataConfigTree()
	{
		FolderNode root = new FolderNode
		{
			Id = Guid.Empty,
			NodeType = NodeType.Folder
		};
		await GeneFolderTreeAsync(root);
		return Ok(root?.Children);
	}

	/// <summary>
	/// 获取数据管理配置树和互联的对象
	/// </summary>
	/// <returns></returns>
	[HttpGet("treeWithConnection")]
	[ProducesResponseType(typeof(FolderNode[]), 200)]
	public async Task<IActionResult> GetDataConfigWithConnectionTree([FromQuery] TableOperationType operationType, [FromQuery] bool ignoreSystemTable = true)
	{
		FolderNode dataRoot = new FolderNode
		{
			Name = "数据管理",
			NodeType = NodeType.Folder
		};
		await GeneFolderTreeAsync(dataRoot, operationType, ignoreSystemTable);
		CleanEmptyFolder(dataRoot);
		List<StringIdFolderNode> list = await GetConnectionAsync(operationType);
		StringIdFolderNode stringIdFolderNode = new StringIdFolderNode
		{
			Name = "互联管理",
			NodeType = NodeType.Folder,
			Children = (list?.ToArray() ?? Array.Empty<StringIdFolderNode>())
		};
		stringIdFolderNode.Children = stringIdFolderNode.Children.Where((StringIdFolderNode x) => x.NodeType != NodeType.Folder || (x.NodeType == NodeType.Folder && x.Children.Length != 0)).ToArray();
		return Ok(new StringIdFolderNode[2]
		{
			dataRoot.CastToStringId(),
			stringIdFolderNode
		});
	}

	/// <summary>
	/// 启用/禁用
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	[HttpPut("node/{nodetype}/{id}/switch")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> Switch([FromRoute] int nodetype, [FromRoute] Guid id)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		switch (result)
		{
		case NodeType.FilingTable:
			await _filingTableService.SwitchAsync(id);
			break;
		case NodeType.AggregateTable:
			await _aggregateTableService.SwitchAsync(id);
			break;
		default:
			throw new NotSupportedException("The current node type is not supported!");
		}
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 数据备份
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	[HttpGet("node/{nodetype}/{id}/backup")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> Backup([FromRoute] int nodetype, [FromRoute] Guid id)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		Guid? guid = result switch
		{
			NodeType.FilingTable => (await _filingTableService.GetFilingTableAsync(id))?.Id, 
			NodeType.AggregateTable => (await _aggregateTableService.GetAggregateTableAsync(id))?.Id, 
			_ => throw new NotSupportedException("The current node type is not supported!"), 
		};
		if (!guid.HasValue)
		{
			return BadRequest("节点不存在, 请刷新重试");
		}
		MemoryStream stream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(stream, Encoding.GetEncoding("gb2312"));
		await _dataOperatorHelper.ExportAsync(guid.Value.ToString(), DateTime.Now, streamWriter);
		await streamWriter.FlushAsync();
		stream.Seek(0L, SeekOrigin.Begin);
		return new FileStreamResult(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
		{
			FileDownloadName = "Data_Backup-" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv"
		};
	}

	/// <summary>
	/// 数据清除
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	[HttpGet("node/{nodetype}/{id}/cleanup")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> Cleanup([FromRoute] int nodetype, [FromRoute] Guid id)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		switch (result)
		{
		case NodeType.FilingTable:
		case NodeType.Business:
			await _filingTableService.CleanupAsync(id);
			break;
		case NodeType.AggregateTable:
			await _aggregateTableService.CleanupAsync(id);
			break;
		default:
			throw new NotSupportedException("The current node type is not supported!");
		}
		return Ok();
	}

	/// <summary>
	/// 创建副本
	/// </summary>
	/// <param name="createReplicasDTO"></param>
	/// <returns></returns>
	[HttpPost("createreplicas")]
	[ProducesResponseType(typeof(FolderNode), 200)]
	public async Task<IActionResult> CreateReplicas([FromBody] CreateReplicasDTO createReplicasDTO)
	{
		switch (createReplicasDTO.NodeType)
		{
		case NodeType.AggregateTable:
		{
			AggregateTable aggregateTable = await _aggregateTableService.CreateReplicasAsync(createReplicasDTO.CopyFromId);
			FolderNode aggregateTableNode = new FolderNode
			{
				Id = aggregateTable.Id,
				ParentId = aggregateTable.FolderId,
				Name = (aggregateTable.Name ?? string.Empty),
				NodeType = NodeType.AggregateTable,
				Children = Array.Empty<FolderNode>(),
				Sort = aggregateTable.Sort,
				Operations = aggregateTable.Operations().Cast<int>().ToArray(),
				Functions = aggregateTable.Functions().Cast<int>().ToArray()
			};
			await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
			return Ok(aggregateTableNode);
		}
		case NodeType.FilingTable:
		case NodeType.Business:
		{
			FilingTable filingTable = await _filingTableService.CreateReplicasAsync(createReplicasDTO.CopyFromId);
			FolderNode filingTableNode = new FolderNode
			{
				Id = filingTable.Id,
				ParentId = filingTable.FolderId,
				Name = (filingTable.Name ?? string.Empty),
				NodeType = ((filingTable.TableType == FilingTableTypes.Business) ? NodeType.Business : NodeType.FilingTable),
				Children = Array.Empty<FolderNode>(),
				Sort = filingTable.Sort,
				Operations = filingTable.Operations().Cast<int>().ToArray(),
				Functions = filingTable.Functions().Cast<int>().ToArray(),
				TableTypes = filingTable.TableType
			};
			await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
			return Ok(filingTableNode);
		}
		case NodeType.Folder:
		{
			Folder folder = await _folderService.CreateReplicasAsync(createReplicasDTO.CopyFromId);
			if (folder == null)
			{
				return BadRequest("创建副本失败");
			}
			FolderNode tree = new FolderNode
			{
				Id = folder.Id,
				Name = (folder.Name ?? string.Empty),
				NodeType = NodeType.Folder,
				ParentId = folder.ParentId,
				Sort = folder.Sort,
				Operations = folder.Operations().Cast<int>().ToArray()
			};
			await GeneFolderTreeAsync(tree);
			await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
			return Ok(tree);
		}
		default:
			return BadRequest();
		}
	}

	/// <summary>
	/// 获取节点信息
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpGet("node/{nodetype}/{id}")]
	public async Task<IActionResult> GetNodeInfo([FromRoute] int nodetype, [FromRoute] string id)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		switch (result)
		{
		case NodeType.FilingTable:
		case NodeType.Business:
		{
			FilingTable filingTable = await _filingTableService.GetFilingTableAsync(Guid.Parse(id));
			return Ok(new
			{
				Id = filingTable?.Id,
				FolderId = filingTable?.FolderId,
				Name = filingTable?.Name,
				Sort = filingTable?.Sort,
				CreateDateTime = filingTable?.CreateDateTime,
				UniqueColumnId = filingTable?.UniqueColumnId,
				CacheConfig_EnableCache = filingTable?.CacheConfig_EnableCache,
				CacheConfig_QuantityLimit = filingTable?.CacheConfig_QuantityLimit,
				CacheConfig_TimeSpanLimit = filingTable?.CacheConfig_TimeSpanLimit,
				CacheConfig_TimeSpanLimitUnit = filingTable?.CacheConfig_TimeSpanLimitUnit,
				CacheConfig_ClearCache = filingTable?.CacheConfig_ClearCache,
				EnableClear = filingTable?.StorageConfig_EnableClear,
				RetentionValue = filingTable?.StorageConfig_RetentionValue,
				RetentionUnit = filingTable?.StorageConfig_RetentionUnit,
				BackupBeforeClear = filingTable?.StorageConfig_BackupBeforeClear,
				BackupPath = filingTable?.StorageConfig_BackupPath,
				OperationTypes = ((filingTable != null) ? filingTable.Operations().Cast<int>().ToArray() : null),
				FunctionTypes = ((filingTable != null) ? filingTable.Functions().Cast<int>().ToArray() : null),
				TableType = filingTable?.TableType
			});
		}
		case NodeType.AggregateTable:
		{
			AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(Guid.Parse(id));
			return Ok(new
			{
				Id = aggregateTable?.Id,
				FolderId = aggregateTable?.FolderId,
				Name = aggregateTable?.Name,
				Sort = aggregateTable?.Sort,
				CreateDateTime = aggregateTable?.CreateDateTime,
				EnableClear = aggregateTable?.StorageConfig_EnableClear,
				RetentionValue = aggregateTable?.StorageConfig_RetentionValue,
				RetentionUnit = aggregateTable?.StorageConfig_RetentionUnit,
				BackupBeforeClear = aggregateTable?.StorageConfig_BackupBeforeClear,
				BackupPath = aggregateTable?.StorageConfig_BackupPath,
				OperationTypes = ((aggregateTable != null) ? aggregateTable.Operations().Cast<int>().ToArray() : null),
				FunctionTypes = ((aggregateTable != null) ? aggregateTable.Functions().Cast<int>().ToArray() : null)
			});
		}
		case NodeType.Interconnection:
		{
			DataSetNode dataSetNode = await GetConnectionNode(id);
			return Ok(new
			{
				Id = dataSetNode.Id,
				Name = dataSetNode.Name,
				Sort = 0
			});
		}
		default:
			throw new NotSupportedException("The current node type is not supported!");
		}
	}

	/// <summary>
	/// 获取字段信息
	/// </summary>
	/// <param name="id">字段配置id</param>
	/// <returns></returns>
	[HttpGet("node/field/{id}")]
	public async Task<IActionResult> GetNodeFieldsInfo([FromRoute] string id)
	{
		if (string.IsNullOrWhiteSpace(id))
		{
			return Ok();
		}
		if (id.StartsWith(FilingTableField.IdPrefix))
		{
			return Ok(await _filingTableService.GetFilingTableFieldAsync(id));
		}
		if (id.StartsWith(AggregateTableField.IdPrefix))
		{
			return Ok(await _aggregateTableService.GetAggregateTableFieldAsync(id));
		}
		return Ok();
	}

	/// <summary>
	/// 排序
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <param name="sort">排序序号</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpPut("node/sort/{nodetype}/{id}/{sort}")]
	public async Task<IActionResult> Sort([FromRoute] int nodetype, [FromRoute] Guid id, [FromRoute] int sort)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		await _folderService.Sort(result, id, sort);
		return Ok();
	}

	/// <summary>
	/// 拖拽+排序
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <param name="sort">排序序号</param>
	/// <param name="parentid">新父节点</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpPut("node/sort/{nodetype}/{id}/{sort}/{parentid}")]
	public async Task<IActionResult> Sort([FromRoute] int nodetype, [FromRoute] Guid id, [FromRoute] int sort, [FromRoute] Guid parentid)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		await _folderService.Sort(result, id, sort, parentid);
		return Ok();
	}

	/// <summary>
	/// 查询删除警告
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpGet("node/deletewarning/{nodetype}/{id}")]
	public async Task<IActionResult> DeleteWarning([FromRoute] int nodetype, [FromRoute] Guid id)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		var confirmNormal = new
		{
			popUp = true,
			msg = "确认后，从列表中删除节点"
		};
		var confirmEmphatic = new
		{
			popUp = true,
			msg = "删除该节点，将会同步删除有关联关系的数据表，是否确认删除？"
		};
		switch (result)
		{
		case NodeType.FilingTable:
		case NodeType.AggregateTable:
		case NodeType.Business:
		{
			IAggregateTableService aggregateTableService = _aggregateTableService;
			Guid? relativeTableId = id;
			if ((await aggregateTableService.GetAggregateTablesAsync(null, relativeTableId)).Any())
			{
				return Ok(confirmEmphatic);
			}
			break;
		}
		case NodeType.Folder:
			if ((await _filingTableService.GetFilingTablesAsync(id)).Any())
			{
				return Ok(confirmEmphatic);
			}
			if ((await _aggregateTableService.GetAggregateTablesAsync(id)).Any())
			{
				return Ok(confirmEmphatic);
			}
			break;
		}
		return Ok(confirmNormal);
	}

	/// <summary>
	/// 字段配置删除警告
	/// </summary>
	/// <param name="deleteWarningDTO"></param>
	/// <returns></returns>
	[HttpPost("node/field/delewarning")]
	public async Task<IActionResult> DeleteWarning([FromBody] DeleteWarningDTO deleteWarningDTO)
	{
		var pass = new
		{
			limited = false,
			msg = string.Empty
		};
		var fail = new
		{
			limited = true,
			msg = "该字段已被关联的聚合表使用，不允许删除"
		};
		if (deleteWarningDTO?.FieldIds == null || deleteWarningDTO.FieldIds.Length == 0)
		{
			return Ok(pass);
		}
		if (await _aggregateTableService.ExistRelativeFieldsAsync(deleteWarningDTO.FieldIds))
		{
			return Ok(fail);
		}
		return Ok(pass);
	}

	/// <summary>
	/// 设置缓存配置
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <param name="setCacheConfigDTO"></param>
	/// <returns></returns>
	[HttpPut("node/cacheconfig/{nodetype}/{id}")]
	public async Task<IActionResult> SetCacheConfig([FromRoute] int nodetype, [FromRoute] Guid id, [FromBody] SetCacheConfigDTO setCacheConfigDTO)
	{
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		if (!Enum.TryParse<TimeUnit>(setCacheConfigDTO.TimeSpanLimitUnit.ToString(), out var timeSpanLimitUnit))
		{
			throw new Exception("Time span unit is illegal!");
		}
		if (setCacheConfigDTO.EnableCache && setCacheConfigDTO.QuantityLimit < 1)
		{
			return BadRequest("请填写缓存容量上限(正整数)");
		}
		if (result == NodeType.FilingTable || result == NodeType.Business)
		{
			if (await _filingTableService.GetFilingTableAsync(id) == null)
			{
				throw new Exception("Filing table is not found!");
			}
			await _filingTableService.SetFilingTableCacheConfigAsync(id, setCacheConfigDTO.EnableCache, setCacheConfigDTO.QuantityLimit, setCacheConfigDTO.TimeSpanLimit, timeSpanLimitUnit, setCacheConfigDTO.ClearCache ?? string.Empty);
			await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
			return Ok();
		}
		throw new NotSupportedException("The current node type is not supported!");
	}

	/// <summary>
	/// 设置存储配置
	/// </summary>
	/// <param name="nodetype">节点类型:1.文件夹2.归档表3.聚合表</param>
	/// <param name="id">节点id</param>
	/// <param name="setStorageConfigDTO"></param>
	/// <returns></returns>
	[HttpPut("node/storageconfig/{nodetype}/{id}")]
	public async Task<IActionResult> SetStorageConfig([FromRoute] int nodetype, [FromRoute] Guid id, [FromBody] SetStorageConfigDTO setStorageConfigDTO)
	{
		(bool, string) tuple = setStorageConfigDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		if (!Enum.TryParse<NodeType>(nodetype.ToString(), out var result))
		{
			throw new Exception("The current node type is not defined!");
		}
		switch (result)
		{
		case NodeType.FilingTable:
		case NodeType.Business:
			if (await _filingTableService.GetFilingTableAsync(id) == null)
			{
				throw new Exception("Filing table is not found!");
			}
			await _filingTableService.SetFilingTableStorageConfigAsync(id, setStorageConfigDTO.EnableClear, setStorageConfigDTO.RetentionValue, setStorageConfigDTO.RetentionUnit, setStorageConfigDTO.BackupBeforeClear, setStorageConfigDTO.BackupPath);
			break;
		case NodeType.AggregateTable:
			if (await _aggregateTableService.GetAggregateTableAsync(id) == null)
			{
				throw new Exception("Aggregate table is not found!");
			}
			await _aggregateTableService.SetAggregateTableStorageConfigAsync(id, setStorageConfigDTO.EnableClear, setStorageConfigDTO.RetentionValue, setStorageConfigDTO.RetentionUnit, setStorageConfigDTO.BackupBeforeClear, setStorageConfigDTO.BackupPath);
			break;
		default:
			throw new NotSupportedException("The current node type is not supported!");
		}
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 获取所有文件夹
	/// </summary>
	/// <returns></returns>
	[HttpGet("folder")]
	public async Task<IActionResult> GetFolders()
	{
		return Ok((await _folderService.GetFoldersAsync()).FillInTypes());
	}

	/// <summary>
	/// 新增文件夹
	/// </summary>
	/// <param name="addFolderDTO"></param>
	/// <returns></returns>
	[HttpPost("folder")]
	public async Task<IActionResult> AddFolder([FromBody] AddFolderDTO addFolderDTO)
	{
		return Ok((await _folderService.AddFolderAsync(addFolderDTO.ParentId, addFolderDTO.Name ?? string.Empty, addFolderDTO.Sort))?.FillInTypes());
	}

	/// <summary>
	/// 重命名文件夹
	/// </summary>
	/// <param name="id">文件夹id</param>
	/// <param name="editFolderDTO"></param>
	/// <returns></returns>
	[HttpPut("folder/{id}/name")]
	public async Task<IActionResult> RenameFolder([FromRoute] Guid id, [FromBody] EditFolderDTO editFolderDTO)
	{
		return Ok((await _folderService.RenameFolderAsync(id, editFolderDTO.Name ?? string.Empty))?.FillInTypes());
	}

	/// <summary>
	/// 删除文件夹
	/// </summary>
	/// <param name="id">文件夹id</param>
	/// <returns></returns>
	[HttpDelete("folder/{id}")]
	public async Task<IActionResult> DeleteFolder([FromRoute] Guid id)
	{
		List<Guid> deleted = await _folderService.DeleteFolderAsync(id);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok(deleted);
	}

	/// <summary>
	/// 获取所有归档表
	/// </summary>
	/// <returns></returns>
	[HttpGet("filingtable")]
	public async Task<IActionResult> GetFilingTables()
	{
		return Ok((await _filingTableService.GetFilingTablesAsync()).FillInTypes());
	}

	/// <summary>
	/// 增加归档表
	/// </summary>
	/// <param name="addFilingTableDTO"></param>
	/// <returns></returns>
	[HttpPost("filingtable")]
	[ProducesResponseType(typeof(FilingTable), 200)]
	public async Task<IActionResult> AddFilingTable([FromBody] AddFilingTableDTO addFilingTableDTO)
	{
		return Ok((await _filingTableService.AddFilingTableAsync(addFilingTableDTO.FolderId, addFilingTableDTO.Name ?? string.Empty, addFilingTableDTO.Sort, (FilingTable t) =>
		{
			t.TableType = addFilingTableDTO.TableTypes.GetValueOrDefault();
			if (t.TableType == FilingTableTypes.Business)
			{
				t.OperationTypes = new List<OperationType>
				{
					OperationType.数据导入,
					OperationType.数据导出,
					OperationType.数据清除,
					OperationType.重命名,
					OperationType.编辑,
					OperationType.创建副本,
					OperationType.删除
				};
				t.OperationMode = SelectMode.Include;
			}
			else
			{
				t.OperationTypes = new List<OperationType>
				{
					OperationType.停用,
					OperationType.数据备份,
					OperationType.数据清除,
					OperationType.重命名,
					OperationType.编辑,
					OperationType.创建副本,
					OperationType.删除,
					OperationType.启用
				};
				t.OperationMode = SelectMode.Include;
			}
		}))?.FillInTypes());
	}

	/// <summary>
	/// 删除归档表
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpDelete("filingtable/{id}")]
	public async Task<IActionResult> DeleteFilingTable([FromRoute] Guid id)
	{
		List<Guid> deleted = await _filingTableService.DeleteFilingTableAsync(id);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok(deleted);
	}

	/// <summary>
	/// 重命名归档表
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <param name="renameFilingTableDTO"></param>
	/// <returns></returns>
	[HttpPut("filingtable/{id}/name")]
	public async Task<IActionResult> RenameFilingTable([FromRoute] Guid id, [FromBody] RenameFilingTableDTO renameFilingTableDTO)
	{
		return Ok((await _filingTableService.RenameFilingTableAsync(id, renameFilingTableDTO.Name ?? string.Empty))?.FillInTypes());
	}

	/// <summary>
	/// 获取归档表字段配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/{id}/fields")]
	public async Task<IActionResult> GetFilingTableFields([FromRoute] Guid id)
	{
		List<FilingTableField> list = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: false);
		_filingTableService.DeFormularExchange(list, removeBrackets: false);
		return Ok(list.OrderBy((FilingTableField o) => o.Sort));
	}

	/// <summary>
	/// 获取归档表字段配置(数据表header)
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/{id}/headers")]
	public async Task<IActionResult> GetFilingTableHeaders([FromRoute] Guid id)
	{
		List<FilingTableField> list = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: true);
		_filingTableService.DeFormularExchange(list, removeBrackets: false);
		return Ok(list.OrderBy((FilingTableField o) => o.Sort));
	}

	/// <summary>
	/// 获取互联字段配置(数据表header)
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("connection/{id}/headers")]
	public async Task<IActionResult> GetConnectionTableHeaders([FromRoute] long id)
	{
		List<FilingTableFieldsDTO> value = (await _dataSetProviderFactory.GetProvider("connection", string.Empty).GetDataFieldsAsync(id.ToString())).Select((DataFieldDto f) => new FilingTableFieldsDTO
		{
			Id = f.Id,
			FieldName = f.Name,
			FieldType = (int)f.FieldType
		}).ToList();
		return Ok(value);
	}

	/// <summary>
	/// 获取归档表字段配置(通过聚合表id)
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/fields/{id}")]
	public async Task<IActionResult> GetFilingTableFieldsByAggregateTableId([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		if (aggregateTable.RelativeType == NodeType.FilingTable || aggregateTable.RelativeType == NodeType.Business)
		{
			List<FilingTableField> list = await _filingTableService.GetFilingTableFieldsAsync(aggregateTable.RelativeTableId, queryHeader: true);
			_filingTableService.DeFormularExchange(list, removeBrackets: false);
			return Ok(list.OrderBy((FilingTableField o) => o.Sort));
		}
		if (aggregateTable.RelativeType == NodeType.AggregateTable)
		{
			return Ok((await _aggregateTableService.GetAggregateTableFieldsAsync(aggregateTable.RelativeTableId, queryHeader: true)).OrderBy((AggregateTableField o) => o.Sort));
		}
		return BadRequest("Table relative type is illegal!");
	}

	/// <summary>
	/// 设置归档表字段配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <param name="filingTableFieldsDTO"></param>
	/// <returns></returns>
	[HttpPut("filingtable/{id}/fields")]
	public async Task<IActionResult> SetFilingTableFields([FromRoute] Guid id, [FromBody] List<FilingTableFieldsDTO> filingTableFieldsDTO)
	{
		if (filingTableFieldsDTO == null)
		{
			throw new ArgumentNullException("filingTableFieldsDTO");
		}
		FilingTable filingTable = await _filingTableService.GetFilingTableAsync(id);
		if (filingTable == null)
		{
			return BadRequest("表不存在");
		}
		foreach (FilingTableFieldsDTO item in filingTableFieldsDTO)
		{
			if (string.IsNullOrWhiteSpace(item.FieldName))
			{
				return BadRequest("字段名称不能为空");
			}
			if (item.FieldName.Contains(' '))
			{
				return BadRequest("字段名称不能包含空格");
			}
			if (_dataConfigService.MatchedSpecialCharacters(item.FieldName))
			{
				return BadRequest("字段名称不能包含特殊字符");
			}
			if (_dataConfigService.MatchedNumberHead(item.FieldName))
			{
				return BadRequest("字段名称不能以数字开头");
			}
			if (_dataConfigService.MatchedFunction(item.FieldName))
			{
				return BadRequest("字段名称不能包含函数名");
			}
			if (filingTable.TableType == FilingTableTypes.Normal && string.IsNullOrWhiteSpace(item.AssociatedVariable) && string.IsNullOrWhiteSpace(item.Formula))
			{
				return BadRequest("关联变量/计算公式不能为空");
			}
		}
		if (filingTableFieldsDTO.GroupBy((FilingTableFieldsDTO o) => o.FieldName, StringComparer.CurrentCultureIgnoreCase).Any((IGrouping<string, FilingTableFieldsDTO> p) => p.Count() > 1))
		{
			return BadRequest("字段名称不可重复(不区分大小写)");
		}
		int sort = 0;
		List<FilingTableField> filingTableFields = filingTableFieldsDTO.Select((FilingTableFieldsDTO item) => new FilingTableField
		{
			Id = item.Id,
			FilingTableId = id,
			AssociatedVariable = (item.AssociatedVariable ?? string.Empty),
			FieldName = (item.FieldName ?? string.Empty),
			FieldType = (Enum.TryParse<FieldType>(item.FieldType.ToString(), out var result) ? result : FieldType.Unknow),
			Formula = (item.Formula ?? string.Empty),
			Sort = ++sort,
			DefaultValue = item.DefaultValue,
			IsIndex = (item.IsIndex == true),
			Length = item.Length,
			Nullable = (item.Nullable ?? true),
			Order = item.Order.GetValueOrDefault(),
			Remark = item.Remark
		}).ToList();
		await _filingTableService.SetFilingTableFieldsAsync(id, filingTableFields);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return await GetFilingTableFields(id);
	}

	/// <summary>
	/// 获取归档表触发配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/{id}/triggers")]
	public async Task<IActionResult> GetFilingTableTriggers([FromRoute] Guid id)
	{
		List<FilingTableTrigger> filingTableTriggers = await _filingTableService.GetFilingTableTriggersAsync(id);
		IEnumerable<Guid> source = filingTableTriggers.Where((FilingTableTrigger o) => o.TriggerType == TriggerType.报警触发 && o.AlarmPointIds != null).SelectMany((FilingTableTrigger o) => o.AlarmPointIds ?? Array.Empty<Guid>());
		IEnumerable<AlarmPoint> alarmPoints = await _alarmPointService.GetListAsync(source.ToList());
		filingTableTriggers?.ForEach((FilingTableTrigger item) =>
		{
			if (item.TriggerType == TriggerType.报警触发 && item.AlarmPointIds != null)
			{
				IEnumerable<AlarmPoint> source2 = alarmPoints.Where((AlarmPoint o) => item.AlarmPointIds.Contains(o.Id));
				item.Condition = string.Join('、', source2.Select((AlarmPoint o) => o.Name));
			}
			if (item.TriggerType == TriggerType.变化触发 && item.Variables != null)
			{
				item.Condition = string.Join('、', item.Variables);
			}
		});
		return Ok(filingTableTriggers);
	}

	/// <summary>
	/// 设置归档表触发配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <param name="filingTableTriggersDTO"></param>
	/// <returns></returns>
	[HttpPut("filingtable/{id}/triggers")]
	public async Task<IActionResult> SetFilingTableTriggers([FromRoute] Guid id, [FromBody] List<FilingTableTriggersDTO> filingTableTriggersDTO)
	{
		if (filingTableTriggersDTO == null)
		{
			throw new ArgumentNullException("filingTableTriggersDTO");
		}
		List<FilingTableTrigger> list = new List<FilingTableTrigger>();
		foreach (FilingTableTriggersDTO item in filingTableTriggersDTO)
		{
			TriggerType result = (Enum.TryParse<TriggerType>(item.TriggerType.ToString(), out result) ? result : TriggerType.Unknow);
			switch (result)
			{
			case TriggerType.定时触发:
			{
				if (!DateTime.TryParse(item.EffectiveDateTime, out var result4))
				{
					return BadRequest("请填写触发时间");
				}
				if (item.FrequencyValue < 1)
				{
					return BadRequest("重复频率不能少于1");
				}
				if (item.FrequencyValue > 9999)
				{
					return BadRequest("重复频率不能大于9999");
				}
				if (item.MatchAll && string.IsNullOrWhiteSpace(item.Condition))
				{
					return BadRequest("触发动作不能为空");
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					EffectiveDateTime = result4,
					FrequencyValue = item.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(item.FrequencyUnit.ToString(), out var result5) ? result5 : TimeUnit.Unknow),
					MatchAll = item.MatchAll,
					Condition = item.Condition
				});
				break;
			}
			case TriggerType.变量触发:
			{
				if (string.IsNullOrWhiteSpace(item.Condition))
				{
					return BadRequest("触发动作不能为空");
				}
				if (item.FrequencyCheck)
				{
					if (item.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (item.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					Condition = item.Condition,
					ConditionDetail = (Enum.TryParse<ConditionDetail>(item.ConditionDetail.ToString(), out var result6) ? result6 : ConditionDetail.Unknow),
					MatchAll = item.MatchAll,
					FrequencyCheck = item.FrequencyCheck,
					FrequencyValue = item.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(item.FrequencyUnit.ToString(), out var result7) ? result7 : TimeUnit.Unknow),
					EffectiveDateTime = DateTime.Now
				});
				break;
			}
			case TriggerType.外设触发:
			{
				if (item.DeviceData == null || item.DeviceData.Count == 0)
				{
					return BadRequest("请选择外设");
				}
				if (item.FrequencyCheck)
				{
					if (item.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (item.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					Condition = item.Condition,
					ConditionDetail = (Enum.TryParse<ConditionDetail>(item.ConditionDetail.ToString(), out var result2) ? result2 : ConditionDetail.Unknow),
					MatchAll = item.MatchAll,
					FrequencyCheck = item.FrequencyCheck,
					FrequencyValue = item.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(item.FrequencyUnit.ToString(), out var result3) ? result3 : TimeUnit.Unknow),
					DeviceData = item.DeviceData
				});
				break;
			}
			case TriggerType.字段触发:
				if (item.MatchAll && string.IsNullOrWhiteSpace(item.Condition))
				{
					return BadRequest("触发动作不能为空");
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					Condition = item.Condition,
					MatchAll = item.MatchAll
				});
				break;
			case TriggerType.报警触发:
			{
				if (item.AlarmPointIds == null || !item.AlarmPointIds.Any())
				{
					return BadRequest("请选择报警点");
				}
				if (item.FrequencyCheck)
				{
					if (item.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (item.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					AlarmPointIds = item.AlarmPointIds.Distinct().ToArray(),
					FrequencyCheck = item.FrequencyCheck,
					FrequencyValue = item.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(item.FrequencyUnit.ToString(), out var result8) ? result8 : TimeUnit.Unknow)
				});
				break;
			}
			case TriggerType.变化触发:
				if (item.Variables == null || item.Variables.Count == 0)
				{
					return BadRequest("请选择变量点");
				}
				list.Add(new FilingTableTrigger
				{
					FilingTableId = id,
					TriggerType = result,
					Variables = item.Variables
				});
				break;
			}
		}
		await _filingTableService.SetFilingTableTriggersAsync(id, list);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 更新基础数据表的唯一标识字段
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <param name="uniqueColumnId">唯一标识字段ID</param>
	/// <returns></returns>
	[HttpPut("filingtable/{id}/unique-column")]
	public async Task<IActionResult> UpdateUniqueColumn([FromRoute] Guid id, [FromBody] string? uniqueColumnId)
	{
		await _filingTableService.UpdateUniqueColumnAsync(id, uniqueColumnId);
		return Ok();
	}

	/// <summary>
	/// 获得基础数据表的唯一标识字段
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/{id}/unique-column")]
	public async Task<IActionResult> GetUniqueColumn([FromRoute] Guid id)
	{
		FilingTable filingTable = await _filingTableService.GetFilingTableAsync(id);
		if (filingTable == null)
		{
			return BadRequest("表不存在");
		}
		var result = new
		{
			UniqueColumnId = string.Empty,
			UniqueColumnName = string.Empty
		};
		if (string.IsNullOrWhiteSpace(filingTable.UniqueColumnId))
		{
			return Ok(result);
		}
		FilingTableField filingTableField = await _filingTableService.GetFilingTableFieldAsync(filingTable.UniqueColumnId);
		if (filingTableField == null)
		{
			return Ok(result);
		}
		result = new
		{
			UniqueColumnId = filingTableField.Id,
			UniqueColumnName = filingTableField.FieldName
		};
		return Ok(result);
	}

	/// <summary>
	/// 公式验证
	/// </summary>
	/// <param name="formulaDTO"></param>
	/// <returns></returns>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	[HttpPost("filingtable/formular/validate")]
	public IActionResult FormulaValidate([FromBody] FormulaDTO formulaDTO)
	{
		if (formulaDTO == null)
		{
			throw new ArgumentNullException("formulaDTO");
		}
		(bool, string) tuple = _formulaValidator.Validate(formulaDTO.Formula);
		return Ok(new
		{
			pass = tuple.Item1,
			msg = tuple.Item2
		});
	}

	/// <summary>
	/// 获取所有聚合表
	/// </summary>
	/// <returns></returns>
	[HttpGet("aggregatetable")]
	public async Task<IActionResult> GetAggregateTables()
	{
		return Ok((await _aggregateTableService.GetAggregateTablesAsync()).FillInTypes());
	}

	/// <summary>
	/// 获取聚合表
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("aggregatetable/{id}")]
	public async Task<IActionResult> GetAggregateTable([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		string relativeTableName = string.Empty;
		if (aggregateTable.RelativeTableId != Guid.Empty)
		{
			switch (aggregateTable.RelativeType)
			{
			case NodeType.FilingTable:
			case NodeType.Business:
				relativeTableName = (await _filingTableService.GetFilingTableAsync(aggregateTable.RelativeTableId))?.Name;
				break;
			case NodeType.AggregateTable:
				relativeTableName = (await _aggregateTableService.GetAggregateTableAsync(aggregateTable.RelativeTableId))?.Name;
				break;
			}
		}
		return Ok(new
		{
			Id = aggregateTable.Id,
			FolderId = aggregateTable.FolderId,
			RelativeTableId = aggregateTable.RelativeTableId,
			RelativeType = aggregateTable.RelativeType,
			Name = aggregateTable.Name,
			CreateDateTime = aggregateTable.CreateDateTime,
			PreConditionType = aggregateTable.PreConditionType,
			RelativeTableName = relativeTableName
		});
	}

	/// <summary>
	/// 增加聚合表
	/// </summary>
	/// <param name="addAggregateTableDTO"></param>
	/// <returns></returns>
	[HttpPost("aggregatetable")]
	[ProducesResponseType(typeof(AggregateTable), 200)]
	public async Task<IActionResult> AddAggregateTable([FromBody] AddAggregateTableDTO addAggregateTableDTO)
	{
		AggregateTable aggregateTable = await _aggregateTableService.AddAggregateTableAsync(addAggregateTableDTO.FolderId, addAggregateTableDTO.TableId, Enum.TryParse<NodeType>(addAggregateTableDTO.NodeType.ToString(), out var result) ? result : NodeType.Unknow, addAggregateTableDTO.Name, addAggregateTableDTO.Sort, (AggregateTable table) =>
		{
			table.OperationMode = SelectMode.Include;
			table.OperationTypes = new List<OperationType>
			{
				OperationType.停用,
				OperationType.数据备份,
				OperationType.数据清除,
				OperationType.重命名,
				OperationType.编辑,
				OperationType.创建副本,
				OperationType.删除,
				OperationType.启用
			};
		});
		if (_appEnvironment.RunMode == AppMode.Editor)
		{
			aggregateTable.OperationTypes.Add(OperationType.重置初始化);
		}
		return Ok(aggregateTable?.FillInTypes());
	}

	/// <summary>
	/// 删除聚合表
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpDelete("aggregatetable/{id}")]
	public async Task<IActionResult> DeleteAggregateTable([FromRoute] Guid id)
	{
		List<Guid> deleted = await _aggregateTableService.DeleteAggregateTableAsync(id);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok(deleted);
	}

	/// <summary>
	/// 重命名聚合表
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="renameAggregateTableDTO"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/name")]
	public async Task<IActionResult> RenameAggregateTable([FromRoute] Guid id, [FromBody] RenameAggregateTableDTO renameAggregateTableDTO)
	{
		return Ok((await _aggregateTableService.RenameAggregateTableAsync(id, renameAggregateTableDTO.Name ?? string.Empty))?.FillInTypes());
	}

	/// <summary>
	/// 编辑聚合表
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="editAggregateTableDTO"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}")]
	public async Task<IActionResult> EditAggregateTable([FromRoute] Guid id, [FromBody] EditAggregateTableDTO editAggregateTableDTO)
	{
		return Ok((await _aggregateTableService.EditAggregateTableAsync(id, editAggregateTableDTO.Name ?? string.Empty))?.FillInTypes());
	}

	/// <summary>
	/// 获取聚合表字段配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("aggregatetable/{id}/fields")]
	public async Task<IActionResult> GetAggregateTableFields([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		List<AggregateTableField> aggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(id, queryHeader: false);
		_aggregateTableService.DeFormularExchange(aggregateTableFields, removeBrackets: false);
		string[] relativeFieldIds = aggregateTableFields.Select((AggregateTableField o) => o.RelativeFieldId ?? string.Empty).ToArray();
		List<FilingTableField> relativeFilingTableFields = await _filingTableService.GetFilingTableFieldsAsync(relativeFieldIds);
		_filingTableService.DeFormularExchange(relativeFilingTableFields, removeBrackets: false);
		List<AggregateTableField> relativeAggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(relativeFieldIds);
		_aggregateTableService.DeFormularExchange(relativeAggregateTableFields, removeBrackets: false);
		var value = from item in aggregateTableFields
			orderby item.Sort
			select new
			{
				Id = (item.Id ?? string.Empty),
				AggregateTableId = item.AggregateTableId,
				FieldName = item.FieldName,
				FilingTableFieldId = item.RelativeFieldId,
				FilingTableFieldName = (((aggregateTable.RelativeType != NodeType.FilingTable && aggregateTable.RelativeType != NodeType.Business) ? relativeAggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.RelativeFieldId)?.FieldName : relativeFilingTableFields.FirstOrDefault((FilingTableField o) => o.Id == item.RelativeFieldId)?.FieldName) ?? item.RelativeFieldId),
				Formula = item.Formula,
				GroupType = item.GroupType,
				HandleType = item.HandleType,
				FieldType = item.FieldType,
				Sort = item.Sort,
				Length = item.Length,
				IsMultipleLanguage = item.IsMultipleLanguage
			};
		return Ok(value);
	}

	/// <summary>
	/// 获取聚合表字段配置(数据表header)
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpGet("aggregatetable/{id}/headers")]
	public async Task<IActionResult> GetAggregateTableHeaders([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		List<AggregateTableField> aggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(id, queryHeader: true);
		_aggregateTableService.DeFormularExchange(aggregateTableFields, removeBrackets: false);
		string[] relativeFieldIds = aggregateTableFields.Select((AggregateTableField o) => o.RelativeFieldId ?? string.Empty).ToArray();
		List<FilingTableField> relativeFilingTableFields = await _filingTableService.GetFilingTableFieldsAsync(relativeFieldIds);
		_filingTableService.DeFormularExchange(relativeFilingTableFields, removeBrackets: false);
		List<AggregateTableField> relativeAggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(relativeFieldIds);
		_aggregateTableService.DeFormularExchange(relativeAggregateTableFields, removeBrackets: false);
		var value = from item in aggregateTableFields
			orderby item.Sort
			select new
			{
				Id = (item.Id ?? string.Empty),
				AggregateTableId = item.AggregateTableId,
				FieldName = item.FieldName,
				FilingTableFieldId = item.RelativeFieldId,
				FilingTableFieldName = ((aggregateTable.RelativeType != NodeType.FilingTable) ? relativeAggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.RelativeFieldId)?.FieldName : relativeFilingTableFields.FirstOrDefault((FilingTableField o) => o.Id == item.RelativeFieldId)?.FieldName),
				Formula = item.Formula,
				GroupType = item.GroupType,
				HandleType = item.HandleType,
				FieldType = item.FieldType,
				Sort = item.Sort,
				IsMultipleLanguage = item.IsMultipleLanguage
			};
		return Ok(value);
	}

	/// <summary>
	/// 设置聚合表字段配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="aggregateTableFieldsDTO"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/fields")]
	public async Task<IActionResult> SetAggregateTableFields([FromRoute] Guid id, [FromBody] List<AggregateTableFieldsDTO> aggregateTableFieldsDTO)
	{
		if (aggregateTableFieldsDTO == null)
		{
			throw new ArgumentNullException("aggregateTableFieldsDTO");
		}
		foreach (AggregateTableFieldsDTO item in aggregateTableFieldsDTO)
		{
			if (string.IsNullOrWhiteSpace(item.FieldName))
			{
				return BadRequest("字段名称不能为空");
			}
			if (item.FieldName.Contains(' '))
			{
				return BadRequest("字段名称不能包含空格");
			}
			if (string.IsNullOrWhiteSpace(item.FilingTableFieldId) && string.IsNullOrWhiteSpace(item.Formula))
			{
				return BadRequest("关联字段/计算公式不能为空");
			}
			if (string.IsNullOrWhiteSpace(item.Formula) && item.HandleType <= 0)
			{
				return BadRequest("请选择处理方式");
			}
			if (_dataConfigService.MatchedSpecialCharacters(item.FieldName))
			{
				return BadRequest("字段名称不能包含特殊字符");
			}
			if (_dataConfigService.MatchedNumberHead(item.FieldName))
			{
				return BadRequest("字段名称不能以数字开头");
			}
			if (_dataConfigService.MatchedFunction(item.FieldName))
			{
				return BadRequest("字段名称不能包含函数名");
			}
		}
		if (aggregateTableFieldsDTO.GroupBy((AggregateTableFieldsDTO o) => o.FieldName, StringComparer.CurrentCultureIgnoreCase).Any((IGrouping<string, AggregateTableFieldsDTO> p) => p.Count() > 1))
		{
			return BadRequest("字段名称不可重复(不区分大小写)");
		}
		if (aggregateTableFieldsDTO.All((AggregateTableFieldsDTO o) => o.GroupType == 1))
		{
			return BadRequest("缺少汇总字段");
		}
		if (aggregateTableFieldsDTO.All((AggregateTableFieldsDTO o) => o.GroupType == 2))
		{
			return BadRequest("缺少分组字段");
		}
		int sort = 0;
		List<AggregateTableField> aggregateTableFields = aggregateTableFieldsDTO.Select((AggregateTableFieldsDTO item) => new AggregateTableField
		{
			Id = (item.Id ?? string.Empty),
			AggregateTableId = id,
			FieldName = (item.FieldName ?? string.Empty),
			RelativeFieldId = item.FilingTableFieldId,
			Formula = (item.Formula ?? string.Empty),
			GroupType = (Enum.TryParse<GroupType>(item.GroupType.ToString(), out var result) ? result : GroupType.Unknow),
			HandleType = (Enum.TryParse<HandleType>(item.HandleType.ToString(), out var result2) ? result2 : HandleType.Unknow),
			FieldType = (Enum.TryParse<FieldType>(item.FieldType.ToString(), out var result3) ? result3 : FieldType.Unknow),
			Sort = ++sort,
			DefaultValue = item.DefaultValue,
			IsIndex = (item.IsIndex == true),
			Length = item.Length,
			Nullable = (item.Nullable ?? true),
			Order = item.Order.GetValueOrDefault(),
			Remark = item.Remark
		}).ToList();
		await _aggregateTableService.SetAggregateTableFieldsAsync(id, aggregateTableFields);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 获取聚合表过滤条件配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("aggregatetable/{id}/filters")]
	public async Task<IActionResult> GetAggregateTableFilters([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		List<AggregateTableFilter> aggregateTableFilters = await _aggregateTableService.GetAggregateTableFilterAsync(id);
		string[] aggregateFieldIds = aggregateTableFilters.Select((AggregateTableFilter o) => o.AggregateTableFieldId ?? string.Empty).ToArray();
		await _aggregateTableService.GetAggregateTableFieldsAsync(aggregateFieldIds);
		var value = new
		{
			PreCondition = (int)aggregateTable.PreConditionType,
			Items = aggregateTableFilters.Select((AggregateTableFilter item) => new
			{
				AggregateTableFieldId = item.AggregateTableFieldId,
				ConditionType = (int)item.ConditionType,
				Content = item.Content,
				CustomUnit = (int)item.CustomUnit,
				CustomValue = item.CustomValue,
				FieldType = item.FieldType
			})
		};
		return Ok(value);
	}

	/// <summary>
	/// 设置聚合表过滤条件配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="aggregateTableFiltersDTO"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/filters")]
	public async Task<IActionResult> SetAggregateTableFilters([FromRoute] Guid id, [FromBody] AggregateTableFiltersDTO aggregateTableFiltersDTO)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		aggregateTable.PreConditionType = (Enum.TryParse<PreConditionType>(aggregateTableFiltersDTO.PreCondition.ToString(), out var result) ? result : PreConditionType.所有);
		await _aggregateTableService.UpdateAggregateTableAsync(aggregateTable);
		List<AggregateTableFilter> aggregateTableFilters = aggregateTableFiltersDTO.Items.Select((AggregateTableFilterItemsDTO item) => new AggregateTableFilter
		{
			AggregateTableId = id,
			AggregateTableFieldId = item.AggregateTableFieldId,
			ConditionType = (Enum.TryParse<AggregateTableConditionType>(item.ConditionType.ToString(), out var result2) ? result2 : AggregateTableConditionType.Unknow),
			Content = (item.Content ?? string.Empty),
			CustomValue = item.CustomValue,
			CustomUnit = (Enum.TryParse<TimeUnit>(item.CustomUnit.ToString(), out var result3) ? result3 : TimeUnit.Unknow),
			FieldType = (Enum.TryParse<FieldType>(item.FieldType.ToString(), out var result4) ? result4 : FieldType.Unknow)
		}).ToList();
		await _aggregateTableService.SetAggregateTableFilterAsync(id, aggregateTableFilters);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 获取聚合表触发配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("aggregatetable/{id}/triggers")]
	public async Task<IActionResult> GetAggregateTableTriggers([FromRoute] Guid id)
	{
		if (await _aggregateTableService.GetAggregateTableAsync(id) == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		List<AggregateTableTrigger> source = await _aggregateTableService.GetAggregateTableTriggersAsync(id);
		return Ok(new
		{
			RealTime = source.Any((AggregateTableTrigger o) => o.TriggerType == TriggerType.实时触发),
			Triggers = source.Where((AggregateTableTrigger o) => o.TriggerType != TriggerType.实时触发).ToList()
		});
	}

	/// <summary>
	/// 初始化聚合表的数据
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/init")]
	public async Task<IActionResult> InitAggregateTableTriggers([FromRoute] Guid id)
	{
		return Ok(await _aggregateTableService.SyncTableDataAsync(id));
	}

	/// <summary>
	/// 重置聚合表的数据
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/reset")]
	public async Task<IActionResult> ResetData([FromRoute] Guid id)
	{
		await _aggregateTableService.ResetDataAsync(id);
		return Ok();
	}

	/// <summary>
	/// 设置聚合表触发配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="aggregateTableTriggersDTO"></param>
	/// <returns></returns>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	/// <exception cref="T:System.Exception"></exception>
	[HttpPut("aggregatetable/{id}/triggers")]
	public async Task<IActionResult> SetAggregateTableTriggers([FromRoute] Guid id, [FromBody] AggregateTableTriggersDTO aggregateTableTriggersDTO)
	{
		if (aggregateTableTriggersDTO == null)
		{
			throw new ArgumentNullException("aggregateTableTriggersDTO");
		}
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		await _aggregateTableService.UpdateAggregateTableAsync(aggregateTable);
		bool realTime = aggregateTableTriggersDTO.RealTime;
		List<AggregateTableTrigger> list = new List<AggregateTableTrigger>();
		if (realTime)
		{
			list.Add(new AggregateTableTrigger
			{
				AggregateTableId = id,
				TriggerType = TriggerType.实时触发,
				Condition = string.Empty
			});
		}
		foreach (FilingTableTriggersDTO trigger in aggregateTableTriggersDTO.Triggers)
		{
			TriggerType result = (Enum.TryParse<TriggerType>(trigger.TriggerType.ToString(), out result) ? result : TriggerType.Unknow);
			switch (result)
			{
			case TriggerType.定时触发:
			{
				DateTime? effectiveDateTime = null;
				if (!realTime)
				{
					if (!DateTime.TryParse(trigger.EffectiveDateTime, out var result4))
					{
						return BadRequest("请填写触发时间");
					}
					effectiveDateTime = result4;
					if (trigger.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (trigger.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
					if (trigger.MatchAll && string.IsNullOrWhiteSpace(trigger.Condition))
					{
						return BadRequest("触发动作不能为空");
					}
				}
				list.Add(new AggregateTableTrigger
				{
					AggregateTableId = id,
					TriggerType = result,
					EffectiveDateTime = effectiveDateTime,
					FrequencyValue = trigger.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(trigger.FrequencyUnit.ToString(), out var result5) ? result5 : TimeUnit.Unknow),
					MatchAll = trigger.MatchAll,
					Condition = trigger.Condition,
					IsEnable = !realTime
				});
				break;
			}
			case TriggerType.变量触发:
			{
				if (!realTime)
				{
					if (string.IsNullOrWhiteSpace(trigger.Condition))
					{
						return BadRequest("触发动作不能为空");
					}
					if (trigger.FrequencyCheck)
					{
						if (trigger.FrequencyValue < 1)
						{
							return BadRequest("重复频率不能少于1");
						}
						if (trigger.FrequencyValue > 9999)
						{
							return BadRequest("重复频率不能大于9999");
						}
					}
				}
				list.Add(new AggregateTableTrigger
				{
					AggregateTableId = id,
					TriggerType = result,
					Condition = trigger.Condition,
					ConditionDetail = (Enum.TryParse<ConditionDetail>(trigger.ConditionDetail.ToString(), out var result6) ? result6 : ConditionDetail.Unknow),
					MatchAll = trigger.MatchAll,
					FrequencyCheck = trigger.FrequencyCheck,
					FrequencyValue = trigger.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(trigger.FrequencyUnit.ToString(), out var result7) ? result7 : TimeUnit.Unknow),
					IsEnable = !realTime
				});
				break;
			}
			case TriggerType.外设触发:
			{
				if (trigger.DeviceData == null || trigger.DeviceData.Count == 0)
				{
					return BadRequest("请选择外设");
				}
				if (trigger.FrequencyCheck)
				{
					if (trigger.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (trigger.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new AggregateTableTrigger
				{
					AggregateTableId = id,
					TriggerType = result,
					Condition = trigger.Condition,
					ConditionDetail = (Enum.TryParse<ConditionDetail>(trigger.ConditionDetail.ToString(), out var result2) ? result2 : ConditionDetail.Unknow),
					MatchAll = trigger.MatchAll,
					FrequencyCheck = trigger.FrequencyCheck,
					FrequencyValue = trigger.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(trigger.FrequencyUnit.ToString(), out var result3) ? result3 : TimeUnit.Unknow),
					IsEnable = !realTime,
					DeviceData = trigger.DeviceData
				});
				break;
			}
			}
		}
		await _aggregateTableService.SetAggregateTableTriggersAsync(id, list);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 获取函数说明
	/// </summary>
	/// <returns></returns>
	[HttpGet("ProcessingMethods")]
	public async Task<IActionResult> GetProcessingMethods([FromQuery] string? incompatibleTag)
	{
		List<MethodDescription> list = _processingMethodDescriptionService.MethodDescriptions;
		if (!string.IsNullOrEmpty(incompatibleTag))
		{
			list = list.Where((MethodDescription p) => !p.IncompatibleTags.Select((string text) => text.ToUpper()).Contains(incompatibleTag.ToUpper())).ToList();
		}
		return Ok(list);
	}

	private async Task<List<StringIdFolderNode>> GetConnectionAsync(TableOperationType operationType)
	{
		if (operationType == TableOperationType.Import)
		{
			return new List<StringIdFolderNode>();
		}
		List<DataSetNode> list = (await _dataSetProviderFactory.GetDataSetTreeAsync("connection")).ToList();
		List<StringIdFolderNode> list2 = new List<StringIdFolderNode>();
		foreach (DataSetNode item in list)
		{
			StringIdFolderNode stringIdFolderNode = ToStringIdFolderNode(item, NodeType.Folder);
			IEnumerable<StringIdFolderNode> source = item.Children.Select((DataSetNode a) => ToStringIdFolderNode(a, NodeType.Connection));
			stringIdFolderNode.Children = source.ToArray();
			list2.Add(stringIdFolderNode);
		}
		return list2;
	}

	private StringIdFolderNode ToStringIdFolderNode(DataSetNode item, NodeType nodeType)
	{
		return new StringIdFolderNode
		{
			Id = item.Id,
			Enable = true,
			Name = item.Name,
			NodeType = nodeType
		};
	}

	private void CleanEmptyFolder(FolderNode node)
	{
		if (node.Children != null && node.Children.Length != 0)
		{
			node.Children = node.Children.Where((FolderNode o) => o.NodeType != NodeType.Folder || (o.Children != null && o.Children.Length != 0)).ToArray();
			FolderNode[] children = node.Children;
			foreach (FolderNode node2 in children)
			{
				CleanEmptyFolder(node2);
			}
		}
	}

	private async Task GeneFolderTreeAsync(FolderNode node, TableOperationType operationType = TableOperationType.Select, bool ignoreSystemTable = false)
	{
		List<FolderNode> children = new List<FolderNode>();
		if (node.NodeType == NodeType.Folder)
		{
			List<Folder> folderChildren = await _folderService.GetFolderChildrenAsync(node.Id);
			List<FilingTable> filingTableChildren = await _filingTableService.GetFilingTablesAsync(node.Id);
			List<AggregateTable> list = await _aggregateTableService.GetAggregateTablesAsync(node.Id);
			folderChildren.ForEach((Folder item) =>
			{
				children.Add(new FolderNode
				{
					Id = item.Id,
					Name = (item.Name ?? string.Empty),
					ParentId = node.Id,
					NodeType = NodeType.Folder,
					Sort = item.Sort,
					Enable = true,
					Operations = item.Operations().Cast<int>().ToArray()
				});
			});
			if (operationType == TableOperationType.Import || operationType == TableOperationType.Insert || operationType == TableOperationType.Update || operationType == TableOperationType.Delete)
			{
				filingTableChildren.ForEach((FilingTable item) =>
				{
					if ((!ignoreSystemTable || item.Operations().Any()) && item.TableType == FilingTableTypes.Business)
					{
						children.Add(new FolderNode
						{
							Id = item.Id,
							Name = (item.Name ?? string.Empty),
							ParentId = node.Id,
							NodeType = NodeType.Business,
							Sort = item.Sort,
							Enable = item.Enable,
							Operations = item.Operations().Cast<int>().ToArray(),
							Functions = item.Functions().Cast<int>().ToArray()
						});
					}
				});
			}
			else
			{
				filingTableChildren.ForEach((FilingTable item) =>
				{
					if (!ignoreSystemTable || item.Operations().Any())
					{
						children.Add(new FolderNode
						{
							Id = item.Id,
							Name = (item.Name ?? string.Empty),
							ParentId = node.Id,
							NodeType = ((item.TableType == FilingTableTypes.Business) ? NodeType.Business : NodeType.FilingTable),
							Sort = item.Sort,
							Enable = item.Enable,
							Operations = item.Operations().Cast<int>().ToArray(),
							Functions = item.Functions().Cast<int>().ToArray()
						});
					}
				});
				if (operationType == TableOperationType.Select || operationType == TableOperationType.Export)
				{
					list.ForEach((AggregateTable item) =>
					{
						if (!ignoreSystemTable || item.Operations().Any())
						{
							FolderNode folderNode = new FolderNode
							{
								Id = item.Id,
								Name = (item.Name ?? string.Empty),
								ParentId = node.Id,
								NodeType = NodeType.AggregateTable,
								Sort = item.Sort,
								Enable = item.Enable,
								Operations = item.Operations().Cast<int>().ToArray(),
								Functions = item.Functions().Cast<int>().ToArray()
							};
							if (_appEnvironment.RunMode == AppMode.Editor)
							{
								List<int> list2 = folderNode.Operations.ToList();
								list2.Add(9);
								folderNode.Operations = list2.ToArray();
							}
							children.Add(folderNode);
						}
					});
				}
			}
		}
		foreach (FolderNode item in children)
		{
			await GeneFolderTreeAsync(item, operationType);
		}
		node.Children = children.OrderBy((FolderNode o) => o.Sort).ToArray();
	}

	private async Task<DataSetNode> GetConnectionNode(string id)
	{
		return GetConnectionNode(id, await _dataSetProviderFactory.GetProvider("connection", id).GetDataTableTreeAsync()) ?? throw new KeyNotFoundException();
	}

	private DataSetNode? GetConnectionNode(string id, IEnumerable<DataSetNode> nodes)
	{
		foreach (DataSetNode node in nodes)
		{
			if (node.IsFolder)
			{
				DataSetNode connectionNode = GetConnectionNode(id, node.Children);
				if (connectionNode != null)
				{
					return connectionNode;
				}
			}
			if (node.Id == id)
			{
				return node;
			}
		}
		return null;
	}

	/// <summary>
	/// 导出归档表字段配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <returns></returns>
	[HttpGet("filingtable/{id}/fields/export")]
	public async Task<IActionResult> ExportFilingTableFields([FromRoute] Guid id)
	{
		List<FilingTableField> list = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: false);
		_filingTableService.DeFormularExchange(list, removeBrackets: false);
		List<FilingTableFieldExcelDto> dtos = list.OrderBy((FilingTableField o) => o.Sort).Select(FilingFieldFromEntity).ToList();
		return await ExportFilingTableFields(dtos);
	}

	/// <summary>
	/// 导入归档表字段配置
	/// </summary>
	/// <param name="id">归档表id</param>
	/// <param name="file">Excel文件</param>
	/// <returns></returns>
	[HttpPut("filingtable/{id}/fields/import")]
	public async Task<IActionResult> ImportFilingTableFields([FromRoute] Guid id, [FromForm] IFormFile file)
	{
		FilingTable table = await _filingTableService.GetFilingTableAsync(id);
		if (table == null)
		{
			return BadRequest("表不存在");
		}
		using MemoryStream stream = new MemoryStream();
		await file.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		IEnumerable<IDictionary<string, object>> source = (await stream.QueryAsync()).Skip(5).Cast<IDictionary<string, object>>();
		List<FilingTableFieldExcelDto> dtos = source.Where((IDictionary<string, object> t) => !IsEmptyRow(t)).Select(FilingFieldFromDictionary).ToList();
		List<FilingTableField> source2 = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: false);
		List<FilingTableField> list = new List<FilingTableField>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int num = 0; num < dtos.Count; num++)
		{
			FilingTableFieldExcelDto dto = dtos[num];
			string text = "第" + (num + 1) + "行出现错误：";
			if (string.IsNullOrWhiteSpace(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能为空");
			}
			if (dto.FieldName.Contains(' '))
			{
				return BadRequest(text + "字段名称不能包含空格");
			}
			if (_dataConfigService.MatchedSpecialCharacters(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含特殊字符");
			}
			if (_dataConfigService.MatchedNumberHead(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能以数字开头");
			}
			if (_dataConfigService.MatchedFunction(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含函数名");
			}
			if (string.IsNullOrWhiteSpace(dto.FieldType))
			{
				return BadRequest(text + "字段类型不能为空");
			}
			if (!hashSet.Add(dto.FieldName))
			{
				return BadRequest(text + "字段名称重复");
			}
			if (!Enum.TryParse<FieldType>(dto.FieldType, out var result))
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			if (result == FieldType.Unknow)
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			int? length = null;
			if (result == FieldType.文本 && !string.IsNullOrWhiteSpace(dto.Length))
			{
				if (int.TryParse(dto.Length, out var result2) && result2 <= 0)
				{
					return BadRequest(text + "长度必须大于0");
				}
				length = result2;
			}
			if (table.TableType == FilingTableTypes.Normal)
			{
				if (string.IsNullOrWhiteSpace(dto.AssociatedVariable) && string.IsNullOrWhiteSpace(dto.Formula))
				{
					return BadRequest(text + "关联变量/计算公式不能为空");
				}
				if (!string.IsNullOrWhiteSpace(dto.AssociatedVariable) && !string.IsNullOrWhiteSpace(dto.Formula))
				{
					return BadRequest(text + "关联变量/计算公式不能同时配置");
				}
			}
			string id2 = null;
			FilingTableField filingTableField = source2.FirstOrDefault((FilingTableField o) => o.FieldName.Equals(dto.FieldName, StringComparison.CurrentCultureIgnoreCase));
			if (filingTableField != null)
			{
				id2 = filingTableField.Id;
			}
			list.Add(new FilingTableField
			{
				Id = id2,
				FilingTableId = id,
				FieldName = dto.FieldName,
				FieldType = result,
				Length = length,
				AssociatedVariable = (dto.AssociatedVariable ?? string.Empty),
				Formula = (dto.Formula ?? string.Empty),
				Sort = num + 5,
				IsIndex = (filingTableField?.IsIndex ?? false),
				Nullable = (filingTableField?.Nullable ?? true),
				IsMultipleLanguage = false
			});
		}
		if (dtos.GroupBy((FilingTableFieldExcelDto o) => o.FieldName, StringComparer.CurrentCultureIgnoreCase).Any((IGrouping<string, FilingTableFieldExcelDto> p) => p.Count() > 1))
		{
			return BadRequest("字段名称不可重复(不区分大小写)");
		}
		await _filingTableService.SetFilingTableFieldsAsync(id, list, deleteNotExists: false);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 导出聚合表字段配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <returns></returns>
	[HttpGet("aggregatetable/{id}/fields/export")]
	public async Task<IActionResult> ExportAggregateTableFields([FromRoute] Guid id)
	{
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		List<AggregateTableField> aggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(id, queryHeader: false);
		_aggregateTableService.DeFormularExchange(aggregateTableFields, removeBrackets: false);
		string[] relativeFieldIds = aggregateTableFields.Select((AggregateTableField o) => o.RelativeFieldId ?? string.Empty).ToArray();
		List<FilingTableField> relativeFilingTableFields = await _filingTableService.GetFilingTableFieldsAsync(relativeFieldIds);
		_filingTableService.DeFormularExchange(relativeFilingTableFields, removeBrackets: false);
		List<AggregateTableField> relativeAggregateTableFields = await _aggregateTableService.GetAggregateTableFieldsAsync(relativeFieldIds);
		_aggregateTableService.DeFormularExchange(relativeAggregateTableFields, removeBrackets: false);
		IEnumerable<AggregateTableFieldExcelDto> source = from item in aggregateTableFields
			orderby item.Sort
			select new AggregateTableFieldExcelDto
			{
				FieldName = item.FieldName,
				RelativeFieldName = (((aggregateTable.RelativeType != NodeType.FilingTable && aggregateTable.RelativeType != NodeType.Business) ? relativeAggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.RelativeFieldId)?.FieldName : relativeFilingTableFields.FirstOrDefault((FilingTableField o) => o.Id == item.RelativeFieldId)?.FieldName) ?? item.RelativeFieldId),
				Formula = item.Formula,
				GroupType = item.GroupType.ToString(),
				HandleType = item.HandleType.ToString(),
				FieldType = item.FieldType.ToString(),
				Length = (item.Length.HasValue ? item.Length.ToString() : string.Empty)
			};
		return await ExportAggregateTableFields(source.ToList());
	}

	/// <summary>
	/// 导入聚合表字段配置
	/// </summary>
	/// <param name="id">聚合表id</param>
	/// <param name="file">Excel文件</param>
	/// <returns></returns>
	[HttpPut("aggregatetable/{id}/fields/import")]
	public async Task<IActionResult> ImportAggregateTableFields([FromRoute] Guid id, [FromForm] IFormFile file)
	{
		AggregateTable table = await _aggregateTableService.GetAggregateTableAsync(id);
		if (table == null)
		{
			return BadRequest("表不存在");
		}
		using MemoryStream stream = new MemoryStream();
		await file.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		IEnumerable<IDictionary<string, object>> source = (await stream.QueryAsync()).Skip(1).Cast<IDictionary<string, object>>();
		List<AggregateTableFieldExcelDto> dtos = source.Where((IDictionary<string, object> t) => !IsEmptyRow(t)).Select(AggregateFieldFromDictionary).ToList();
		List<AggregateTableField> oldEntities = await _aggregateTableService.GetAggregateTableFieldsAsync(id, queryHeader: false);
		IDictionary<string, string> dictionary = await GetAggregateRelativeFields(table);
		List<AggregateTableField> list = new List<AggregateTableField>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int num = 0; num < dtos.Count; num++)
		{
			AggregateTableFieldExcelDto dto = dtos[num];
			string text = "第" + (num + 1) + "行出现错误：";
			if (string.IsNullOrWhiteSpace(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能为空");
			}
			if (dto.FieldName.Contains(' '))
			{
				return BadRequest(text + "字段名称不能包含空格");
			}
			if (_dataConfigService.MatchedSpecialCharacters(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含特殊字符");
			}
			if (_dataConfigService.MatchedNumberHead(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能以数字开头");
			}
			if (_dataConfigService.MatchedFunction(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含函数名");
			}
			if (string.IsNullOrWhiteSpace(dto.FieldType))
			{
				return BadRequest(text + "字段类型不能为空");
			}
			if (!hashSet.Add(dto.FieldName))
			{
				return BadRequest(text + "字段名称重复");
			}
			if (!Enum.TryParse<FieldType>(dto.FieldType, out var result))
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			if (result == FieldType.Unknow)
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			int? length = null;
			if (result == FieldType.文本 && !string.IsNullOrWhiteSpace(dto.Length))
			{
				if (int.TryParse(dto.Length, out var result2) && result2 <= 0)
				{
					return BadRequest(text + "长度必须大于0");
				}
				length = result2;
			}
			if (string.IsNullOrWhiteSpace(dto.RelativeFieldName) && string.IsNullOrWhiteSpace(dto.Formula))
			{
				return BadRequest(text + "关联字段/计算公式不能为空");
			}
			if (!string.IsNullOrWhiteSpace(dto.RelativeFieldName) && !string.IsNullOrWhiteSpace(dto.Formula))
			{
				return BadRequest(text + "关联字段/计算公式不能同时配置");
			}
			string relativeFieldId = null;
			if (!string.IsNullOrWhiteSpace(dto.RelativeFieldName))
			{
				if (!dictionary.TryGetValue(dto.RelativeFieldName, out var value))
				{
					return BadRequest(text + "关联字段不存在");
				}
				relativeFieldId = value;
			}
			GroupType groupType = GroupType.Unknow;
			HandleType handleType = HandleType.Unknow;
			if (string.IsNullOrWhiteSpace(dto.Formula))
			{
				if (!Enum.TryParse<GroupType>(dto.GroupType, out var result3))
				{
					return BadRequest(text + "分组/汇总错误");
				}
				groupType = result3;
				if (!Enum.TryParse<HandleType>(dto.HandleType, out var result4))
				{
					return BadRequest(text + "处理方式错误");
				}
				handleType = result4;
			}
			string id2 = null;
			AggregateTableField aggregateTableField = oldEntities.FirstOrDefault((AggregateTableField o) => o.FieldName.Equals(dto.FieldName, StringComparison.CurrentCultureIgnoreCase));
			if (aggregateTableField != null)
			{
				id2 = aggregateTableField.Id;
			}
			list.Add(new AggregateTableField
			{
				Id = id2,
				AggregateTableId = id,
				FieldName = dto.FieldName,
				RelativeFieldId = relativeFieldId,
				Formula = (dto.Formula ?? string.Empty),
				GroupType = groupType,
				HandleType = handleType,
				FieldType = result,
				Length = length,
				Sort = num + 5,
				IsIndex = false,
				Nullable = true
			});
		}
		if (list.GroupBy((AggregateTableField o) => o.FieldName, StringComparer.CurrentCultureIgnoreCase).Any((IGrouping<string, AggregateTableField> p) => p.Count() > 1))
		{
			return BadRequest("字段名称不可重复(不区分大小写)");
		}
		if (list.All((AggregateTableField o) => o.GroupType != GroupType.分组))
		{
			return BadRequest("缺少分级字段");
		}
		if (list.All((AggregateTableField o) => o.GroupType != GroupType.汇总))
		{
			return BadRequest("缺少汇总字段");
		}
		await _aggregateTableService.SetAggregateTableFieldsAsync(id, list, deleteNotExists: false);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	/// <summary>
	/// 导出基础表字段配置
	/// </summary>
	/// <param name="id">基础表id</param>
	/// <returns></returns>
	[HttpGet("businesstable/{id}/fields/export")]
	public async Task<IActionResult> ExportBusinessTableFields([FromRoute] Guid id)
	{
		List<FilingTableField> list = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: false);
		_filingTableService.DeFormularExchange(list, removeBrackets: false);
		List<BusinessTableFieldExcelDto> dtos = list.OrderBy((FilingTableField o) => o.Sort).Select(BusinessFieldFromEntity).ToList();
		return await ExportBusinessTableFields(dtos);
	}

	/// <summary>
	/// 导入基础表字段配置
	/// </summary>
	/// <param name="id">基础表id</param>
	/// <param name="file">Excel文件</param>
	/// <returns></returns>
	[HttpPut("businesstable/{id}/fields/import")]
	public async Task<IActionResult> ImportBusinessTableFields([FromRoute] Guid id, [FromForm] IFormFile file)
	{
		if (await _filingTableService.GetFilingTableAsync(id) == null)
		{
			return BadRequest("表不存在");
		}
		using MemoryStream stream = new MemoryStream();
		await file.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		IEnumerable<IDictionary<string, object>> source = (await stream.QueryAsync()).Skip(1).Cast<IDictionary<string, object>>();
		List<BusinessTableFieldExcelDto> dtos = source.Where((IDictionary<string, object> t) => !IsEmptyRow(t)).Select(BusinessFieldFromDictionary).ToList();
		List<FilingTableField> source2 = await _filingTableService.GetFilingTableFieldsAsync(id, queryHeader: false);
		List<FilingTableField> list = new List<FilingTableField>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int num = 0; num < dtos.Count; num++)
		{
			BusinessTableFieldExcelDto dto = dtos[num];
			string text = "第" + (num + 1) + "行出现错误：";
			if (string.IsNullOrWhiteSpace(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能为空");
			}
			if (dto.FieldName.Contains(' '))
			{
				return BadRequest(text + "字段名称不能包含空格");
			}
			if (_dataConfigService.MatchedSpecialCharacters(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含特殊字符");
			}
			if (_dataConfigService.MatchedNumberHead(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能以数字开头");
			}
			if (_dataConfigService.MatchedFunction(dto.FieldName))
			{
				return BadRequest(text + "字段名称不能包含函数名");
			}
			if (string.IsNullOrWhiteSpace(dto.FieldType))
			{
				return BadRequest(text + "字段类型不能为空");
			}
			if (!hashSet.Add(dto.FieldName))
			{
				return BadRequest(text + "字段名称重复");
			}
			if (!Enum.TryParse<FieldType>(dto.FieldType, out var result))
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			if (result == FieldType.Unknow)
			{
				return BadRequest(text + "字段类型只能是数值、文本或日期");
			}
			int? length = null;
			if (result == FieldType.文本 && !string.IsNullOrWhiteSpace(dto.Length))
			{
				if (int.TryParse(dto.Length, out var result2) && result2 <= 0)
				{
					return BadRequest(text + "长度必须大于0");
				}
				length = result2;
			}
			string id2 = null;
			FilingTableField filingTableField = source2.FirstOrDefault((FilingTableField o) => o.FieldName.Equals(dto.FieldName, StringComparison.CurrentCultureIgnoreCase));
			if (filingTableField != null)
			{
				id2 = filingTableField.Id;
			}
			list.Add(new FilingTableField
			{
				Id = id2,
				FilingTableId = id,
				FieldName = dto.FieldName,
				FieldType = result,
				Length = length,
				AssociatedVariable = string.Empty,
				Formula = string.Empty,
				Sort = num + 5,
				IsIndex = (filingTableField?.IsIndex ?? (dto.IsIndex == "是")),
				Nullable = (filingTableField?.Nullable ?? (dto.Nullable != "是")),
				DefaultValue = dto.DefaultValue,
				Remark = dto.Remark,
				IsMultipleLanguage = false
			});
		}
		if (dtos.GroupBy((BusinessTableFieldExcelDto o) => o.FieldName, StringComparer.CurrentCultureIgnoreCase).Any((IGrouping<string, BusinessTableFieldExcelDto> p) => p.Count() > 1))
		{
			return BadRequest("字段名称不可重复(不区分大小写)");
		}
		await _filingTableService.SetFilingTableFieldsAsync(id, list, deleteNotExists: false);
		await _runner.ReloadDataPipelineServiceAsync(_serviceProvider);
		return Ok();
	}

	private FilingTableFieldExcelDto FilingFieldFromEntity(FilingTableField field)
	{
		return new FilingTableFieldExcelDto
		{
			FieldName = field.FieldName,
			FieldType = field.FieldType.ToString(),
			Length = field.Length.ToString(),
			AssociatedVariable = field.AssociatedVariable,
			Formula = field.Formula
		};
	}

	private BusinessTableFieldExcelDto BusinessFieldFromEntity(FilingTableField field)
	{
		return new BusinessTableFieldExcelDto
		{
			FieldName = field.FieldName,
			FieldType = field.FieldType.ToString(),
			Length = field.Length.ToString(),
			IsIndex = (field.IsIndex ? "是" : "否"),
			Nullable = (field.Nullable ? "否" : "是"),
			DefaultValue = field.DefaultValue,
			Remark = field.Remark
		};
	}

	private async Task<IActionResult> ExportFilingTableFields(List<FilingTableFieldExcelDto> dtos)
	{
		Dictionary<string, object> value = new Dictionary<string, object> { { "data", dtos } };
		string templatePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Templates/归档表字段配置.xlsx");
		MemoryStream stream = new MemoryStream();
		await stream.SaveAsByTemplateAsync(templatePath, value);
		stream.Seek(0L, SeekOrigin.Begin);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "filing.xlsx");
	}

	private bool IsEmptyRow(IDictionary<string, object?> dict)
	{
		return dict.Values.All((object v) => string.IsNullOrWhiteSpace(v?.ToString()));
	}

	private FilingTableFieldExcelDto FilingFieldFromDictionary(IDictionary<string, object?> dict)
	{
		return new FilingTableFieldExcelDto
		{
			FieldName = dict["A"]?.ToString(),
			FieldType = dict["B"]?.ToString(),
			Length = dict["C"]?.ToString(),
			AssociatedVariable = dict["D"]?.ToString(),
			Formula = dict["E"]?.ToString()
		};
	}

	private async Task<IActionResult> ExportAggregateTableFields(List<AggregateTableFieldExcelDto> dtos)
	{
		Dictionary<string, object> value = new Dictionary<string, object> { { "data", dtos } };
		string templatePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Templates/聚合表字段配置.xlsx");
		MemoryStream stream = new MemoryStream();
		await stream.SaveAsByTemplateAsync(templatePath, value);
		stream.Seek(0L, SeekOrigin.Begin);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "aggregate.xlsx");
	}

	private AggregateTableFieldExcelDto AggregateFieldFromDictionary(IDictionary<string, object?> dict)
	{
		return new AggregateTableFieldExcelDto
		{
			FieldName = dict["A"]?.ToString(),
			FieldType = dict["B"]?.ToString(),
			Length = dict["C"]?.ToString(),
			RelativeFieldName = dict["D"]?.ToString(),
			Formula = dict["E"]?.ToString(),
			GroupType = dict["F"]?.ToString(),
			HandleType = dict["G"]?.ToString()
		};
	}

	private async Task<IDictionary<string, string>> GetAggregateRelativeFields(AggregateTable table)
	{
		if (table.RelativeType == NodeType.AggregateTable)
		{
			return (await _aggregateTableService.GetAggregateTableFieldsAsync(table.RelativeTableId, queryHeader: true)).ToDictionary((AggregateTableField o) => o.FieldName, (AggregateTableField o) => o.Id);
		}
		return (await _filingTableService.GetFilingTableFieldsAsync(table.RelativeTableId, queryHeader: true)).ToDictionary((FilingTableField o) => o.FieldName, (FilingTableField o) => o.Id);
	}

	private async Task<IActionResult> ExportBusinessTableFields(List<BusinessTableFieldExcelDto> dtos)
	{
		Dictionary<string, object> value = new Dictionary<string, object> { { "data", dtos } };
		string templatePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Templates/基础表字段配置.xlsx");
		MemoryStream stream = new MemoryStream();
		await stream.SaveAsByTemplateAsync(templatePath, value);
		stream.Seek(0L, SeekOrigin.Begin);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "business.xlsx");
	}

	private BusinessTableFieldExcelDto BusinessFieldFromDictionary(IDictionary<string, object?> dict)
	{
		return new BusinessTableFieldExcelDto
		{
			FieldName = dict["A"]?.ToString(),
			FieldType = dict["B"]?.ToString(),
			Length = dict["C"]?.ToString(),
			IsIndex = dict["D"]?.ToString(),
			Nullable = dict["E"]?.ToString(),
			DefaultValue = dict["F"]?.ToString(),
			Remark = dict["G"]?.ToString()
		};
	}
}
