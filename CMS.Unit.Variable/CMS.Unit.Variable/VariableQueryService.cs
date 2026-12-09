using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Models.Filter;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.Variable;

public class VariableQueryService : IVariableQueryService
{
	private readonly IVarTunnelRepository _tunnelRepository;

	private readonly IVarGroupRepository _groupRepository;

	private readonly IVarTagRepository _tagRepository;

	private readonly IVarRefTypeRepository _refTypeRepository;

	private readonly IVarIntervalRepository _intervalRepository;

	private readonly IVariableReferenceService _variableReferenceService;

	private readonly IVarArchiveMappingRepository? _varArchiveMappingRepository;

	private readonly IHistoricGroupRepository? _historicGroupRepository;

	public VariableQueryService(IVarTunnelRepository tunnelRepository, IVarGroupRepository groupRepository, IVarTagRepository tagRepository, IVariableReferenceService variableReferenceService, IVarIntervalRepository intervalRepository, IVarRefTypeRepository refTypeRepository, IVarArchiveMappingRepository? varArchiveMappingRepository = null, IHistoricGroupRepository? historicGroupRepository = null)
	{
		_tunnelRepository = tunnelRepository;
		_groupRepository = groupRepository;
		_tagRepository = tagRepository;
		_variableReferenceService = variableReferenceService;
		_intervalRepository = intervalRepository;
		_refTypeRepository = refTypeRepository;
		_varArchiveMappingRepository = varArchiveMappingRepository;
		_historicGroupRepository = historicGroupRepository;
	}

	public async Task<object[]> GetTunnelTreeAsync(VarFilterTreeQuery query)
	{
		IQueryable<VarTunnel> source = _tunnelRepository.AsQueryable();
		switch (query.TreeMode)
		{
		case VarFilterTreeMode.OnlyIO:
			source = source.Where((VarTunnel p) => (int)p.Type == 1 || (int)p.Type == 6);
			break;
		case VarFilterTreeMode.OnlyInner:
			source = source.Where((VarTunnel p) => !((int)p.Type == 1 || (int)p.Type == 6));
			break;
		}
		List<VarTunnel> tunnels = await source.OrderBy((VarTunnel p) => p.Sort).ToListAsync();
		List<VarGroup> groups = await (from p in _groupRepository.AsQueryable()
			orderby p.Sort
			select p).ToListAsync();
		List<object> treeList = new List<object>();
		foreach (VarTunnel tunnel in tunnels)
		{
			if (tunnel.ParentId.HasValue)
			{
				continue;
			}
			object item;
			if (tunnel.Type == VariableType.IO && tunnel.TypeTag != "TCP")
			{
				List<VarTunnel> list = tunnels.Where((VarTunnel x) => x.ParentId == tunnel.Id).ToList();
				List<VarTunnelTreeItem> subsTunnelTreeItems = new List<VarTunnelTreeItem>();
				foreach (VarTunnel subTunnel in list)
				{
					(bool, VarGroup[]) tuple = await CheckShowTunnelTreeItemAsync(subTunnel, groups, query);
					if (tuple.Item1)
					{
						subsTunnelTreeItems.Add(GetTunnelTreeItem(subTunnel, tuple.Item2));
					}
				}
				if (subsTunnelTreeItems.Count == 0 && query.IsNeedQuery)
				{
					continue;
				}
				item = new VarTunnelRootTreeItem
				{
					TunnelId = tunnel.Id,
					Index = tunnel.Id.ToString(),
					Name = tunnel.Name,
					Sort = tunnel.Sort,
					Type = tunnel.Type,
					TypeTag = tunnel.TypeTag,
					Enable = tunnel.Enable,
					Config = tunnel.Config,
					Childs = subsTunnelTreeItems.ToArray()
				};
			}
			else
			{
				(bool, VarGroup[]) tuple2 = await CheckShowTunnelTreeItemAsync(tunnel, groups, query);
				if (!tuple2.Item1)
				{
					continue;
				}
				item = GetTunnelTreeItem(tunnel, tuple2.Item2);
			}
			treeList.Add(item);
		}
		return treeList.ToArray();
	}

	public async Task<VarTag[]> GetTunnelTagsAsync(VarTunnel tunnel, VarGroup? group, VarFilterQuery query)
	{
		return await ApplyTunnelTagsInMemoryFilterAsync(tunnel, query, await (from x in BuildTunnelTagsQueryCommand(tunnel, @group, query)
			orderby x.Sort
			select x).ToArrayAsync());
	}

