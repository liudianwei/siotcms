using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;

namespace CMS.Unit.Scripts;

public class ScriptsNodeService : IScriptsNodeService
{
	private readonly IScriptsNodeRepository _nodeRepository;

	private readonly IScriptsInfoRepository _infoRepository;

	private readonly IScriptsSettingsRepository _viewSettingsRepository;

	private static readonly string HomeKey = "Home";

	public ScriptsNodeService(IScriptsNodeRepository nodeRepository, IScriptsInfoRepository infoRepository, IScriptsSettingsRepository viewSettingsRepository)
	{
		_nodeRepository = nodeRepository;
		_infoRepository = infoRepository;
		_viewSettingsRepository = viewSettingsRepository;
	}

	public async Task<ScriptsNodeTreeItem[]> GetTreeAsync(long? rootId)
	{
		return GetTree(await _nodeRepository.GetAllAsync(), rootId);
	}

	public async Task<ScriptsNode[]> GetSubsAsync(long? rootId)
	{
		return GetSubs(await _nodeRepository.GetAllAsync(), rootId);
	}

	public async Task<bool> UpdateSortAsync(long nodeId, ScriptsNodeSortItem sortItem)
	{
		ScriptsNode updateNode = await _nodeRepository.FindAsync(nodeId);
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
		IEnumerable<ScriptsNode> childNodes = await _nodeRepository.SearchAsync((ScriptsNode p) => p.ParentId == sortItem.ParentId && p.Id != updateNode.Id);
		Dictionary<long, ScriptsNode> dictionary = childNodes.OrderBy((ScriptsNode x) => x.Sort).ToDictionary((ScriptsNode x) => x.Id, (ScriptsNode x) => x);
		int num = 1;
		foreach (KeyValuePair<long, ScriptsNode> item in dictionary)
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

	public async Task<ScriptsNode[]> SearchNodeAsync(string? keyword)
	{
		IQueryable<ScriptsNode> source = _nodeRepository.AsQueryable();
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where((ScriptsNode p) => p.Name.Contains(keyword));
		}
		return await source.OrderBy((ScriptsNode p) => p.UpdateTime).ToArrayAsync();
	}

	public async Task<ScriptsNode?> FindNodeAsync(long id)
	{
		return await _nodeRepository.FindAsync(id);
	}

	public async Task<ScriptsNode?> FindNodeAsync(string name)
	{
		return (from x in _nodeRepository.AsQueryable()
			where x.Name == name
			select x).FirstOrDefault();
	}

	public async Task<long> CreateNodeAsync(ScriptsNode node)
	{
		ScriptsNode entity = new ScriptsNode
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

	public async Task<long> UpdateNodeAsync(ScriptsNode node)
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
		ScriptsNode scriptsNode = await _nodeRepository.FindAsync(id);
		if (scriptsNode != null)
		{
			await _nodeRepository.DeleteAsync(scriptsNode);
		}
		ScriptsInfo scriptsInfo = await _infoRepository.FindAsync(id);
		if (scriptsInfo != null)
		{
			await _infoRepository.DeleteAsync(scriptsInfo);
		}
		foreach (ScriptsNode item in await _nodeRepository.SearchAsync((ScriptsNode p) => p.ParentId == (long?)id))
		{
			await DeleteNodeAsync(item.Id);
		}
	}

	private ScriptsNodeTreeItem[] GetTree(IEnumerable<ScriptsNode> nodes, long? parentId = null)
	{
		return (from p in nodes.Where((ScriptsNode p) => p.ParentId == parentId).Select((ScriptsNode p) =>
			{
				ScriptsNodeTreeItem scriptsNodeTreeItem = new ScriptsNodeTreeItem
				{
					Name = p.Name,
					Id = p.Id,
					ParentId = parentId,
					Type = p.Type,
					Sort = p.Sort,
					UpdateTime = p.UpdateTime,
					Children = GetTree(nodes, p.Id)
				};
				ScriptsInfo? scriptsInfo = _infoRepository.Find(p.Id);
				scriptsNodeTreeItem.HasEvent = ((scriptsInfo == null || !scriptsInfo.HasEvent.HasValue) ? new bool?(false) : _infoRepository.Find(p.Id)?.HasEvent);
				return scriptsNodeTreeItem;
			})
			orderby p.Sort
			select p).ToArray();
	}

	private ScriptsNode[] GetSubs(IEnumerable<ScriptsNode> nodes, long? parentId = null)
	{
		return (from p in nodes.Where((ScriptsNode p) => p.ParentId == parentId).SelectMany((ScriptsNode p) => new List<ScriptsNode> { p }.Concat(GetSubs(nodes, p.Id)))
			orderby p.Sort
			select p).ToArray();
	}

	public async Task<ScriptsNode?> SetHomeAsync(long id)
	{
		ScriptsNode node = await _nodeRepository.FindAsync(id);
		if (node == null || node.Type == ScriptsNodeType.Directory)
		{
			return null;
		}
		ScriptsSettings scriptsSettings = await _viewSettingsRepository.FindAsync(HomeKey);
		if (scriptsSettings == null)
		{
			await _viewSettingsRepository.AddAsync(new ScriptsSettings
			{
				Key = HomeKey,
				Value = node.Id.ToString()
			});
		}
		else
		{
			scriptsSettings.Value = node.Id.ToString();
			await _viewSettingsRepository.UpdateAsync(scriptsSettings);
		}
		return node;
	}

	public async Task<ScriptsNode?> GetHomeAsync()
	{
		ScriptsSettings scriptsSettings = await _viewSettingsRepository.FindAsync(HomeKey);
		if (scriptsSettings == null)
		{
			ScriptsNode defaultHome = await GetDefaultHomeAsync();
			if (defaultHome != null)
			{
				await SetHomeAsync(defaultHome.Id);
				return defaultHome;
			}
		}
		else
		{
			ScriptsNode scriptsNode = await _nodeRepository.FindAsync(long.Parse(scriptsSettings.Value));
			if (scriptsNode != null && scriptsNode.Type == ScriptsNodeType.View)
			{
				return scriptsNode;
			}
			ScriptsNode defaultHome = await GetDefaultHomeAsync();
			if (defaultHome != null)
			{
				await SetHomeAsync(defaultHome.Id);
				return defaultHome;
			}
		}
		return null;
	}

	private async Task<ScriptsNode?> GetDefaultHomeAsync()
	{
		return FindFirstViewFromNodeTree(await GetTreeAsync(null));
	}

	private ScriptsNode? FindFirstViewFromNodeTree(ScriptsNodeTreeItem[] viewNodeTreeItems)
	{
		foreach (ScriptsNodeTreeItem scriptsNodeTreeItem in viewNodeTreeItems)
		{
			if (scriptsNodeTreeItem.Type == ScriptsNodeType.View)
			{
				return scriptsNodeTreeItem;
			}
			if (scriptsNodeTreeItem.Children != null && scriptsNodeTreeItem.Children.Length != 0)
			{
				ScriptsNode scriptsNode = FindFirstViewFromNodeTree(scriptsNodeTreeItem.Children);
				if (scriptsNode != null)
				{
					return scriptsNode;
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
