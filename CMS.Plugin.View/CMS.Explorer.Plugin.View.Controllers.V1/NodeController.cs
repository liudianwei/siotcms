using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.View.Models;
using CMS.Framework.Models;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Explorer.Plugin.View.Controllers.V1;

/// <summary>
/// 画面节点控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[ApiVersion("1.0")]
public class NodeController : ControllerBase, IDisposable
{
	private readonly IViewNodeService _nodeService;

	private readonly IViewInfoService _infoService;

	private readonly SemaphoreSlim _updateSortSemaphore = new SemaphoreSlim(1, 1);

	public NodeController(IViewNodeService nodeService, IViewInfoService infoService)
	{
		_nodeService = nodeService;
		_infoService = infoService;
	}

	/// <summary>
	/// 获取所有画面节点
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetNodes([FromQuery] string? keyword)
	{
		return Ok(await _nodeService.SearchNodeAsync(keyword));
	}

	/// <summary>
	/// 获取所有画面子节点
	/// </summary>
	/// <returns></returns>
	[HttpGet("subs")]
	public async Task<IActionResult> GetSubs([FromQuery] long? rootId)
	{
		return Ok(await _nodeService.GetSubsAsync(rootId));
	}

	/// <summary>
	/// 获取画面节点树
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
	public async Task<IActionResult> UpdateSort([FromBody] Dictionary<long, ViewNodeSortItem> items)
	{
		foreach (KeyValuePair<long, ViewNodeSortItem> item in items)
		{
			await UpdateSort(item.Key, item.Value);
		}
		return Ok();
	}

	/// <summary>
	/// 更新画面排序
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/sort")]
	public async Task<IActionResult> UpdateSort(long id, [FromBody] ViewNodeSortItem sortItem)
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
				ViewNode parentNode = await _nodeService.FindNodeAsync(sortItem.ParentId.Value);
				if (parentNode == null)
				{
					return BadRequest();
				}
				ViewNode[] array = await _nodeService.GetSubsAsync(id);
				if (array.Length != 0 && array.Any((ViewNode p) => p.Id == sortItem.ParentId.Value))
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
	/// 获取画面节点
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}")]
	public async Task<IActionResult> GetNode(long id)
	{
		ViewNode viewNode = await _nodeService.FindNodeAsync(id);
		if (viewNode == null)
		{
			return NotFound();
		}
		return Ok(viewNode);
	}

	/// <summary>
	/// 新建画面节点
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> CreateNode([FromBody] ViewNodeDTO node, [FromQuery] long? copyFrom = null)
	{
		try
		{
			node.CopyFrom = copyFrom;
			long[] array = await CreateNodeAsync(new ViewNodeDTO[1] { node });
			if (array.Length == 0)
			{
				return BadRequest();
			}
			return Ok(array[0]);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	/// <summary>
	/// 批量新建画面节点
	/// </summary>
	/// <returns></returns>
	[HttpPost("range")]
	public async Task<IActionResult> CreateNodes([FromBody] ViewNodeDTO[] nodes)
	{
		try
		{
			return Ok(await CreateNodeAsync(nodes));
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	private async Task<long[]> CreateNodeAsync(ViewNodeDTO[] nodeDtos, List<ViewNode>? nodes = null)
	{
		if (nodeDtos.Any((ViewNodeDTO x) => x.Name.Contains('/') || x.Name.Contains('\\')))
		{
			throw new ArgumentException("页面命名失败，请勿包含/或\\字符");
		}
		foreach (ViewNodeDTO item in nodeDtos.Where((ViewNodeDTO x) => x.ParentId.HasValue))
		{
			ViewNode viewNode = await _nodeService.FindNodeAsync(item.ParentId.Value);
			if (viewNode == null)
			{
				throw new ArgumentException("ParentId");
			}
			int levelCount = 1;
			while (viewNode != null && viewNode.ParentId.HasValue && viewNode.ParentId.Value != 0L)
			{
				levelCount++;
				if (levelCount >= 4)
				{
					throw new ArgumentException("嵌套不能超过4层");
				}
				viewNode = await _nodeService.FindNodeAsync(viewNode.ParentId.Value);
			}
		}
		List<long> results = new List<long>();
		if (nodes == null)
		{
			nodes = (await _nodeService.SearchNodeAsync(null)).ToList();
		}
		foreach (ViewNodeDTO node in nodeDtos)
		{
			ViewNode entity = new ViewNode
			{
				Name = (node.CopyFrom.HasValue ? (node.Name + $"-{DateTime.Now:hhmmss}") : node.Name),
				ParentId = node.ParentId,
				Type = node.Type,
				Sort = node.Sort.GetValueOrDefault(),
				UpdateTime = DateTime.Now
			};
			long id = await _nodeService.CreateNodeAsync(entity);
			nodes.Add(entity);
			if (node.CopyFrom.HasValue)
			{
				ViewNode[] array = nodes.Where((ViewNode x) => x.ParentId == node.CopyFrom.Value).ToArray();
				if (array.Length != 0)
				{
					await CreateNodeAsync(array.Select((ViewNode p) => new ViewNodeDTO
					{
						ParentId = id,
						Name = p.Name,
						Type = p.Type,
						CopyFrom = p.Id
					}).ToArray(), nodes);
				}
				if (node.Type != ViewNodeType.Directory)
				{
					ViewFullInfo viewFullInfo = await _infoService.FindViewAsync(node.CopyFrom.Value);
					viewFullInfo.Id = id;
					viewFullInfo.Name = node.Name;
					viewFullInfo.UpdateTime = DateTime.Now;
					await _infoService.UpdateViewAsync(viewFullInfo);
				}
			}
			results.Add(id);
		}
		return results.ToArray();
	}

	/// <summary>
	/// 新建或修改画面节点
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}")]
	public async Task<IActionResult> UpdateNode(long id, ViewNodeDTO? node)
	{
		if (node == null)
		{
			return BadRequest();
		}
		if (node.Name.Contains('/') || node.Name.Contains('\\'))
		{
			return BadRequest("页面命名失败，请勿包含/或\\字符");
		}
		if (node.ParentId.HasValue)
		{
			if (id == node.ParentId.Value)
			{
				return BadRequest();
			}
			ViewNode parentNode = await _nodeService.FindNodeAsync(node.ParentId.Value);
			if (parentNode == null)
			{
				return BadRequest();
			}
			ViewNode[] array = await _nodeService.GetSubsAsync(id);
			if (array.Length != 0 && array.Any((ViewNode p) => p.Id == node.ParentId.Value))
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
		ViewNode viewNode = await _nodeService.FindNodeAsync(id);
		ViewNode node2 = new ViewNode
		{
			Id = id,
			Name = node.Name,
			ParentId = node.ParentId,
			Type = node.Type,
			Sort = (viewNode?.Sort ?? 1),
			UpdateTime = DateTime.Now
		};
		long result = await _nodeService.UpdateNodeAsync(node2);
		if (node.Sort.HasValue)
		{
			await _nodeService.UpdateSortAsync(id, new ViewNodeSortItem
			{
				ParentId = node.ParentId,
				Sort = node.Sort.Value
			});
		}
		return Ok(result);
	}

	/// <summary>
	/// 删除画面节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteNode(long id)
	{
		await _nodeService.DeleteNodeAsync(id);
		return Ok();
	}

	/// <summary>
	/// 批量删除画面节点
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

	public void Dispose()
	{
		_updateSortSemaphore?.Dispose();
		GC.SuppressFinalize(this);
	}
}
