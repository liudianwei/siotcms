using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Models;
using CMS.Plugin.Scripts.Models;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Scripts.Controllers.V1;

/// <summary>
/// 脚本节点控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
[ApiVersion("1.0")]
public class NodeController : ControllerBase
{
	private readonly IScriptsNodeService _nodeService;

	private readonly IScriptsInfoService _infoService;

	private static readonly SemaphoreSlim _updateSortSemaphore = new SemaphoreSlim(1, 1);

	public NodeController(IScriptsNodeService nodeService, IScriptsInfoService infoService)
	{
		_nodeService = nodeService;
		_infoService = infoService;
	}

	/// <summary>
	/// 获取所有脚本节点
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetNodes([FromQuery] string? keyword)
	{
		return Ok(await _nodeService.SearchNodeAsync(keyword));
	}

	/// <summary>
	/// 获取所有脚本子节点
	/// </summary>
	/// <returns></returns>
	[HttpGet("subs")]
	public async Task<IActionResult> GetSubs([FromQuery] long? rootId)
	{
		return Ok(await _nodeService.GetSubsAsync(rootId));
	}

	/// <summary>
	/// 获取脚本节点树
	/// </summary>
	/// <returns></returns>
	[HttpGet("byname")]
	public async Task<IActionResult> FindByName([FromQuery] string name)
	{
		ScriptsNode scriptsNode = await _nodeService.FindNodeAsync(name);
		if (scriptsNode == null)
		{
			return BadRequest(name + " Script not found");
		}
		return Ok(await _infoService.FindViewAsync(scriptsNode.Id));
	}

	/// <summary>
	/// 获取脚本节点树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	public async Task<IActionResult> GetNodeTree([FromQuery] long? rootId)
	{
		return Ok(await _nodeService.GetTreeAsync(rootId));
	}

	/// <summary>
	/// 批量更新
	/// </summary>
	/// <param name="items"></param>
	/// <returns></returns>
	[HttpPost("sort")]
	public async Task<IActionResult> UpdateSort([FromBody] Dictionary<long, ScriptsNodeSortItem> items)
	{
		foreach (KeyValuePair<long, ScriptsNodeSortItem> item in items)
		{
			await UpdateSort(item.Key, item.Value);
		}
		return Ok();
	}

	/// <summary>
	/// 更新脚本排序
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/sort")]
	public async Task<IActionResult> UpdateSort(long id, [FromBody] ScriptsNodeSortItem sortItem)
	{
		await _updateSortSemaphore.WaitAsync();
		try
		{
			if (await _nodeService.FindNodeAsync(id) == null)
			{
				return NotFound();
			}
			if (sortItem.ParentId.HasValue)
			{
				if (id == sortItem.ParentId.Value)
				{
					return BadRequest();
				}
				ScriptsNode parentNode = await _nodeService.FindNodeAsync(sortItem.ParentId.Value);
				if (parentNode == null)
				{
					return BadRequest();
				}
				ScriptsNode[] array = await _nodeService.GetSubsAsync(id);
				if (array.Length != 0 && array.Any((ScriptsNode p) => p.Id == sortItem.ParentId.Value))
				{
					return BadRequest();
				}
				int levelCount = 1;
				while (parentNode != null && parentNode.ParentId.HasValue && parentNode.ParentId.Value != 0L)
				{
					levelCount++;
					parentNode = await _nodeService.FindNodeAsync(parentNode.ParentId.Value);
				}
				if (levelCount >= 4)
				{
					return BadRequest(new BaseErrorInfo
					{
						Code = 400,
						Msg = "嵌套不能超过4层"
					});
				}
			}
			return Ok(await _nodeService.UpdateSortAsync(id, sortItem));
		}
		finally
		{
			_updateSortSemaphore.Release();
		}
	}

