using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;

namespace CMS.Unit.View;

public class ViewNodeService : IViewNodeService
{
	private readonly IViewNodeRepository _nodeRepository;

	private readonly IViewInfoRepository _infoRepository;

	private readonly IViewSettingsRepository _viewSettingsRepository;

	private static readonly string HomeKey = "Home";

	public ViewNodeService(IViewNodeRepository nodeRepository, IViewInfoRepository infoRepository, IViewSettingsRepository viewSettingsRepository)
	{
		_nodeRepository = nodeRepository;
		_infoRepository = infoRepository;
		_viewSettingsRepository = viewSettingsRepository;
	}

	public async Task<ViewNodeTreeItem[]> GetTreeAsync(long? rootId)
	{
		return GetTree(await _nodeRepository.GetAllAsync(), rootId);
	}

	public async Task<ViewNode[]> GetSubsAsync(long? rootId)
	{
		return GetSubs(await _nodeRepository.GetAllAsync(), rootId);
	}

	public async Task<bool> UpdateSortAsync(long nodeId, ViewNodeSortItem sortItem)
	{
		ViewNode updateNode = await _nodeRepository.FindAsync(nodeId);
		if (updateNode == null)
		{
			return false;
		}
		if (sortItem.ParentId.HasValue && await _nodeRepository.FindAsync(sortItem.ParentId) == null)
		{
			return false;
		}
		if (sortItem.Sort < 1)
		{
			sortItem.Sort = 1;
		}
		updateNode.ParentId = sortItem.ParentId;
		updateNode.Sort = sortItem.Sort;
		IEnumerable<ViewNode> childNodes = await _nodeRepository.SearchAsync((ViewNode p) => p.ParentId == sortItem.ParentId && p.Id != updateNode.Id);
		Dictionary<long, ViewNode> dictionary = childNodes.OrderBy((ViewNode x) => x.Sort).ToDictionary((ViewNode x) => x.Id, (ViewNode x) => x);
		int num = 1;
		foreach (KeyValuePair<long, ViewNode> item in dictionary)
		{
			if (num == updateNode.Sort)
			{
				num++;
			}
			item.Value.Sort = num;
			num++;
		}
		await _nodeRepository.UpdateAsync(updateNode);
		await _nodeRepository.UpdateRangeAsync(childNodes);
		return true;
	}