	public async Task<(VarTag[] Tags, int Total)> GetTunnelTagsPagedAsync(VarTunnel tunnel, VarGroup? group, VarFilterTagPagedQuery query, bool onlyConfiguredHistory = false)
	{
		int num = ((query.Page <= 0) ? 1 : query.Page);
		int pageSize = ((query.PageSize <= 0) ? 1 : query.PageSize);
		int skip = (num - 1) * pageSize;
		IQueryable<VarTag> queryCommand = BuildTunnelTagsQueryCommand(tunnel, group, query);
		queryCommand = ApplyConfiguredHistoryFilter(queryCommand, onlyConfiguredHistory);
		if (!NeedInMemoryFilter(tunnel, query))
		{
			return new ValueTuple<VarTag[], int>(item2: queryCommand.Count(), item1: await queryCommand.OrderBy((VarTag x) => x.Sort).Skip(skip).Take(pageSize)
				.ToArrayAsync());
		}
		VarTag[] array = await ApplyTunnelTagsInMemoryFilterAsync(tunnel, query, await queryCommand.OrderBy((VarTag x) => x.Sort).ToArrayAsync());
		int item = array.Length;
		return (Tags: array.Skip(skip).Take(pageSize).ToArray(), Total: item);
	}

	private IQueryable<VarTag> ApplyConfiguredHistoryFilter(IQueryable<VarTag> queryCommand, bool onlyConfiguredHistory)
	{
		if (!onlyConfiguredHistory)
		{
			return queryCommand;
		}
		if (_varArchiveMappingRepository == null || _historicGroupRepository == null)
		{
			throw new InvalidOperationException("Historic archive repository is not registered.");
		}
		IQueryable<VarArchiveMapping> mappingQuery = _varArchiveMappingRepository.AsQueryable();
		IQueryable<Guid> groupIdQuery = from x in _historicGroupRepository.AsQueryable()
			select x.Id;
		return queryCommand.Where((VarTag x) => mappingQuery.Any((VarArchiveMapping m) => m.VarId == (long)x.Id && (!m.MapToHistoricGroup || groupIdQuery.Contains(m.HistoricGroupId))));
	}

	private IQueryable<VarTag> BuildTunnelTagsQueryCommand(VarTunnel tunnel, VarGroup? group, VarFilterQuery query)
	{
		IQueryable<VarTag> source = _tagRepository.AsQueryable();
		if (tunnel.HasSubTunnel())
		{
			IQueryable<int> subTunnelQuery = from x in _tunnelRepository.AsQueryable()
				where x.ParentId == (int?)tunnel.Id
				select x.Id;
			source = source.Where((VarTag x) => subTunnelQuery.Contains(x.TunnelId));
		}
		else
		{
			source = source.Where((VarTag x) => x.TunnelId == tunnel.Id);
		}
		if (group != null)
		{
			source = source.Where((VarTag x) => x.GroupId == (int?)group.Id);
		}
		if (query.Names != null && query.Names.Length != 0)
		{
			source = source.Where((VarTag x) => Enumerable.Contains(query.Names, x.Name));
		}
		if (query.DataTypes != null && query.DataTypes.Length != 0)
		{
			VariableDataType[] values = (from x in query.DataTypes.Distinct()
				select x.ToVariableDataType()).ToArray();
			source = WhereDataTypeHasAnyFlag(source, values);
		}
		if (!string.IsNullOrWhiteSpace(query.Keyword))
		{
			string keyword = query.Keyword;
			IQueryable<int> groupFilterQuery = from x in _groupRepository.AsQueryable()
				where x.TunnelId == tunnel.Id && x.Name.Contains(keyword)
				select x.Id;
			source = source.Where((VarTag x) => x.Name.Contains(keyword) || (!string.IsNullOrWhiteSpace(x.Description) && x.Description.Contains(keyword)) || (x.GroupId.HasValue && groupFilterQuery.Contains(x.GroupId.Value)));
		}
		return source;
	}

	private static bool NeedInMemoryFilter(VarTunnel tunnel, VarFilterQuery query)
	{
		if (tunnel.Type != VariableType.IO || !query.Interval.HasValue || query.Interval.Value <= 0)
		{
			return query.UsedType != VarFilterUsedType.All;
		}
		return true;
	}

