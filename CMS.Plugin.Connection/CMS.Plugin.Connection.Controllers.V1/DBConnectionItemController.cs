using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models.Dtos.Commons;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// 互联：数据库连接相关接口
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/interconnection/[controller]")]
public class DBConnectionItemController : ControllerBase
{
	private readonly IDBConnectionItemService _dBConnectionItemService;

	private readonly ITableOperationService _tableOperationService;

	public DBConnectionItemController(IDBConnectionItemService dBConnectionItemService, ITableOperationService tableOperationService)
	{
		_dBConnectionItemService = dBConnectionItemService;
		_tableOperationService = tableOperationService;
	}

	/// <summary>
	/// 项目添加
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("item/add")]
	[ProducesResponseType(typeof(List<DBConnectionItemDto>), 200)]
	public async Task<IActionResult> ItemAdd(DBConnectionItemAddIDto inDto)
	{
		return Ok(await _dBConnectionItemService.ItemAdd(inDto));
	}

	/// <summary>
	/// 项目预览
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("item/preview")]
	[ProducesResponseType(typeof(DBConnectionItemPreviewODto), 200)]
	public async Task<IActionResult> ItemPreview(DBConnectionItemPreviewIDto inDto)
	{
		return Ok(await _dBConnectionItemService.ItemPreview(inDto));
	}

	/// <summary>
	/// 更新项目名称信息
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("item/name/update")]
	public async Task<IActionResult> ItemNameUpdate(ItemNameUpdateIDto inDto)
	{
		await _dBConnectionItemService.ItemNameUpdate(inDto);
		return Ok();
	}

	/// <summary>
	/// 创建副本
	/// </summary>
	/// <param name="itemId">项目id</param>
	/// <param name="ItemName">项目名称</param>
	/// <returns></returns>
	[HttpPost("item/copy")]
	[ProducesResponseType(typeof(DBConnectionItemDto), 200)]
	public async Task<IActionResult> ItemCopy(long itemId, string ItemName)
	{
		return Ok(await _dBConnectionItemService.ItemCopy(itemId, ItemName));
	}

	/// <summary>
	/// 更新数据查询的SQL
	/// </summary>
	/// <param name="inDto">输入DTO</param>
	/// <returns></returns>
	[HttpPost("item/sql-update")]
	public async Task<IActionResult> ItemSqlUpdate(ItemSqlUpdateIDto inDto)
	{
		await _dBConnectionItemService.ItemSqlUpdate(inDto);
		return Ok();
	}

	/// <summary>
	/// 项目的字段配置保存
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("field-config/save")]
	public async Task<IActionResult> FieldConfigSave(FieldConfigInfoDto inDto)
	{
		await _dBConnectionItemService.FieldConfigSave(inDto);
		return Ok();
	}

	/// <summary>
	/// 获取数据库连接下的数据库表名列表
	/// </summary>
	/// <param name="connectionItemId"></param>
	/// <returns></returns>
	[ProducesResponseType(typeof(List<string>), 200)]
	[HttpGet("table-names/list/get")]
	public async Task<IActionResult> TableNamesGet(long connectionItemId)
	{
		return Ok(await _dBConnectionItemService.TableNamesGet(connectionItemId));
	}

	/// <summary>
	/// 根据表名获得字段列表
	/// </summary>
	/// <param name="connectionItemId">数据库连接ID</param>
	/// <param name="tableName">表名</param>
	/// <returns></returns>
	[ProducesResponseType(typeof(IEnumerable<FieldConfigDto>), 200)]
	[HttpGet("table-fields/list/get")]
	public async Task<IActionResult> TableFieldsGet(long connectionItemId, string tableName)
	{
		return Ok(await _dBConnectionItemService.TableFieldsGet(connectionItemId, tableName));
	}

	/// <summary>
	/// 项目的字段配置获取
	/// </summary>
	/// <param name="itemId">项目id</param>
	/// <returns></returns>
	[HttpGet("field-config-info/get")]
	[ProducesResponseType(typeof(FieldConfigInfoDto), 200)]
	public async Task<IActionResult> FieldConfigGet(long itemId)
	{
		return Ok(await _dBConnectionItemService.TableFieldsGet(itemId));
	}

	/// <summary>
	/// 映射表字段(字段批量选择)
	/// </summary>
	/// <param name="itemId"></param>
	/// <returns></returns>
	[HttpGet("mapping-table/fields/get")]
	[ProducesResponseType(typeof(FieldConfigInfoDto), 200)]
	public async Task<IActionResult> FieldsGet(long itemId)
	{
		return Ok(await _dBConnectionItemService.MappingTableFieldsGet(itemId));
	}

	/// <summary>
	/// 数据表数据获取
	/// </summary>
	/// <param name="itemId">项目id</param>
	/// <param name="count">获取的数量</param>
	/// <returns></returns>
	[HttpGet("datatable/data/get")]
	[ProducesResponseType(typeof(List<Dictionary<string, object>>), 200)]
	public async Task<IActionResult> DatatableDataGet([Required] long itemId, int count)
	{
		return Ok(await _dBConnectionItemService.DatatableDataGet(itemId, count));
	}

	[HttpGet("byid/get")]
	[ProducesResponseType(typeof(DBConnectionItemDto), 200)]
	public async Task<IActionResult> GetById(long itemId)
	{
		return Ok(await _dBConnectionItemService.GetById(itemId));
	}

	/// <summary>
	/// 获得数据库连接及数据表/数据查询的树形结构
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	[ProducesResponseType(typeof(IEnumerable<TreeNode>), 200)]
	public async Task<IActionResult> GetTree()
	{
		return Ok(await _tableOperationService.GetTreeAsync());
	}

	/// <summary>
	/// 获得表或查询的字段列表
	/// </summary>
	/// <param name="itemId">表ID</param>
	/// <returns></returns>
	[HttpGet("{itemId}/fields")]
	[ProducesResponseType(typeof(IEnumerable<DataTableFieldDto>), 200)]
	public async Task<IEnumerable<DataTableFieldDto>> GetFields(long itemId)
	{
		return await _tableOperationService.GetFieldsAsync(itemId);
	}
}
