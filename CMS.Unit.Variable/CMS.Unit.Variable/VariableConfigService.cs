using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.Variable;

public class VariableConfigService : IVariableConfigService
{
	private readonly IVarTunnelRepository _tunnelRepository;

	private readonly IVarGroupRepository _groupRepository;

	private readonly IVarTagRepository _tagRepository;

	private readonly IVarRefTypeRepository _refTypeRepository;

	private readonly IVarIntervalRepository _intervalRepository;

	public VariableConfigService(IVarTunnelRepository tunnelRepository, IVarGroupRepository groupRepository, IVarTagRepository tagRepository, IVarIntervalRepository intervalRepository, IVarRefTypeRepository refTypeRepository)
	{
		_tunnelRepository = tunnelRepository;
		_groupRepository = groupRepository;
		_tagRepository = tagRepository;
		_intervalRepository = intervalRepository;
		_refTypeRepository = refTypeRepository;
	}

	public async Task UpdateTreeSort(VarTunnelSortItem[] sortItems)
	{
		int tunnelSort = 1;
		IEnumerable<VarTunnel> tunnels = await _tunnelRepository.GetAllAsync();
		IEnumerable<VarGroup> source = await _groupRepository.GetAllAsync();
		List<VarTunnel> list = new List<VarTunnel>();
		List<VarGroup> updateGroups = new List<VarGroup>();
		foreach (VarTunnelSortItem item in sortItems)
		{
			VarTunnel varTunnel = tunnels.FirstOrDefault((VarTunnel x) => x.Id == item.TunnelId);
			if (sortItems.Length > 1 && varTunnel != null)
			{
				if (varTunnel.Sort != tunnelSort)
				{
					varTunnel.Sort = tunnelSort;
					list.Add(varTunnel);
				}
				tunnelSort++;
			}
			if (item.Childs == null)
			{
				continue;
			}
			int num = 1;
			VarGroupSortItem[] childs = item.Childs;
			foreach (VarGroupSortItem groupItem in childs)
			{
				VarGroup varGroup = source.FirstOrDefault((VarGroup x) => x.Id == groupItem.GroupId);
				if (varGroup != null)
				{
					if (varGroup.Sort != num)
					{
						varGroup.Sort = num;
						updateGroups.Add(varGroup);
					}
					num++;
				}
			}
		}
		if (list.Count > 0)
		{
			await _tunnelRepository.UpdateRangeAsync(list);
		}
		if (updateGroups.Count > 0)
		{
			await _groupRepository.UpdateRangeAsync(updateGroups);
		}
	}

	public async Task<VarTunnel> AddTunnelAsync(VarTunnel tunnel)
	{
		tunnel.Id = 0;
		tunnel.Sort = 0;
		VarTunnel varTunnel = (from p in _tunnelRepository.AsQueryable()
			orderby p.Sort
			select p).LastOrDefault();
		if (varTunnel != null)
		{
			tunnel.Sort = varTunnel.Sort + 1;
		}
		if (tunnel.IsOutsideTunnel())
		{
			VariableInfo tunnelStateSystemTag = VariableConsts.GetTunnelStateSystemTag(tunnel.Name);
			await AddTagAsync(new VarTag
			{
				Type = tunnelStateSystemTag.Type,
				TunnelId = 1,
				Name = tunnelStateSystemTag.Name,
				DataType = tunnelStateSystemTag.DataType,
				Description = tunnelStateSystemTag.Description,
				Config = tunnelStateSystemTag.Config
			});
		}
		return await _tunnelRepository.AddAsync(tunnel);
	}

	public async Task<VarTunnel> UpdateTunnelAsync(VarTunnel tunnel)
	{
		VarTunnel existTunnel = await _tunnelRepository.FindAsync(tunnel.Id);
		if (existTunnel == null)
		{
			throw new ArgumentException("tunnel");
		}
		if (existTunnel.Name != tunnel.Name)
		{
			VarTag varTag = _tagRepository.AsQueryable().FirstOrDefault((VarTag x) => x.Name == VariableConsts.GetTunnelStateSystemTag(existTunnel.Name).Name);
			if (varTag != null)
			{
				VariableInfo tunnelStateSystemTag = VariableConsts.GetTunnelStateSystemTag(tunnel.Name);
				varTag.Name = tunnelStateSystemTag.Name;
				varTag.Description = tunnelStateSystemTag.Description;
				await _tagRepository.UpdateAsync(varTag);
			}
		}
		return await _tunnelRepository.UpdateAsync(tunnel);
	}

