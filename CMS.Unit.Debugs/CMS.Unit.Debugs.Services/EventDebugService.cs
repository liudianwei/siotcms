using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.Abstractions.Services;
using CMS.Unit.Debugs.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Quartz.Util;

namespace CMS.Unit.Debugs.Services;

/// <summary>
/// 事件调试服务实现.
/// </summary>
public class EventDebugService : IEventDebugService
{
	private ILogger _logger;

	private IEventDebugRepository _eventDebugRepository;

	private IMapper _mapper;

	/// <summary>
	///
	/// </summary>
	/// <param name="eventDebugRepository"></param>
	/// <param name="mapper"></param>
	/// <param name="logger"></param>
	public EventDebugService(IEventDebugRepository eventDebugRepository, IMapper mapper, ILogger<EventDebugService> logger)
	{
		_eventDebugRepository = eventDebugRepository;
		_mapper = mapper;
		_logger = logger;
	}

	/// <inheritdoc />
	public async Task<EventDebugPageDto> GetListAsync(EventDebugInput input)
	{
		EventDebugPageDto dto = new EventDebugPageDto();
		IQueryable<EventDebug> query = CommonQueryAsync(input);
		EventDebugPageDto eventDebugPageDto = dto;
		eventDebugPageDto.Total = await query.CountAsync();
		if (input.PageIndex < 1)
		{
			input.PageIndex = 1;
		}
		List<EventDebug> source = await EntityFrameworkQueryableExtensions.ToListAsync(query.OrderByDescending((EventDebug e) => e.RecordTime).Skip((input.PageIndex - 1) * input.PageSize).Take(input.PageSize));
		dto.Data = _mapper.Map<List<EventDebugDto>>(source);
		return dto;
	}

	/// <inheritdoc />
	public async Task<byte[]> ExportAsync(EventDebugExportInput input)
	{
		List<EventDebug> list = await EntityFrameworkQueryableExtensions.ToListAsync(from e in CommonQueryAsync(input)
			orderby e.RecordTime
			select e);
		MemoryStream memoryStream = new MemoryStream();
		using (StreamWriter streamWriter = new StreamWriter(memoryStream))
		{
			foreach (EventDebug item in list)
			{
				List<object> list2 = new List<object>();
				list2.Add($"{item.RecordTime.ToString("yyyy-mm-dd HH:mm:ss ffff")} {(item.Successed ? "正常" : "异常")} {item.Title}");
				if (item.Items != null)
				{
					foreach (EventDebugItem item2 in item.Items)
					{
						List<object> list3 = new List<object>();
						list3.Add(item2.Title ?? string.Empty);
						list3.Add(item2.Exception);
						object obj = null;
						if (!item2.Input.IsNullOrWhiteSpace())
						{
							try
							{
								obj = JsonConvert.DeserializeObject(item2.Input);
							}
							catch
							{
								obj = item2.Input;
							}
						}
						list3.Add(obj ?? string.Empty);
						object obj3 = null;
						if (!item2.Input.IsNullOrWhiteSpace())
						{
							try
							{
								obj3 = JsonConvert.DeserializeObject(item2.Output);
							}
							catch
							{
								obj3 = item2.Output;
							}
						}
						list3.Add(obj3 ?? string.Empty);
						list2.Add(list3);
					}
				}
				streamWriter.WriteLine(JsonConvert.SerializeObject(list2));
			}
		}
		return memoryStream.ToArray();
	}

	/// <inheritdoc />
	public Task<long> GetCountAsync(EventDebugExportInput input)
	{
		return CommonQueryAsync(input).LongCountAsync();
	}

	private IQueryable<EventDebug> CommonQueryAsync(EventDebugExportInput input)
	{
		IQueryable<EventDebug> queryable = from e in _eventDebugRepository.AsQueryable()
			where input.StartTime <= e.RecordTime && e.RecordTime <= input.EndTime
			select e;
		if (!input.Filter.IsNullOrWhiteSpace())
		{
			queryable = queryable.Where((EventDebug e) => e.Title.Contains(input.Filter.Trim()));
		}
		if (input.Successed.HasValue)
		{
			queryable = queryable.Where((EventDebug e) => (bool?)e.Successed == input.Successed);
		}
		if (input.Type.GetValueOrDefault() != 0)
		{
			queryable = queryable.Where((EventDebug e) => (int?)e.Type == input.Type);
		}
		return queryable;
	}
}
