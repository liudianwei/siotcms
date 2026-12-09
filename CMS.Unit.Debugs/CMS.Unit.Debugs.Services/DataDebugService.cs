using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.Abstractions.Services;
using CMS.Unit.Debugs.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz.Util;

namespace CMS.Unit.Debugs.Services;

/// <summary>
/// 数据调试服务实现.
/// </summary>
public class DataDebugService : IDataDebugService
{
	private readonly ILogger _logger;

	private readonly IDataDebugRepository _dataDebugRepository;

	private readonly IMapper _mapper;

	/// <summary>
	/// 每个周期最大处理数据量.
	/// </summary>
	private int _roundMaxCount = 100;

	/// <summary>
	///
	/// </summary>
	/// <param name="dataDebugRepository"></param>
	/// <param name="mapper"></param>
	/// <param name="logger"></param>
	public DataDebugService(IDataDebugRepository dataDebugRepository, IMapper mapper, ILogger<DataDebugService> logger)
	{
		_dataDebugRepository = dataDebugRepository;
		_mapper = mapper;
		_logger = logger;
	}

	/// <inheritdoc />
	public async Task<DataDebugPageDto> GetListAsync(DataDebugInput input)
	{
		DataDebugPageDto dto = new DataDebugPageDto();
		IQueryable<DataDebug> query = CommonQueryAsync(input);
		DataDebugPageDto dataDebugPageDto = dto;
		dataDebugPageDto.Total = await query.CountAsync();
		if (input.PageIndex < 1)
		{
			input.PageIndex = 1;
		}
		List<DataDebug> source = await EntityFrameworkQueryableExtensions.ToListAsync(query.OrderByDescending((DataDebug e) => e.RecordTime).Skip((input.PageIndex - 1) * input.PageSize).Take(input.PageSize));
		dto.Data = _mapper.Map<List<DataDebugDto>>(source);
		return dto;
	}

	/// <inheritdoc />
	public async Task<byte[]> ExportAsync(DataDebugExportInput input)
	{
		List<DataDebug> list = await EntityFrameworkQueryableExtensions.ToListAsync(from e in CommonQueryAsync(input)
			orderby e.RecordTime
			select e);
		MemoryStream memoryStream = new MemoryStream();
		using (StreamWriter streamWriter = new StreamWriter(memoryStream))
		{
			foreach (DataDebug item in list)
			{
				streamWriter.WriteLine($"[{item.RecordTime.ToString("yyyy-mm-dd HH:mm:ss ffff")}] [{item.TableName}] {item.Info}");
			}
		}
		return memoryStream.ToArray();
	}

	/// <inheritdoc />
	public Task<long> GetCountAsync(DataDebugExportInput input)
	{
		return CommonQueryAsync(input).LongCountAsync();
	}

	private IQueryable<DataDebug> CommonQueryAsync(DataDebugExportInput input)
	{
		IQueryable<DataDebug> queryable = from e in _dataDebugRepository.AsQueryable()
			where input.StartTime <= e.RecordTime && e.RecordTime <= input.EndTime
			select e;
		if (!input.Filter.IsNullOrWhiteSpace())
		{
			queryable = queryable.Where((DataDebug e) => e.Info.Contains(input.Filter.Trim()));
		}
		return queryable;
	}
}