	public async Task DeleteTunnelAsync(int id)
	{
		VarTunnel varTunnel = await _tunnelRepository.FindAsync(id);
		if (varTunnel != null)
		{
			await DeleteTunnelAsync(varTunnel);
		}
	}

	private async Task DeleteTunnelAsync(VarTunnel targetTunnel)
	{
		await _tunnelRepository.DeleteAsync(targetTunnel);
		if (targetTunnel.IsOutsideTunnel())
		{
			string[] tunnelStateTagNames = VariableConsts.GetTunnelStateSystemTagNames(targetTunnel.Name);
			IEnumerable<VarTag> entities = await _tagRepository.SearchAsync((VarTag x) => Enumerable.Contains(tunnelStateTagNames, x.Name));
			await _tagRepository.DeleteRangeAsync(entities);
		}
		List<VarTunnel> deleteTunnels = new List<VarTunnel> { targetTunnel };
		List<VarTunnel> subTunnels = (from p in _tunnelRepository.AsQueryable()
			where p.ParentId == (int?)targetTunnel.Id
			select p).ToList();
		if (subTunnels.Count > 0)
		{
			await _tunnelRepository.DeleteRangeAsync(subTunnels);
			deleteTunnels.AddRange(subTunnels);
		}
		foreach (VarTunnel deleteTunnel in deleteTunnels)
		{
			List<VarGroup> list = (from p in _groupRepository.AsQueryable()
				where p.TunnelId == deleteTunnel.Id
				select p).ToList();
			if (list.Count > 0)
			{
				await _groupRepository.DeleteRangeAsync(list);
			}
			List<VarTag> list2 = (from p in _tagRepository.AsQueryable()
				where p.TunnelId == deleteTunnel.Id
				select p).ToList();
			if (list2.Count > 0)
			{
				await _tagRepository.DeleteRangeAsync(list2);
			}
			List<VarInterval> list3 = (from p in _intervalRepository.AsQueryable()
				where p.TunnelId == deleteTunnel.Id
				select p).ToList();
			if (list3.Count > 0)
			{
				await _intervalRepository.DeleteRangeAsync(list3);
			}
		}
	}

	public Task<VarGroup> AddGroupAsync(VarGroup group)
	{
		group.Id = 0;
		group.Sort = 0;
		VarGroup varGroup = (from p in _groupRepository.AsQueryable()
			where p.TunnelId == @group.TunnelId
			orderby p.Sort
			select p).LastOrDefault();
		if (varGroup != null)
		{
			group.Sort = varGroup.Sort + 1;
		}
		return _groupRepository.AddAsync(group);
	}

	public Task<VarGroup> UpdateGroupAsync(VarGroup group)
	{
		return _groupRepository.UpdateAsync(group);
	}

	public async Task DeleteGroupAsync(int id)
	{
		await _groupRepository.DeleteAsync(id);
		List<VarTag> list = (await _tagRepository.SearchAsync((VarTag p) => p.GroupId == (int?)id)).ToList();
		if (list.Count > 0)
		{
			await _tagRepository.DeleteRangeAsync(list);
		}
	}

	public Task<VarTag> AddTagAsync(VarTag tag)
	{
		tag.Sort = 0;
		VarTag varTag = (from p in _tagRepository.AsQueryable()
			where p.TunnelId == tag.TunnelId
			orderby p.Sort
			select p).LastOrDefault();
		if (varTag != null)
		{
			tag.Sort = varTag.Sort + 1;
		}
		return _tagRepository.AddAsync(tag);
	}

