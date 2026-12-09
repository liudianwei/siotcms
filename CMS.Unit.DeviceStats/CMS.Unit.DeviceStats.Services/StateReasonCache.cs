using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CMS.ConfigDb;
using CMS.Project.Abstractions;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DeviceStats.Services;

public class StateReasonCache : IStateReasonCache
{
	private readonly IDictionary<string, ConcurrentBag<StateReasonDto>> _cache = new ConcurrentDictionary<string, ConcurrentBag<StateReasonDto>>();

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly IProjectRunner _projectRunner;

	private readonly IMapper _mapper;

	public StateReasonCache(IServiceScopeFactory serviceScopeFactory, IMapper mapper, IProjectRunner projectRunner)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_mapper = mapper;
		_projectRunner = projectRunner;
	}

	public IList<StateReasonDto> GetAll()
	{
		List<StateReasonDto> list = new List<StateReasonDto>();
		foreach (StateReasonDto item2 in GetAllOfCurrentProject())
		{
			StateReasonDto item = (StateReasonDto)item2.Clone();
			list.Add(item);
		}
		return list.OrderBy((StateReasonDto x) => x.SortOrder).ToList();
	}

	public bool Exists(Guid typeId, string name)
	{
		return GetAllOfCurrentProject().Any((StateReasonDto x) => x.TypeId == typeId && x.Name.Equals(name, StringComparison.Ordinal));
	}

	public void Add(StateReasonDto dto)
	{
		GetAllOfCurrentProject().Add(dto);
	}

	public void RemoveMany(IList<Guid> ids)
	{
		List<StateReasonDto> reasons = (from x in GetAllOfCurrentProject()
			where !ids.Contains(x.Id.Value)
			select x).ToList();
		UpdateAll(reasons);
	}

	public void UpdateAll(IList<StateReasonDto> reasons)
	{
		ConcurrentBag<StateReasonDto> allOfCurrentProject = GetAllOfCurrentProject();
		allOfCurrentProject.Clear();
		foreach (StateReasonDto reason in reasons)
		{
			allOfCurrentProject.Add(reason);
		}
	}

	private ConcurrentBag<StateReasonDto> InitializeCache()
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		List<StateReason> source = serviceScope.ServiceProvider.GetRequiredService<ConfigDbContext>().StateReasons.OrderBy((StateReason a) => a.SortOrder).ToList();
		IList<StateReasonDto> list = _mapper.Map<IList<StateReasonDto>>(source);
		ConcurrentBag<StateReasonDto> concurrentBag = new ConcurrentBag<StateReasonDto>();
		foreach (StateReasonDto item in list)
		{
			concurrentBag.Add(item);
		}
		_cache[GetProjectId()] = concurrentBag;
		return concurrentBag;
	}

	private ConcurrentBag<StateReasonDto> GetAllOfCurrentProject()
	{
		if (_cache.TryGetValue(GetProjectId(), out ConcurrentBag<StateReasonDto> value))
		{
			return value;
		}
		return InitializeCache();
	}

	private string GetProjectId()
	{
		return _projectRunner.Current.Info.Id;
	}
}