	public async Task<ViewNode[]> SearchNodeAsync(string? keyword)
	{
		IQueryable<ViewNode> source = _nodeRepository.AsQueryable();
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where((ViewNode p) => p.Name.Contains(keyword));
		}
		return await source.OrderBy((ViewNode p) => p.UpdateTime).ToArrayAsync();
	}

	public async Task<ViewNode?> FindNodeAsync(long id)
	{
		return await _nodeRepository.FindAsync(id);
	}

	public async Task<long> CreateNodeAsync(ViewNode node)
	{
		ViewNode entity = new ViewNode
		{
			Name = node.Name,
			ParentId = node.ParentId,
			Type = node.Type,
			Sort = node.Sort,
			UpdateTime = DateTime.Now
		};
		await _nodeRepository.AddAsync(entity);
		return entity.Id;
	}

	public async Task<long> UpdateNodeAsync(ViewNode node)
	{
		if (await _nodeRepository.FindAsync(node.Id) != null)
		{
			await _nodeRepository.UpdateAsync(node);
		}
		else
		{
			await _nodeRepository.AddAsync(node);
		}
		return node.Id;
	}

	public async Task DeleteNodeAsync(long id)
	{
		ViewNode viewNode = await _nodeRepository.FindAsync(id);
		if (viewNode != null)
		{
			await _nodeRepository.DeleteAsync(viewNode);
		}
		ViewInfo viewInfo = await _infoRepository.FindAsync(id);
		if (viewInfo != null)
		{
			await _infoRepository.DeleteAsync(viewInfo);
		}
		foreach (ViewNode item in await _nodeRepository.SearchAsync((ViewNode p) => p.ParentId == (long?)id))
		{
			await DeleteNodeAsync(item.Id);
		}
	}

	private ViewNodeTreeItem[] GetTree(IEnumerable<ViewNode> nodes, long? parentId = null)
	{
		return (from p in nodes.Where((ViewNode p) => p.ParentId == parentId).Select((ViewNode p) =>
			{
				ViewNodeTreeItem viewNodeTreeItem = new ViewNodeTreeItem
				{
					Name = p.Name,
					Id = p.Id,
					ParentId = parentId,
					Type = p.Type,
					Sort = p.Sort,
					UpdateTime = p.UpdateTime,
					Child = GetTree(nodes, p.Id)
				};
				ViewInfo? viewInfo = _infoRepository.Find(p.Id);
				viewNodeTreeItem.HasEvent = ((viewInfo == null || !viewInfo.HasEvent.HasValue) ? new bool?(false) : _infoRepository.Find(p.Id)?.HasEvent);
				return viewNodeTreeItem;
			})
			orderby p.Sort
			select p).ToArray();
	}

	private ViewNode[] GetSubs(IEnumerable<ViewNode> nodes, long? parentId = null)
	{
		return (from p in nodes.Where((ViewNode p) => p.ParentId == parentId).SelectMany((ViewNode p) => new List<ViewNode> { p }.Concat(GetSubs(nodes, p.Id)))
			orderby p.Sort
			select p).ToArray();
	}

	public async Task<ViewNode?> SetHomeAsync(long id)
	{
		ViewNode node = await _nodeRepository.FindAsync(id);
		if (node == null || node.Type == ViewNodeType.Directory)
		{
			return null;
		}
		ViewSettings viewSettings = await _viewSettingsRepository.FindAsync(HomeKey);
		if (viewSettings == null)
		{
			await _viewSettingsRepository.AddAsync(new ViewSettings
			{
				Key = HomeKey,
				Value = node.Id.ToString()
			});
		}
		else
		{
			viewSettings.Value = node.Id.ToString();
			await _viewSettingsRepository.UpdateAsync(viewSettings);
		}
		return node;
	}

	public async Task<ViewNode?> GetHomeAsync()
	{
		ViewSettings viewSettings = await _viewSettingsRepository.FindAsync(HomeKey);
		if (viewSettings == null)
		{
			ViewNode defaultHome = await GetDefaultHomeAsync();
			if (defaultHome != null)
			{
				await SetHomeAsync(defaultHome.Id);
				return defaultHome;
			}
		}
		else
		{
			ViewNode viewNode = await _nodeRepository.FindAsync(long.Parse(viewSettings.Value));
			if (viewNode != null && viewNode.Type != ViewNodeType.Directory)
			{
				return viewNode;
			}
			ViewNode defaultHome = await GetDefaultHomeAsync();
			if (defaultHome != null)
			{
				await SetHomeAsync(defaultHome.Id);
				return defaultHome;
			}
		}
		return null;
	}

	private async Task<ViewNode?> GetDefaultHomeAsync()
	{
		return FindFirstViewFromNodeTree(await GetTreeAsync(null));
	}

	private ViewNode? FindFirstViewFromNodeTree(ViewNodeTreeItem[] viewNodeTreeItems)
	{
		foreach (ViewNodeTreeItem viewNodeTreeItem in viewNodeTreeItems)
		{
			if (viewNodeTreeItem.Type != ViewNodeType.Directory)
			{
				return viewNodeTreeItem;
			}
			if (viewNodeTreeItem.Child != null && viewNodeTreeItem.Child.Length != 0)
			{
				ViewNode viewNode = FindFirstViewFromNodeTree(viewNodeTreeItem.Child);
				if (viewNode != null)
				{
					return viewNode;
				}
			}
		}
		return null;
	}

	public bool HasNode(string name)
	{
		return _nodeRepository.HasNode(name);
	}

	public List<string> GetStartWithNames(string name)
	{
		return _nodeRepository.GetStartWithNames(name);
	}
}