	public async Task<VarTag[]> AddTagsAsync(VarTag[] tags)
	{
		List<VarTag> results = new List<VarTag>();
		IEnumerable<IGrouping<int, VarTag>> enumerable = from x in tags
			group x by x.TunnelId;
		foreach (IGrouping<int, VarTag> tagsGroup in enumerable)
		{
			int num = 0;
			VarTag varTag = (from p in _tagRepository.AsQueryable()
				where p.TunnelId == tagsGroup.Key
				orderby p.Sort
				select p).LastOrDefault();
			if (varTag != null)
			{
				num = varTag.Sort + 1;
			}
			foreach (VarTag item in tagsGroup)
			{
				item.Sort = num;
				num++;
			}
			results.AddRange(await _tagRepository.AddRangeAsync(tagsGroup));
		}
		return results.ToArray();
	}

	public Task<VarTag> UpdateTagAsync(VarTag tag)
	{
		return _tagRepository.UpdateAsync(tag);
	}

	public async Task<VarTag[]> UpdateTagsAsync(VarTag[] tags)
	{
		return (await _tagRepository.UpdateRangeAsync(tags)).ToArray();
	}

	public Task DeleteTagAsync(int id)
	{
		return _tagRepository.DeleteAsync(id);
	}

	public Task DeleteTagsAsync(int[] ids)
	{
		List<object> primaryKeyList = ((IEnumerable<int>)ids).Select((Func<int, object>)((int x) => x)).ToList();
		return _tagRepository.DeleteRangeAsync(primaryKeyList);
	}

	public async Task<VarInterval[]> AddIntervalsAsync(VarInterval[] intervals)
	{
		List<VarInterval> results = new List<VarInterval>();
		IEnumerable<IGrouping<int, VarInterval>> enumerable = from x in intervals
			group x by x.TunnelId;
		foreach (IGrouping<int, VarInterval> intervalsGroup in enumerable)
		{
			int num = 0;
			VarInterval varInterval = (from p in _intervalRepository.AsQueryable()
				where p.TunnelId == intervalsGroup.Key
				orderby p.Sort
				select p).LastOrDefault();
			if (varInterval != null)
			{
				num = varInterval.Sort + 1;
			}
			foreach (VarInterval item in intervalsGroup)
			{
				item.Id = 0;
				item.Sort = num;
				num++;
			}
			results.AddRange(await _intervalRepository.AddRangeAsync(intervalsGroup));
		}
		return results.ToArray();
	}

	public async Task<VarInterval[]> UpdateIntervalsAsync(VarInterval[] intervals)
	{
		List<VarInterval> results = new List<VarInterval>();
		foreach (IGrouping<int, VarInterval> tunnelIntervals in from x in intervals
			group x by x.TunnelId)
		{
			List<VarTag> existIntervalTags = (await _tagRepository.SearchAsync((VarTag x) => x.TunnelId == tunnelIntervals.Key)).ToList();
			foreach (VarInterval interval in tunnelIntervals)
			{
				VarInterval varInterval = await _intervalRepository.FindAsync(interval.Id);
				if (varInterval != null)
				{
					if (varInterval.Interval != interval.Interval)
					{
						await UpdateIOTagIntervalsAsync(existIntervalTags, varInterval.Interval, interval.Interval);
					}
					results.Add(await _intervalRepository.UpdateAsync(interval));
				}
			}
		}
		return results.ToArray();
	}

	public async Task CombineIntervalsAsync(int targetId, params int[] sourceIds)
	{
		VarInterval targetInterval = await _intervalRepository.FindAsync(targetId);
		if (targetInterval == null)
		{
			return;
		}
		IEnumerable<VarInterval> sourceIntervals = await _intervalRepository.SearchAsync((VarInterval x) => Enumerable.Contains(sourceIds, x.Id) && x.TunnelId == targetInterval.TunnelId);
		List<VarTag> existIntervalTags = (await _tagRepository.SearchAsync((VarTag x) => x.TunnelId == targetInterval.TunnelId)).ToList();
		foreach (VarInterval item in sourceIntervals)
		{
			if (item.Interval != targetInterval.Interval)
			{
				await UpdateIOTagIntervalsAsync(existIntervalTags, item.Interval, targetInterval.Interval);
			}
		}
		await DeleteIntervalsAsync(sourceIntervals, force: true);
	}