	private async Task<VarTag[]> ApplyTunnelTagsInMemoryFilterAsync(VarTunnel tunnel, VarFilterQuery query, VarTag[] queryTags)
	{
		if (tunnel.Type == VariableType.IO && query.Interval.HasValue && query.Interval.Value > 0)
		{
			queryTags = queryTags.Where((VarTag x) => x.Config.HasValue && x.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions)?.Interval == query.Interval.Value).ToArray();
		}
		if (query.UsedType != VarFilterUsedType.All)
		{
			bool requiredResult = query.UsedType == VarFilterUsedType.Used;
			List<string> variablenNames = queryTags.Select((VarTag x) => x.Name).ToList();
			HashSet<string> referencedNames = (await _variableReferenceService.FindVariableReferenceBatch(variablenNames)).Select((VariableReferenceRecord x) => x.Key).ToHashSet();
			queryTags = queryTags.Where((VarTag tag) => referencedNames.Contains(tag.Name) == requiredResult).ToArray();
		}
		return queryTags;
	}

	private async Task<(bool, VarGroup[])> CheckShowTunnelTreeItemAsync(VarTunnel tunnel, IEnumerable<VarGroup> groups, VarFilterQuery query)
	{
		groups = groups.Where((VarGroup x) => x.TunnelId == tunnel.Id).ToList();
		if (!query.IsNeedQuery)
		{
			return (true, groups.ToArray());
		}
		VarTag[] array = await GetTunnelTagsAsync(tunnel, null, query);
		if (array.Length == 0)
		{
			return (false, Array.Empty<VarGroup>());
		}
		IEnumerable<int?> groupIds = (from x in array
			where x.GroupId.HasValue
			select x.GroupId).Distinct();
		return (true, groups.Where((VarGroup x) => groupIds.Contains(x.Id)).ToArray());
	}

	private VarTunnelTreeItem GetTunnelTreeItem(VarTunnel tunnel, IEnumerable<VarGroup> groups)
	{
		return new VarTunnelTreeItem
		{
			TunnelId = tunnel.Id,
			Index = tunnel.Id.ToString(),
			Name = tunnel.Name,
			Sort = tunnel.Sort,
			Type = tunnel.Type,
			TypeTag = tunnel.TypeTag,
			Enable = tunnel.Enable,
			Config = tunnel.Config,
			Childs = groups.Select((VarGroup x) => new VarGroupTreeItem
			{
				GroupId = x.Id,
				Index = $"{tunnel.Id}-{x.Id}",
				Sort = x.Sort,
				Name = x.Name
			}).ToArray()
		};
	}

	public IQueryable<VarTag> WhereDataTypeHasAnyFlag(IQueryable<VarTag> query, VariableDataType[] values)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(VarTag), "e");
		UnaryExpression unaryExpression = Expression.Convert(Expression.Property(parameterExpression, "DataType"), typeof(uint));
		Expression expression = Expression.Constant(false);
		for (int i = 0; i < values.Length; i++)
		{
			ConstantExpression right = Expression.Constant((uint)values[i], typeof(uint));
			BinaryExpression right2 = Expression.Equal(Expression.And(unaryExpression, right), unaryExpression);
			expression = Expression.OrElse(expression, right2);
		}
		Expression<Func<VarTag, bool>> predicate = Expression.Lambda<Func<VarTag, bool>>(expression, new ParameterExpression[1] { parameterExpression });
		return query.Where(predicate);
	}

	public async Task<VarTunnel[]> FindTunnelListAsync(int? parentId = null, int? skip = null, int? take = null)
	{
		IQueryable<VarTunnel> source = _tunnelRepository.AsQueryable();
		if (parentId.HasValue)
		{
			source = source.Where((VarTunnel x) => x.ParentId == (int?)((int?)parentId).Value);
		}
		if (skip.HasValue)
		{
			source = source.Skip(skip.Value);
		}
		if (take.HasValue)
		{
			source = source.Take(take.Value);
		}
		return await source.ToArrayAsync();
	}

	public async Task<VarTunnel?> FindTunnelAsync(int id)
	{
		return await _tunnelRepository.FindAsync(id);
	}

	public async Task<VarGroup[]> FindGroupListAsync(int? tunnelId = null, int? skip = null, int? take = null)
	{
		IQueryable<VarGroup> source = _groupRepository.AsQueryable();
		if (tunnelId.HasValue)
		{
			source = source.Where((VarGroup x) => (int?)x.TunnelId == tunnelId);
		}
		if (skip.HasValue)
		{
			source = source.Skip(skip.Value);
		}
		if (take.HasValue)
		{
			source = source.Take(take.Value);
		}
		return await source.ToArrayAsync();
	}

	public async Task<VarGroup?> FindGroupAsync(int id)
	{
		return await _groupRepository.FindAsync(id);
	}

	public async Task<VarTag[]> FindTagListAsync(int? tunnelId = null, int? groupId = null, int? skip = null, int? take = null)
	{
		IQueryable<VarTag> source = _tagRepository.AsQueryable();
		if (tunnelId.HasValue)
		{
			source = source.Where((VarTag x) => (int?)x.TunnelId == tunnelId);
		}
		if (groupId.HasValue)
		{
			source = source.Where((VarTag x) => x.GroupId == groupId);
		}
		if (skip.HasValue)
		{
			source = source.Skip(skip.Value);
		}
		if (take.HasValue)
		{
			source = source.Take(take.Value);
		}
		source = source.OrderBy((VarTag p) => p.Sort);
		return await source.ToArrayAsync();
	}

	public async Task<VarTag[]> FindTagListAsync(VariableType variableType)
	{
		return await (from p in _tagRepository.AsQueryable()
			where (int)p.Type == (int)variableType
			orderby p.Sort
			select p).ToArrayAsync();
	}

	public async Task<VarTag?> FindTagAsync(int id)
	{
		return await _tagRepository.FindAsync(id);
	}

	public Task<VarTag?> FindTagBySortAsync(int sort)
	{
		return Task.FromResult(_tagRepository.AsQueryable().FirstOrDefault((VarTag x) => x.Sort == sort));
	}

	public async Task<List<VarTag>?> FindTagByNamesAsync(List<string> names)
	{
		return await (from x in _tagRepository.AsQueryable()
			where names.Contains(x.Name)
			select x).ToListAsync();
	}

	public Task<int> GetTagCountAsync()
	{
		return Task.FromResult(_tagRepository.AsQueryable().Count());
	}

	public Task<bool> CheckTagNameExistAsync(string tagName)
	{
		return Task.FromResult(_tagRepository.AsQueryable().Any((VarTag x) => x.Name == tagName));
	}

	public Task<VarInterval[]> FindIntervalsAsync(int tunnelId)
	{
		return Task.FromResult((from x in _intervalRepository.AsQueryable()
			where x.TunnelId == tunnelId
			orderby x.Sort
			select x).ToArray());
	}

	public Task<int[]> FindIntervalsSummaryAsync(bool onlyEnable = false)
	{
		IQueryable<VarInterval> source = _intervalRepository.AsQueryable();
		if (onlyEnable)
		{
			source = source.Where((VarInterval x) => x.Enable);
		}
		return Task.FromResult((from x in source
			group x by x.Interval into x
			select x.Key).ToArray());
	}

	public async Task<VarRefTypeTreeItem[]> GetVarRefTypeTreeAsync(bool full)
	{
		return GetVarRefTypeTree(await _refTypeRepository.GetAllAsync(), null, full);
	}

	private VarRefTypeTreeItem[] GetVarRefTypeTree(IEnumerable<VarRefType> nodes, long? parentId = null, bool full = false)
	{
		return (from p in nodes
			where p.ParentId == parentId
			select new VarRefTypeTreeItem
			{
				Id = p.Id,
				ParentId = parentId,
				Name = p.Name,
				Type = p.Type,
				Sort = p.Sort,
				Content = (full ? p.Conent : null),
				Children = GetVarRefTypeTree(nodes, p.Id, full)
			} into p
			orderby p.Sort
			select p).ToArray();
	}

	public async Task<VariableRefTypeContent?> GetVarRefTypeContentAsync(int id)
	{
		return (await _refTypeRepository.FindAsync(id))?.Conent;
	}

	public async Task<int[]> GetSubTunnelIdsAsync(int parentTunnelId)
	{
		return await (from x in _tunnelRepository.AsQueryable()
			where x.ParentId == (int?)parentTunnelId
			select x.Id).ToArrayAsync();
	}
}