	/// <summary>
	/// 获取脚本节点
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}")]
	public async Task<IActionResult> GetNode(long id)
	{
		ScriptsNode scriptsNode = await _nodeService.FindNodeAsync(id);
		if (scriptsNode == null)
		{
			return NotFound();
		}
		return Ok(scriptsNode);
	}

	/// <summary>
	/// 新建脚本节点
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> CreateNode([FromQuery] long? copyFrom, [FromBody] ScriptsNodeDTO? node)
	{
		if (node == null)
		{
			return BadRequest();
		}
		if (node.ParentId.HasValue)
		{
			ScriptsNode scriptsNode = await _nodeService.FindNodeAsync(node.ParentId.Value);
			if (scriptsNode == null)
			{
				return BadRequest();
			}
			int levelCount = 1;
			while (scriptsNode != null && scriptsNode.ParentId.HasValue && scriptsNode.ParentId.Value != 0L)
			{
				levelCount++;
				scriptsNode = await _nodeService.FindNodeAsync(scriptsNode.ParentId.Value);
			}
			if (levelCount >= 4)
			{
				return BadRequest(new BaseErrorInfo
				{
					Code = 400,
					Msg = "嵌套不能超过4层"
				});
			}
		}
		ScriptsNode scriptsNode2 = (from p in await _nodeService.SearchNodeAsync(null)
			where p.ParentId == node.ParentId
			orderby p.Sort descending
			select p).FirstOrDefault();
		ScriptsNode node2 = new ScriptsNode
		{
			Name = node.Name,
			ParentId = node.ParentId,
			Type = node.Type,
			Sort = (scriptsNode2?.Sort ?? 0) + 1,
			UpdateTime = DateTime.Now
		};
		long id = await _nodeService.CreateNodeAsync(node2);
		if (node.Sort.HasValue)
		{
			await _nodeService.UpdateSortAsync(id, new ScriptsNodeSortItem
			{
				ParentId = node.ParentId,
				Sort = node.Sort.Value
			});
		}
		if (node.Type == ScriptsNodeType.View && copyFrom.HasValue)
		{
			ScriptsFullInfo scriptsFullInfo = await _infoService.FindViewAsync(copyFrom.Value);
			if (scriptsFullInfo != null)
			{
				scriptsFullInfo.Id = id;
				scriptsFullInfo.Name = node.Name;
				scriptsFullInfo.UpdateTime = DateTime.Now;
				await _infoService.UpdateViewAsync(scriptsFullInfo);
			}
		}
		return Ok(id);
	}

	/// <summary>
	/// 新建或修改脚本节点
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}")]
	public async Task<IActionResult> UpdateNode(long id, ScriptsNodeDTO? node)
	{
		if (node == null)
		{
			return BadRequest();
		}
		if (node.ParentId.HasValue)
		{
			if (id == node.ParentId.Value)
			{
				return BadRequest();
			}
			ScriptsNode parentNode = await _nodeService.FindNodeAsync(node.ParentId.Value);
			if (parentNode == null)
			{
				return BadRequest();
			}
			ScriptsNode[] array = await _nodeService.GetSubsAsync(id);
			if (array.Length != 0 && array.Any((ScriptsNode p) => p.Id == node.ParentId.Value))
			{
				return BadRequest();
			}
			int levelCount = 1;
			while (parentNode != null && parentNode.ParentId.HasValue && parentNode.ParentId.Value != 0L)
			{
				levelCount++;
				parentNode = await _nodeService.FindNodeAsync(parentNode.ParentId.Value);
			}
			if (levelCount >= 4)
			{
				return BadRequest(new BaseErrorInfo
				{
					Code = 400,
					Msg = "嵌套不能超过4层"
				});
			}
		}
		ScriptsNode scriptsNode = await _nodeService.FindNodeAsync(id);
		ScriptsNode node2 = new ScriptsNode
		{
			Id = id,
			Name = node.Name,
			ParentId = node.ParentId,
			Type = node.Type,
			Sort = (scriptsNode?.Sort ?? 1),
			UpdateTime = DateTime.Now
		};
		long result = await _nodeService.UpdateNodeAsync(node2);
		if (node.Sort.HasValue)
		{
			await _nodeService.UpdateSortAsync(id, new ScriptsNodeSortItem
			{
				ParentId = node.ParentId,
				Sort = node.Sort.Value
			});
		}
		return Ok(result);
	}

	/// <summary>
	/// 删除脚本节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteNode(long id)
	{
		ScriptsNode raw = await _nodeService.FindNodeAsync(id);
		if (raw != null)
		{
			await _nodeService.DeleteNodeAsync(id);
			LexicalAnalysisController.RemoveDocument(raw.Name);
		}
		return Ok();
	}

	/// <summary>
	/// 批量删除脚本节点
	/// </summary>
	/// <param name="ids"></param>
	/// <returns></returns>
	[HttpDelete("range")]
	public async Task<IActionResult> DeleteNode([FromBody] long[] ids)
	{
		foreach (long id in ids)
		{
			await _nodeService.DeleteNodeAsync(id);
		}
		return Ok();
	}
}