	private async Task UpdateIOTagIntervalsAsync(List<VarTag> existIntervalTags, int oldInterval, int newInterval)
	{
		List<VarTag> list = new List<VarTag>();
		foreach (VarTag item in existIntervalTags.ToList())
		{
			IOVariableConfig iOVariableConfig = item.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
			if (iOVariableConfig.Interval == oldInterval)
			{
				iOVariableConfig.Interval = newInterval;
				item.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(iOVariableConfig, VariableConsts.VariableConfigSerializerOptions));
				list.Add(item);
				existIntervalTags.Remove(item);
			}
		}
		if (list.Count > 0)
		{
			await _tagRepository.UpdateRangeAsync(list);
		}
	}

	public async Task DeleteIntervalsAsync(int[] ids, bool force = false)
	{
		await DeleteIntervalsAsync(await _intervalRepository.SearchAsync((VarInterval x) => Enumerable.Contains(ids, x.Id)), force);
	}

	private async Task DeleteIntervalsAsync(IEnumerable<VarInterval> intervals, bool force = false)
	{
		List<VarInterval> deleteIntervals = intervals.ToList();
		if (!force)
		{
			foreach (VarInterval interval in intervals)
			{
				bool used = false;
				foreach (VarTag item in await _tagRepository.SearchAsync((VarTag x) => x.TunnelId == interval.TunnelId && (int)x.Type == 1))
				{
					if (item.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions).Interval == interval.Interval)
					{
						used = true;
						break;
					}
				}
				if (used)
				{
					deleteIntervals.Remove(interval);
				}
			}
		}
		await _intervalRepository.DeleteRangeAsync(deleteIntervals);
	}

	public async Task ClearAsync()
	{
		IEnumerable<VarTunnel> enumerable = (await _tunnelRepository.GetAllAsync()).Where((VarTunnel x) => x.Type != VariableType.System && !x.ParentId.HasValue);
		foreach (VarTunnel item in enumerable)
		{
			await DeleteTunnelAsync(item);
		}
	}

	public async Task<VarRefType> AddVarRefTypeAsync(VarRefType type, int? copyFrom = null)
	{
		type.Id = 0;
		type.Sort = 0;
		if (!_refTypeRepository.AsQueryable().Any())
		{
			type.Id = 10001;
		}
		if (type.Type == NodeType.Content && copyFrom.HasValue)
		{
			VarRefType varRefType = await _refTypeRepository.FindAsync(copyFrom);
			if (varRefType == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			type.Conent = varRefType.Conent;
			if (type.Conent != null)
			{
				type.Conent.Name = type.Name;
			}
		}
		VarRefType varRefType2 = (from p in _refTypeRepository.AsQueryable()
			where p.ParentId == type.ParentId
			orderby p.Sort
			select p).LastOrDefault();
		if (varRefType2 != null)
		{
			type.Sort = varRefType2.Sort + 1;
		}
		return await _refTypeRepository.AddAsync(type);
	}

	public async Task<VarRefType> UpdateVarRefTypeAsync(VarRefType type)
	{
		VarRefType varRefType = await _refTypeRepository.FindAsync(type.Id);
		if (varRefType == null)
		{
			throw new ArgumentException("type");
		}
		varRefType.Name = type.Name;
		varRefType.ParentId = type.ParentId;
		return await _refTypeRepository.UpdateAsync(varRefType);
	}

	public async Task DeleteVarRefTypeAsync(int id)
	{
		await _refTypeRepository.DeleteAsync(id);
	}

	public async Task SaveVarRefTypeContentAsync(int id, VariableRefTypeContent content)
	{
		VarRefType varRefType = await _refTypeRepository.FindAsync(id);
		if (varRefType == null || varRefType.Type != NodeType.Content)
		{
			throw new ArgumentException("id");
		}
		varRefType.Conent = content;
		await _refTypeRepository.UpdateAsync(varRefType);
	}
}
